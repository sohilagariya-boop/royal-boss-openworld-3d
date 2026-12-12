using UnityEngine;

public class MainWorld : MonoBehaviour
{
    public static MainWorld Instance { get; private set; }

    [Header("World & Player References")]
    public GameObject playerObject;
    public WorldMapConfig worldMapConfig;
    public EnvironmentCycleController environmentController;
    public MansionLuxuryController mansionController;
    public PoliceWantedSystem policeSystem;
    public VehicleSpawnController vehicleSpawner;
    public CameraModeController cameraController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void GoToZone(string zoneName)
    {
        if (worldMapConfig != null && playerObject != null)
        {
            worldMapConfig.TeleportPlayerToZone(playerObject, zoneName);
        }
    }

    public void SetWeather(int weatherIndex)
    {
        if (environmentController != null)
        {
            environmentController.SetWeatherMode(weatherIndex);
        }
    }

    public void ToggleMansionGate()
    {
        if (mansionController != null)
        {
            mansionController.ToggleGate();
        }
    }

    public void TriggerMoneyRain()
    {
        if (mansionController != null)
        {
            mansionController.TriggerMoneyRain();
        }
    }

    public void AddWantedStar(int stars = 1)
    {
        if (policeSystem != null)
        {
            policeSystem.IncreaseWanted(stars);
        }
    }
}
