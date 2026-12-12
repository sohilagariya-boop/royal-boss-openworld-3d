using UnityEngine;

public class AdMobPlaceholderController : MonoBehaviour
{
    [Header("Ad Control Toggle")]
    public bool enableAds = false;

    [Header("Ad Unit IDs (Replace Before Release)")]
    public string bannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
    public string interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
    public string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";

    public void ShowBanner()
    {
        if (!enableAds) return;
        Debug.Log("[AdMob] Banner requested: " + bannerAdUnitId);
    }

    public void ShowInterstitial()
    {
        if (!enableAds) return;
        Debug.Log("[AdMob] Interstitial requested: " + interstitialAdUnitId);
    }

    public void ShowRewardedForUnlock(string itemName)
    {
        if (!enableAds) return;
        Debug.Log("[AdMob] Rewarded ad requested for: " + itemName + " (" + rewardedAdUnitId + ")");
    }
}
