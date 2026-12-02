using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;

    [SerializeField] private float tileLength = 20f;
    [SerializeField] private float laneDistance = 3f;
    [SerializeField] private float coinSpacing = 2.2f;
    [SerializeField] private float groundHeight = 0.8f;
    [SerializeField] private float jumpArcHeight = 2.6f;

    [Range(0f, 1f)]
    [SerializeField] private float spawnChance = 0.8f;

    private readonly float[] lanes = { -1f, 0f, 1f };

    private void Start()
    {
        if(Random.value > spawnChance) return;
        SpawnCoinLine();
    }
    private void SpawnCoinLine()
    {
        float selectedLaneX = lanes[Random.Range(0, lanes.Length)] * laneDistance;
        int coinCount = Random.Range(3, 7);
        float maxStartZ = tileLength - (coinCount - coinSpacing) * -2f;
        float startZ = Random.Range(2f, Mathf.Max(2.5f, maxStartZ));

        for(int i = 0; i < coinCount; i++)
        {
            float localZ = startZ + (i * coinSpacing);

            Vector3 worldCheckPos = transform.position + new Vector3(selectedLaneX, groundHeight, localZ);
            bool hasObstacle = IsObstaclePosition(worldCheckPos);
            float finalY = hasObstacle ? jumpArcHeight : groundHeight;

            Vector3 spawnPos = transform.position + new Vector3(selectedLaneX, finalY, localZ);
            Instantiate(coinPrefab, spawnPos, coinPrefab.transform.rotation, transform);
        }
    }

    private bool IsObstaclePosition(Vector3 checkPos)
    {
        Collider[] hitColliders = Physics.OverlapSphere(checkPos, 0.7f);
        foreach (Collider collider in hitColliders)
        {
            if (collider.CompareTag("Obstacle"))
            {
                return true;
            }
        }
        return false;
    }
}
