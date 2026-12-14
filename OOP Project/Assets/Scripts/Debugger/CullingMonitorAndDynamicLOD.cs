using UnityEngine;

public class CullingMonitorAndDynamicLOD : MonoBehaviour
{
    [SerializeField] private bool enableOcclusionCulling = true;

    [Range(0.2f, 2.0f)]
    [SerializeField] private float lodBias = 1.0f;

    [SerializeField] private float maxRenderDistance = 35f;

    [SerializeField] private Transform dynamicObjectsContainer;

    private Camera _mainCamera;
    private Renderer[] _dynamicRederers;
    private float _maxDistanceSqr;

    private void Awake()
    {
        _mainCamera = Camera.main;
        _maxDistanceSqr = maxRenderDistance * maxRenderDistance;

        if (dynamicObjectsContainer != null)
        {
            _dynamicRederers = dynamicObjectsContainer.GetComponentsInChildren<Renderer>();
        }
    }

    private void Update()
    {
        if (_mainCamera != null && _mainCamera.useOcclusionCulling != enableOcclusionCulling)
        {
            _mainCamera.useOcclusionCulling = enableOcclusionCulling;
        }

        if (!Mathf.Approximately(QualitySettings.lodBias, lodBias))
        {
            QualitySettings.lodBias = lodBias;
        }

        UpdateDynamicObjectsVisibility();

    }

    private void UpdateDynamicObjectsVisibility()
    {
        if (_dynamicRederers == null || _mainCamera == null) return;

        Vector3 camPos = _mainCamera.transform.position;

        for (int i = 0; i < _dynamicRederers.Length; i++)
        {
            Renderer rend = _dynamicRederers[i];
            if (rend == null) continue;

            float sqrDist = (rend.transform.position - camPos).sqrMagnitude;

            bool shouldBeVisible = sqrDist <= _maxDistanceSqr;

            if(rend.enabled != shouldBeVisible)
            {
                rend.enabled = shouldBeVisible;
            }
        }
    }
}
