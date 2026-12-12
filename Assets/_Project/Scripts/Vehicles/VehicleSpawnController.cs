using UnityEngine;

public class VehicleSpawnController : MonoBehaviour
{
    [Header("Spawn Position & Reference")]
    public Transform spawnAnchor;
    public bool replacePreviousSpawn = true;

    private GameObject lastSpawnedVehicle;

    public void SpawnVehicle(GameObject vehiclePrefab)
    {
        if (vehiclePrefab == null || spawnAnchor == null) return;

        if (replacePreviousSpawn && lastSpawnedVehicle != null)
        {
            Destroy(lastSpawnedVehicle);
        }

        lastSpawnedVehicle = Instantiate(
            vehiclePrefab,
            spawnAnchor.position,
            spawnAnchor.rotation
        );
    }
}
