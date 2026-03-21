using UnityEngine;
using UnityEngine.UI;

public class RockBar : MonoBehaviour
{
    public Slider slider;

    public void SetMaxRock(int rock)
    {
        slider.maxValue = rock;
        slider.value = rock;
    }

    public void SetRock(float health)
    {
        slider.value = health;
    }
}
