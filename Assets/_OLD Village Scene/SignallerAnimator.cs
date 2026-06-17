using UnityEngine;

public class SignallerAnimator : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Transform ostrichTarget;
    [SerializeField] private Transform eggTarget;

    [Header("Distance Thresholds (Meters from Egg)")]
    [Tooltip("Distance from egg where the signaler notices the ostrich and enters 'Looking' state.")]
    [SerializeField] private float lookDistance = 25.0f;
    [Tooltip("Distance from egg where danger is critical; signaler enters 'Waving' state to warn the thief.")]
    [SerializeField] private float waveDistance = 8.0f;
    [Header("Animation Stability")]
    [Tooltip("How many seconds the signaller will force-continue waving after the ostrich leaves the zone.")]
    [SerializeField] private float waveStayActiveDuration = 3.0f;
    private Animator animator;
    private float waveTimer = 0f; 

    void Start()
    {
        animator = GetComponent<Animator>();
        if (ostrichTarget == null)
        {
            Debug.LogError("SignallerStealthAI: Please assign the Ostrich Target in the Inspector!");
        }

        if (eggTarget == null)
        {
            Debug.LogError("SignallerStealthAI: Please assign the Egg Target in the Inspector!");
        }
    }

    void Update()
    {
        if (ostrichTarget == null || eggTarget == null || animator == null) return;
        
        float distanceToEgg = Vector3.Distance(eggTarget.position, ostrichTarget.position);
        
        if (waveTimer > 0f)
        {
            waveTimer -= Time.deltaTime;
        }

        if (distanceToEgg <= waveDistance)
        {
            waveTimer = waveStayActiveDuration;
        }

        if (distanceToEgg <= waveDistance || waveTimer > 0f)
        {
            SetStealthState(look: true, wave: true);
        }
        else if (distanceToEgg <= lookDistance)
        {
            SetStealthState(look: true, wave: false);
        }
        else
        {
            SetStealthState(look: false, wave: false);
        }
    }

    private void SetStealthState(bool look, bool wave)
    {
        animator.SetBool("IsLooking", look);
        animator.SetBool("IsWaving", wave);
    }

    private void OnDrawGizmosSelected()
    {
        if (eggTarget != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(eggTarget.position, waveDistance);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(eggTarget.position, lookDistance);
        }
    }

    public bool IsWavingActive()
    {
        if (animator != null)
        {
            return animator.GetBool("IsWaving");
        }
        return false;
    }
}