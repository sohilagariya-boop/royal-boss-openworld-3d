using UnityEngine;

public class AircraftFlightController : MonoBehaviour
{
    [Header("Flight Tuning")]
    public float forwardThrust = 35f;
    public float climbSpeed = 12f;
    public float yawTurnSpeed = 60f;
    public float pitchTurnSpeed = 45f;
    public Transform rotorOrPropeller;
    public float rotorSpinSpeed = 900f;

    [Header("Runtime Controls")]
    public float throttleInput = 0f;
    public float verticalInput = 0f;
    public float turnInput = 0f;

    private void Update()
    {
        if (rotorOrPropeller != null)
        {
            rotorOrPropeller.Rotate(Vector3.up * rotorSpinSpeed * Time.deltaTime);
        }

        float forward = throttleInput != 0f ? throttleInput : Input.GetAxis("Vertical");
        float turn = turnInput != 0f ? turnInput : Input.GetAxis("Horizontal");

        transform.position += transform.forward * forward * forwardThrust * Time.deltaTime;
        transform.position += Vector3.up * verticalInput * climbSpeed * Time.deltaTime;
        transform.Rotate(Vector3.up * turn * yawTurnSpeed * Time.deltaTime);
        transform.Rotate(Vector3.right * (-verticalInput * 0.5f) * pitchTurnSpeed * Time.deltaTime);
    }

    public void SetThrottle(float value) => throttleInput = Mathf.Clamp(value, -1f, 1f);
    public void SetVertical(float value) => verticalInput = Mathf.Clamp(value, -1f, 1f);
    public void SetTurn(float value) => turnInput = Mathf.Clamp(value, -1f, 1f);
}
