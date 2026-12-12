using UnityEngine;

public class WardrobeController : MonoBehaviour
{
    [Header("Character Customization Slots")]
    public GameObject[] outfits;
    public GameObject[] glasses;
    public GameObject[] headwear;

    public void EquipOutfit(int index) => SetActiveIndex(outfits, index);
    public void EquipGlasses(int index) => SetActiveIndex(glasses, index);
    public void EquipHeadwear(int index) => SetActiveIndex(headwear, index);

    private void SetActiveIndex(GameObject[] group, int activeIndex)
    {
        if (group == null) return;
        for (int i = 0; i < group.Length; i++)
        {
            if (group[i] != null)
            {
                group[i].SetActive(i == activeIndex);
            }
        }
    }
}
