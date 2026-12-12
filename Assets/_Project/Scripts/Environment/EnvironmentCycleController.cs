using UnityEngine;

public class EnvironmentCycleController : MonoBehaviour
{
    public enum WeatherType { Day, Night, Rain, Clouds }

    [Header("Day/Night Cycle")]
    public bool autoCycle = true;
    public float fullDaySeconds = 180f;
    public Light sunLight;

    [Header("Weather Effects")]
    public WeatherType currentWeather = WeatherType.Day;
    public ParticleSystem rainSystem;
    public GameObject cloudsObject;

    private void Update()
    {
        if (autoCycle && sunLight != null)
        {
            float degPerSec = 360f / Mathf.Max(10f, fullDaySeconds);
            sunLight.transform.Rotate(Vector3.right * degPerSec * Time.deltaTime);
        }
    }

    public void SetWeatherMode(int modeIndex)
    {
        currentWeather = (WeatherType)modeIndex;
        autoCycle = false;

        if (rainSystem != null)
        {
            if (currentWeather == WeatherType.Rain) rainSystem.Play();
            else rainSystem.Stop();
        }

        if (cloudsObject != null)
        {
            cloudsObject.SetActive(currentWeather == WeatherType.Clouds || currentWeather == WeatherType.Rain);
        }

        if (sunLight != null)
        {
            sunLight.intensity = (currentWeather == WeatherType.Night) ? 0.15f : 1.2f;
        }
    }
}
