using UnityEngine;

public class CameraModeController : MonoBehaviour
{
    [Header("Camera & Selfie Mounts")]
    public Camera mainCamera;
    public Transform normalCameraMount;
    public Transform selfieCameraMount;
    public float smoothSpeed = 12f;

    [Header("State")]
    public bool isSelfieMode = false;

    private void LateUpdate()
    {
        if (mainCamera == null) return;

        Transform targetMount = isSelfieMode ? selfieCameraMount : normalCameraMount;
        if (targetMount == null) return;

        mainCamera.transform.position = Vector3.Lerp(
            mainCamera.transform.position,
            targetMount.position,
            smoothSpeed * Time.deltaTime
        );
        mainCamera.transform.rotation = Quaternion.Slerp(
            mainCamera.transform.rotation,
            targetMount.rotation,
            smoothSpeed * Time.deltaTime
        );
    }

    public void ToggleSelfieMode()
    {
        isSelfieMode = !isSelfieMode;
    }

    public void SetSelfieMode(bool enabled)
    {
        isSelfieMode = enabled;
    }

    public void CapturePhoto(string filePrefix = "RoyalBossPhoto")
    {
        string fileName = filePrefix + "_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
        ScreenCapture.CaptureScreenshot(fileName);
        Debug.Log("[Camera] Screenshot captured: " + fileName);
    }
}
