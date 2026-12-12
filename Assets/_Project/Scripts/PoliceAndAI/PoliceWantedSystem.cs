using UnityEngine;

public class PoliceWantedSystem : MonoBehaviour
{
    [Header("Wanted Level (0 to 5 Stars)")]
    [Range(0, 5)]
    public int wantedLevel = 0;

    [Header("Police Chase Setup")]
    public GameObject policeCarPrefab;
    public Transform[] policeSpawnPoints;

    public void IncreaseWanted(int stars = 1)
    {
        wantedLevel = Mathf.Clamp(wantedLevel + stars, 0, 5);
        SpawnPoliceCars(wantedLevel);
    }

    public void ClearWanted()
    {
        wantedLevel = 0;
    }

    private void SpawnPoliceCars(int count)
    {
        if (policeCarPrefab == null || policeSpawnPoints == null || policeSpawnPoints.Length == 0) return;

        int units = Mathf.Min(count, policeSpawnPoints.Length);
        for (int i = 0; i < units; i++)
        {
            Transform pt = policeSpawnPoints[i];
            if (pt != null)
            {
                Instantiate(policeCarPrefab, pt.position, pt.rotation);
            }
        }
    }
}
