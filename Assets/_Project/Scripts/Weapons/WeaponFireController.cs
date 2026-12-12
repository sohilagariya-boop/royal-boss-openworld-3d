using UnityEngine;

public class WeaponFireController : MonoBehaviour
{
    [Header("Fire Setup")]
    public Transform firePoint;
    public GameObject projectilePrefab;
    public ParticleSystem muzzleFlash;
    public float projectileSpeed = 60f;
    public float fireCooldown = 0.25f;

    [Header("Police Wanted Hook")]
    public bool triggerWantedOnFire = true;
    public int starsToAdd = 1;
    public float wantedTriggerInterval = 3f;

    private float nextFireTime = 0f;
    private float nextWantedTime = 0f;

    public void FireWeapon()
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireCooldown;

        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        if (projectilePrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = firePoint.forward * projectileSpeed;
            }
            Destroy(bullet, 3f);
        }

        if (triggerWantedOnFire && Time.time >= nextWantedTime && PoliceWantedSystem.InstanceExists())
        {
            nextWantedTime = Time.time + wantedTriggerInterval;
            FindAnyObjectByType<PoliceWantedSystem>()?.IncreaseWanted(starsToAdd);
        }
    }
}
