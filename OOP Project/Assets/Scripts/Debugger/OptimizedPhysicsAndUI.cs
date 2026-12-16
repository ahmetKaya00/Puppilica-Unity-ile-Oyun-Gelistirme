using TMPro;
using UnityEngine;

public class OptimizedPhysicsAndUI : MonoBehaviour
{
    [SerializeField] private float rayDistance = 20f;

    [SerializeField] private LayerMask targetLayerMask;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI hitCountText;

    private readonly RaycastHit[] _raycastHits = new RaycastHit[10];

    private Transform _cachedTransform;
    private int _simuletedScore;

    private void Awake()
    {
        _cachedTransform = transform;
    }

    private void FixedUpdate()
    {
        PerformedNonAllocRaycast();
    }
    private void Update()
    {
        _simuletedScore++;
        UpdateDynamicUI(_simuletedScore);
    }

    private void PerformedNonAllocRaycast()
    {
        int hitCount = Physics.RaycastNonAlloc(
            origin: _cachedTransform.position,
            direction: _cachedTransform.forward,
            results: _raycastHits,
            maxDistance: rayDistance,
            layerMask: targetLayerMask
            );

        Debug.DrawRay(_cachedTransform.position, _cachedTransform.forward*rayDistance, hitCount>0?Color.green:Color.red);

        if(hitCount != null)
        {
            hitCountText.SetText("Algılanan obje: {0}", hitCount);

        }
    }

    private void UpdateDynamicUI(int currentScore)
    {
        if(scoreText != null)
        {
            scoreText.SetText("Skor: {0}", currentScore);
        }
    }
}
