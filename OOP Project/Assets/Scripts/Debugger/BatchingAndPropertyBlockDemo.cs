using UnityEngine;

public class BatchingAndPropertyBlockDemo : MonoBehaviour
{
    [SerializeField] private GameObject cubePrefab;
    [SerializeField] private int spawnCount = 500;
    [SerializeField] private float spawnRadius = 15f;

    [SerializeField] private bool usePropertyBlock = true;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private MaterialPropertyBlock _propertyBlock;

    private void Start()
    {
        if (cubePrefab == null)
        {
            Debug.LogError("Prefab Ata");
            return;
        }

        _propertyBlock = new MaterialPropertyBlock();
        SpawnAndColorObjects();
    }

    private void SpawnAndColorObjects()
    {
        for (int i = 0; i < spawnCount; i++)
        {

            Vector3 randomPos = transform.position + Random.insideUnitSphere * spawnRadius;
            randomPos.y = Mathf.Abs(randomPos.y) + 0.5f;

            GameObject obj = Instantiate(cubePrefab, randomPos, Quaternion.identity, transform);
            MeshRenderer meshRenderer = obj.GetComponent<MeshRenderer>();

            Color randomColor = Random.ColorHSV(0f, 1f, 0.7f, 1, 0.8f, 1f);

            if (usePropertyBlock)
            {
                meshRenderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetColor(BaseColorId, randomColor);
                meshRenderer.SetPropertyBlock(_propertyBlock);
            }
            else
            {
                meshRenderer.material.color = randomColor;
            }
        }
    }
}
