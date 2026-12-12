using System;
using UnityEngine;

[Serializable]
public struct WorldZonePoint
{
    public string zoneName;
    public Transform anchorTransform;
    public Vector3 customOffset;
}

public class WorldMapConfig : MonoBehaviour
{
    [Header("Custom Map & Zone Anchors")]
    public string mapThemeName = "Royal Island Variant B";
    public WorldZonePoint[] worldZones;

    public bool TeleportPlayerToZone(GameObject player, string targetZoneName)
    {
        if (player == null || worldZones == null) return false;

        foreach (WorldZonePoint zone in worldZones)
        {
            if (string.Equals(zone.zoneName, targetZoneName, StringComparison.OrdinalIgnoreCase))
            {
                Vector3 targetPos = zone.anchorTransform != null
                    ? zone.anchorTransform.position + zone.customOffset
                    : zone.customOffset;

                player.transform.position = targetPos;
                if (zone.anchorTransform != null)
                {
                    player.transform.rotation = zone.anchorTransform.rotation;
                }
                return true;
            }
        }
        return false;
    }
}
