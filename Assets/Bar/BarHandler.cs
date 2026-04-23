using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BarHandler : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text sliderText;

    public void UpdateSlider(int currentValue, int maxValue)
    {
        float percentage = currentValue / (float)maxValue;
        slider.value = Mathf.Clamp(percentage, 0f, 1f);
        sliderText.text = $"{currentValue}/{maxValue}";
    }

    public void FillInDuration(float duration)
    {
        slider.value = 0;
        StartCoroutine(FillBar(duration));
    }

    private IEnumerator FillBar(float duration)
    {
        float time = 0f;
        while (time < duration)
        {
            yield return null;
            slider.value = time / duration;
            time += Time.deltaTime;
        }
    }
}
