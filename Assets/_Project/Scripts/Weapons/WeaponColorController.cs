using UnityEngine;

public class WeaponColorController : MonoBehaviour
{
    [Header("Weapons & Renderers")]
    public GameObject[] weapons;
    public Renderer[] activeWeaponRenderers;
    public Color[] presetColors = new Color[]
    {
        Color.black,
        Color.red,
        Color.yellow,
        Color.white,
        new Color(0.1f, 0.6f, 1f)
    };

    private int currentWeaponIndex = 0;

    public void SelectWeapon(int index)
    {
        if (weapons == null || weapons.Length == 0) return;

        currentWeaponIndex = Mathf.Clamp(index, 0, weapons.Length - 1);
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
            {
                weapons[i].SetActive(i == currentWeaponIndex);
            }
        }
    }

    public void ApplyColorPreset(int colorIndex)
    {
        if (presetColors == null || presetColors.Length == 0) return;
        int safeIdx = Mathf.Clamp(colorIndex, 0, presetColors.Length - 1);
        ApplyCustomColor(presetColors[safeIdx]);
    }

    public void ApplyCustomColor(Color newColor)
    {
        if (activeWeaponRenderers == null) return;

        foreach (Renderer rend in activeWeaponRenderers)
        {
            if (rend != null && rend.material != null)
            {
                rend.material.color = newColor;
            }
        }
    }
}
