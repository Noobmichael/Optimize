using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerformanfceManager : MonoBehaviour
{
    public TMPro.TMP_Text CPUText;
    public TMPro.TMP_Text GPUText;
    public TMPro.TMP_Text RAMText;
    public TMPro.TMP_Text FPSText;
    public TMPro.TMP_Text TotalScoreText;
    public GameObject BenchmarkFinishedUI;

    public float CPUScore = 3;
    public float GPUScore = 0;
    public float RAMScore = 8;
    public int FPSCount = 3;
    public float TotalScore = 11;

    public void RunBenchmark()
    {
        CPUText.text = "CPU : " + CPUScore.ToString("F0");
        GPUText.text = "GPU : " + GPUScore.ToString();
        RAMText.text = "RAM : " + RAMScore.ToString();
        FPSText.text = "FPS : " + FPSCount.ToString();
        TotalScore = CPUScore + GPUScore + RAMScore;
        TotalScoreText.text = "Total Score: " + TotalScore.ToString("F0") + "/100" + " | " + FPSCount.ToString() + "FPS";
        BenchmarkFinishedUI.SetActive(true);
    }
}
