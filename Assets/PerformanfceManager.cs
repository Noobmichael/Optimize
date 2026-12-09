using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerformanfceManager : MonoBehaviour
{
    public TMPro.TMP_Text CPUText;
    public TMPro.TMP_Text GPUText;
    public TMPro.TMP_Text RAMText;
    public TMPro.TMP_Text TotalScoreText;
    public GameObject BenchmarkFinishedUI;

    public float CPUScore = 3;
    public float GPUScore = 0;
    public float RAMScore = 8;
    public float TotalScore = 11;
    public static float TotalScoreBetween = 11;

    public void RunBenchmark()
    {
        CPUText.text = "CPU : " + CPUScore.ToString("F0");
        GPUText.text = "GPU : " + GPUScore.ToString();
        RAMText.text = "RAM : " + RAMScore.ToString();
        TotalScore = CPUScore + GPUScore + RAMScore;
        TotalScoreBetween = CPUScore + GPUScore + RAMScore;
        TotalScoreText.text = "Total Score: " + TotalScore.ToString("F0") + "/100";
        BenchmarkFinishedUI.SetActive(true);
    }

    public void AddCpuPower(float addedValue)
    {
        CPUScore += addedValue;
    }

    public void AddGPUValue(float addedValue)
    {
        GPUScore += addedValue;
    }

    public void AddRamValue(float addedValue)
    {
        RAMScore += addedValue;
    }
}
