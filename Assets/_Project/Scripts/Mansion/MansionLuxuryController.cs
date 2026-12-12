using UnityEngine;

public class MansionLuxuryController : MonoBehaviour
{
    [Header("Sliding Gate Setup")]
    public Transform gateDoor;
    public Vector3 closedLocalPosition;
    public Vector3 openLocalPosition = new Vector3(0f, 0f, 5f);
    public float gateMoveSpeed = 3f;
    public bool isGateOpen = false;

    [Header("Money Rain Effect")]
    public ParticleSystem moneyRainParticles;
    public long bonusMoneyPerRain = 100000;

    private void Update()
    {
        if (gateDoor == null) return;

        Vector3 targetPos = isGateOpen ? openLocalPosition : closedLocalPosition;
        gateDoor.localPosition = Vector3.Lerp(
            gateDoor.localPosition,
            targetPos,
            gateMoveSpeed * Time.deltaTime
        );
    }

    public void ToggleGate()
    {
        isGateOpen = !isGateOpen;
    }

    public void SetGateOpen(bool open)
    {
        isGateOpen = open;
    }

    public void TriggerMoneyRain()
    {
        if (moneyRainParticles != null)
        {
            moneyRainParticles.Play();
        }

        if (EconomyManager.Instance != null && bonusMoneyPerRain > 0)
        {
            EconomyManager.Instance.AddMoney(bonusMoneyPerRain);
        }
    }
}
