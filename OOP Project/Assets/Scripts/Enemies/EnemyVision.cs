using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask obstacleMask;

    [SerializeField] private float eyeHeight = 1.5f;

    public Transform FindVisibleTarget(float viewRadius, float viewAngle)
    {
        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;

        Collider[] targetInViewRadius = Physics.OverlapSphere(eyePosition, viewRadius, targetMask);

        for(int i = 0; i < targetInViewRadius.Length; i++)
        {
            Transform target = targetInViewRadius[i].transform;
            Vector3 targetCenter = target.position + Vector3.up * 1f;

            Vector3 dirToTarget = (targetCenter - eyePosition).normalized;

            if (Vector3.Angle(transform.forward,dirToTarget)<viewAngle / 2f)
            {
                float dstToTarget = Vector3.Distance(eyePosition, targetCenter);
                if (!Physics.Raycast(eyePosition, dirToTarget, dstToTarget, obstacleMask))
                {
                    return target;
                }
            }
        }

        return null;
    }
}
