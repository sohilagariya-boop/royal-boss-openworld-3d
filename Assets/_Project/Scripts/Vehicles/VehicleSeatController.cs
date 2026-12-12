using UnityEngine;

public class VehicleSeatController : MonoBehaviour
{
    [Header("Player & Vehicle Components")]
    public GameObject playerObject;
    public MonoBehaviour vehicleControlScript;
    public Transform driverSeat;
    public Transform exitPoint;
    public Transform[] passengerSeats;
    public BodyguardController[] bodyguardsToBoard;

    [Header("State")]
    public bool isPlayerInside = false;

    public void ToggleEnterExit()
    {
        if (isPlayerInside)
        {
            ExitVehicle();
        }
        else
        {
            EnterVehicle();
        }
    }

    public void EnterVehicle()
    {
        if (playerObject == null || driverSeat == null) return;

        isPlayerInside = true;
        playerObject.transform.SetParent(driverSeat);
        playerObject.transform.localPosition = Vector3.zero;
        playerObject.transform.localRotation = Quaternion.identity;

        if (vehicleControlScript != null)
        {
            vehicleControlScript.enabled = true;
        }

        if (bodyguardsToBoard != null && passengerSeats != null)
        {
            int count = Mathf.Min(bodyguardsToBoard.Length, passengerSeats.Length);
            for (int i = 0; i < count; i++)
            {
                if (bodyguardsToBoard[i] != null && passengerSeats[i] != null)
                {
                    bodyguardsToBoard[i].EnterVehicle(passengerSeats[i]);
                }
            }
        }
    }

    public void ExitVehicle()
    {
        if (vehicleControlScript != null)
        {
            vehicleControlScript.enabled = false;
        }

        if (bodyguardsToBoard != null)
        {
            foreach (BodyguardController guard in bodyguardsToBoard)
            {
                if (guard != null)
                {
                    guard.ExitVehicle();
                }
            }
        }

        if (playerObject != null)
        {
            playerObject.transform.SetParent(null);
            if (exitPoint != null)
            {
                playerObject.transform.position = exitPoint.position;
                playerObject.transform.rotation = exitPoint.rotation;
            }
        }

        isPlayerInside = false;
    }
}
