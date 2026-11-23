using UnityEngine;

public class GameSceneInitializer : MonoBehaviour
{
    [SerializeField] private Transform playerSpawnPoint;

    [SerializeField] private CarData fallBackCar;

    private void Awake()
    {
        CarData carToSpawn = CarSelectionManager.SelectedCar != null ? CarSelectionManager.SelectedCar : fallBackCar;

        if(carToSpawn != null && carToSpawn.playableCarPrefab != null)
        {
            Instantiate(carToSpawn.playableCarPrefab, playerSpawnPoint.position, playerSpawnPoint.rotation);

        }
        else
        {
            Debug.LogError("Doğurulacak araç bulunamadı! FallBack Car ataması yapın!");
        }
    }
}
