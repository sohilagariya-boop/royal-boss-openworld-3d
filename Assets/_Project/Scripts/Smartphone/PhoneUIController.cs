using UnityEngine;

public class PhoneUIController : MonoBehaviour
{
    [Header("Smartphone Root & App Panels")]
    public GameObject phonePanel;
    public GameObject homeScreen;
    public GameObject vehicleAppPanel;
    public GameObject weaponAppPanel;
    public GameObject cameraAppPanel;
    public GameObject bankAppPanel;

    public void TogglePhone()
    {
        if (phonePanel == null) return;
        bool nextState = !phonePanel.activeSelf;
        phonePanel.SetActive(nextState);
        if (nextState)
        {
            OpenHome();
        }
    }

    public void OpenHome() => SetActivePanel(homeScreen);
    public void OpenVehicleApp() => SetActivePanel(vehicleAppPanel);
    public void OpenWeaponApp() => SetActivePanel(weaponAppPanel);
    public void OpenCameraApp() => SetActivePanel(cameraAppPanel);
    public void OpenBankApp() => SetActivePanel(bankAppPanel);

    private void SetActivePanel(GameObject targetPanel)
    {
        if (homeScreen != null) homeScreen.SetActive(targetPanel == homeScreen);
        if (vehicleAppPanel != null) vehicleAppPanel.SetActive(targetPanel == vehicleAppPanel);
        if (weaponAppPanel != null) weaponAppPanel.SetActive(targetPanel == weaponAppPanel);
        if (cameraAppPanel != null) cameraAppPanel.SetActive(targetPanel == cameraAppPanel);
        if (bankAppPanel != null) bankAppPanel.SetActive(targetPanel == bankAppPanel);
    }
}
