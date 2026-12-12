using UnityEngine;

public class BodyguardController : MonoBehaviour
{
    [Header("Follow & Seat Targets")]
    public Transform playerTarget;
    public Transform assignedVehicleSeat;
    public float followSpeed = 5f;
    public float stopDistance = 3f;

    [Header("State")]
    public bool isInVehicle = false;

    private void Update()
    {
        if (isInVehicle && assignedVehicleSeat != null)
        {
            transform.position = assignedVehicleSeat.position;
            transform.rotation = assignedVehicleSeat.rotation;
            return;
        }

        if (playerTarget == null) return;

        float distance = Vector3.Distance(transform.position, playerTarget.position);
        if (distance > stopDistance)
        {
            Vector3 direction = (playerTarget.position - transform.position).normalized;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction),
                    10f * Time.deltaTime
                );
                transform.position += direction * followSpeed * Time.deltaTime;
            }
        }
    }

    public void EnterVehicle(Transform seatTransform)
    {
        assignedVehicleSeat = seatTransform;
        isInVehicle = assignedVehicleSeat != null;
    }

    public void ExitVehicle()
    {
        isInVehicle = false;
        assignedVehicleSeat = null;
    }
}
