using System.Collections;
using UnityEngine;

public class ThiefAnimator : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the Signaller character here.")]
    [SerializeField] private SignallerAnimator signallerAI; 

    [Tooltip("Drag the Ostrich character here.")]
    [SerializeField] private Transform ostrichTransform;    

    [Tooltip("Drag the Egg item here.")]
    [SerializeField] private Transform eggTarget;            

    [Tooltip("Create an empty GameObject where the thief runs to escape, and drag it here.")]
    [SerializeField] private Transform escapeTarget;         

    [Tooltip("Drag the GameObject with the StealthLevelManager script here.")]
    [SerializeField] private StealthLevelManager levelManager; 

    [Header("Movement Settings")]
    [Tooltip("Speed while crawling or grabbing.")]
    [SerializeField] private float crawlSpeed = 1.2f;

    [Tooltip("Speed when sprinting away with the egg.")]
    [SerializeField] private float runSpeed = 5.0f;

    [Tooltip("Time spent idling before starting to move.")]
    [SerializeField] private float initialDelay = 3.0f;   

    [Tooltip("If the ostrich gets closer than this distance when checking, it's Game Over.")]
    [SerializeField] private float caughtRadius = 0.8f;

    private Animator animator;
    private bool isRunningAway = false;
    private bool isCaught = false;

    private enum ThiefState { Idle, Crawling, StandingToLook, AdvancingToEgg, Escaping }
    private ThiefState currentState = ThiefState.Idle;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("ThiefStealthAI: No Animator component found on this GameObject!");
            return;
        }

        if (levelManager == null)
        {
            Debug.LogError("ThiefStealthAI: Please assign the Stealth Level Manager in the Inspector!");
        }

        StartCoroutine(ThiefSequenceRoutine());
    }

    IEnumerator ThiefSequenceRoutine()
    {
        // STEP 1: INITIAL WAIT & START
        yield return new WaitForSeconds(initialDelay);

        if (isCaught) yield break; 
        animator.SetTrigger("StartMoving");

        bool hasClearance = false;

        // STEP 2: THE STOP-AND-GO CRAWL LOOP
        while (!hasClearance)
        {
            if (isCaught) yield break;

            currentState = ThiefState.Crawling;
            animator.SetBool("IsSpottedOrPausing", false);
            
            float crawlTimer = 0f;

            while (crawlTimer < 3.0f)
            {
                if (isCaught) yield break;

                MoveTowards(eggTarget.position, crawlSpeed);

                crawlTimer += Time.deltaTime;
                yield return null;
            }

            if (isCaught) yield break;

            currentState = ThiefState.StandingToLook;

            animator.SetBool("IsSpottedOrPausing", true); 

            yield return new WaitForSeconds(3.0f);

            if (isCaught) yield break;

            if (signallerAI != null && signallerAI.IsWavingActive())
            {
                Debug.Log("Thief: Signaller is waving! Danger detected, looping back to crawl safely.");
                yield return new WaitForSeconds(1.5f);

            }
            else
            {
                Debug.Log("Thief: Signaller is not waving. All clear! Moving to final approach.");

                animator.SetBool("IsSpottedOrPausing", false); 
                hasClearance = true;

            }
        }

        // STEP 3: THE FINAL APPROACH (GRABBING)
        if (isCaught) yield break;

        currentState = ThiefState.AdvancingToEgg;
        
        yield return new WaitForSeconds(1.5f);

        while (Vector3.Distance(transform.position, eggTarget.position) > 0.8f)
        {
            if (isCaught) yield break;

            MoveTowards(eggTarget.position, crawlSpeed);
            yield return null;
        }

        // STEP 4: THE END GAME (ESCAPE OR FAIL)
        if (isCaught) yield break;

        float distanceToOstrich = Vector3.Distance(transform.position, ostrichTransform.position);

        if (distanceToOstrich <= caughtRadius)
        {
            TriggerFailure();

            yield break; 
        }
        else
        {
            animator.SetTrigger("ReachedEgg");

            currentState = ThiefState.Escaping;

            isRunningAway = true;
            Debug.Log("SUCCESS: Thief secured the egg! Running away!");

        }
    }

    void Update()
    {
        if (!isCaught && ostrichTransform != null)
        {
            float continuousDistance = Vector3.Distance(transform.position, ostrichTransform.position);

            if (continuousDistance <= caughtRadius)
            {
                TriggerFailure();

            }
        }

        if (isRunningAway && !isCaught && escapeTarget != null)
        {
            MoveTowards(escapeTarget.position, runSpeed);

        }
    }

    private void TriggerFailure()
    {
        isCaught = true;

        isRunningAway = false;
        animator.SetTrigger("WasCaught"); 
        Debug.LogError("GAME OVER: Thief was caught by the Ostrich!");

        if (levelManager != null)
        {
            levelManager.TriggerGameOver();

        }
    }

    private void MoveTowards(Vector3 targetPosition, float speed)
    {
        Vector3 targetGround = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);

        transform.LookAt(targetGround);

        transform.position = Vector3.MoveTowards(transform.position, targetGround, speed * Time.deltaTime);

    }

    void OnEnable()
    {
        animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.Rebind();

            animator.Update(0f);

        }
        
        isCaught = false;

        isRunningAway = false;
    }
}