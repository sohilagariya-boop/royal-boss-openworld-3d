using UnityEngine;

public class GameSceneBootstrap : MonoBehaviour
{
    [Header("Startup References")]
    public GameObject playerObject;
    public Transform initialSpawnPoint;
    public WorldMapConfig worldMapConfig;
    public string startZoneName = "RoyalMansion";
    public long startingCash = 25000000;

    private void Start()
    {
        if (EconomyManager.Instance != null && startingCash > 0)
        {
            EconomyManager.Instance.cash = startingCash;
        }

        if (playerObject != null)
        {
            if (worldMapConfig != null && worldMapConfig.TeleportPlayerToZone(playerObject, startZoneName))
            {
                return;
            }

            if (initialSpawnPoint != null)
            {
                playerObject.transform.position = initialSpawnPoint.position;
                playerObject.transform.rotation = initialSpawnPoint.rotation;
            }
        }
    }
}
