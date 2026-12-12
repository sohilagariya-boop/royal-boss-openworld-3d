using UnityEngine;

public class TrafficWaypointMover : MonoBehaviour
{
    [Header("Road Waypoints & Speed")]
    public Transform[] waypoints;
    public float moveSpeed = 10f;
    public float turnSpeed = 6f;
    public float waypointReachDistance = 1.5f;

    private int currentIndex = 0;

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentIndex];
        if (target == null) return;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude <= waypointReachDistance)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
            return;
        }

        Vector3 dir = toTarget.normalized;
        if (dir.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                turnSpeed * Time.deltaTime
            );
            transform.position += dir * moveSpeed * Time.deltaTime;
        }
    }
}
