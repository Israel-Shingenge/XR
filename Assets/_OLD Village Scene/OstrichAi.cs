using UnityEngine;
using System.Collections;
public class OstrichAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform thiefTransform;
    [SerializeField] private SignallerAnimator signallerAI;
    [SerializeField] private Transform eggTransform;

    [Header("Movement Settings")]
    [SerializeField] private float wanderSpeed = 2.0f;
    [SerializeField] private float chaseSpeed = 5.0f;
    [SerializeField] private float wanderRadius = 8.0f;
    [SerializeField] private float waitTimeAtPosition = 2.0f;
    private Vector3 targetWanderPoint;
    private bool isThiefRunning = false;
    private bool isWandering = false;
    
    void Start()
    {
        StartCoroutine(WanderRoutine());
    }

    void Update()
    {
        if (thiefTransform != null && Vector3.Distance(thiefTransform.position, eggTransform.position) < 0.5f)
        {
            isThiefRunning = true;
        }

        if (isThiefRunning)
        {
            StopAllCoroutines();
            isWandering = false;
            ChaseTarget(thiefTransform.position);
        }
        else if (isWandering)
        {
            MoveTowards(targetWanderPoint, wanderSpeed);
        }
    }

    IEnumerator WanderRoutine()
    {
        while (!isThiefRunning)
        {
            isWandering = true;
            targetWanderPoint = GetRandomPointAround(eggTransform.position, wanderRadius);
            
            while (Vector3.Distance(transform.position, targetWanderPoint) > 0.5f)
            {
                yield return null;
            }

            isWandering = false;
            yield return new WaitForSeconds(waitTimeAtPosition);
        }
    }

    private void MoveTowards(Vector3 target, float speed)
    {
        Vector3 targetGround = new Vector3(target.x, transform.position.y, target.z);
        transform.LookAt(targetGround);
        transform.position = Vector3.MoveTowards(transform.position, targetGround, speed * Time.deltaTime);
    }

    private void ChaseTarget(Vector3 target)
    {
        MoveTowards(target, chaseSpeed);
    }

    private Vector3 GetRandomPointAround(Vector3 center, float radius)
    {
        Vector2 randomCircle = Random.insideUnitCircle * radius;
        return new Vector3(center.x + randomCircle.x, center.y, center.z + randomCircle.y);
    }
}