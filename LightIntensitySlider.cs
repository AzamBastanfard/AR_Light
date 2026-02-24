using UnityEngine;
using UnityEngine.UI;

public class LightIntensitySlider : MonoBehaviour
{
    public Light sunLight; // Directional Light شما
    public Slider intensitySlider; // اسلایدر UI شما

    void Start()
    {
        // مطمئن شوید که اسلایدر به Directional Light متصل است.
        if (sunLight == null)
        {
            Debug.LogError("Sun Light not assigned to LightIntensitySlider script!");
            return;
        }
        if (intensitySlider == null)
        {
            intensitySlider = GetComponent<Slider>();
            if (intensitySlider == null)
            {
                Debug.LogError("Slider component not found on this GameObject or assigned!");
                return;
            }
        }

        // تنظیم محدوده اسلایدر (مثلاً 0 تا 1 برای شدت نور)
        intensitySlider.minValue = 0f;
        intensitySlider.maxValue = 1.5f; // می‌توانید حداکثر شدت نور را تغییر دهید
        intensitySlider.value = sunLight.intensity; // مقدار اولیه اسلایدر را روی شدت فعلی نور تنظیم کنید

        // اضافه کردن شنونده برای زمانی که مقدار اسلایدر تغییر می‌کند
        intensitySlider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    void OnSliderValueChanged(float value)
    {
        sunLight.intensity = value;
    }
}