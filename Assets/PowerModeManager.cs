using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerModeManager : MonoBehaviour
{
    public PerformanfceManager performanfceManager;
    public TextMeshProUGUI text;
    public Slider slider;

    private int previousValue = 2;

    public void ChangedValue()
    {
        int value = Mathf.RoundToInt(slider.value);

        if (previousValue == 1)
        {
            performanfceManager.AddCpuPower(5);
        }
        else if (previousValue == 3)
        {
            performanfceManager.AddCpuPower(-12);
            performanfceManager.AddGPUValue(-4);
        }

        if (value == 1)
        {
            text.text = "Power Mode: Low";
            performanfceManager.AddCpuPower(-5);
        }
        else if (value == 2)
        {
            text.text = "Power Mode: Standard (Default)";
        }
        else if (value == 3)
        {
            text.text = "Power Mode: ULTRA MEGA HIGH";
            performanfceManager.AddCpuPower(12);
            performanfceManager.AddGPUValue(4);
        }

        previousValue = value;
    }
}