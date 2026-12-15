using UnityEngine;
using UnityEngine.UI;

public class Bar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void SetCurrentValue(float value)
    {
        slider.value = value;
    }

    public void SetMaxValue(float maxValue, bool fill)
    {
        slider.maxValue = maxValue;
        if (fill)
            slider.value = maxValue;
        else
            slider.value = 0;
    }
}
