using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class BIOSManager : MonoBehaviour
{
    public UnityEngine.UI.Slider freqSlider;
    public TMPro.TMP_Text freqText;
    public GameObject biosCanvas;
    public GameObject biosMainPage;
    public GameObject overclockPage;
    public TMPro.TMP_Text stabilityText;
    public float CPUFreq;
    public PerformanfceManager performanceManager;
    public bool canEscape = false;
    public GameObject bottomBar;

    public void UpdateFreqText()
    {
        CPUFreq = freqSlider.value;
        freqText.text = CPUFreq.ToString("F2") + " GHz";
    }

    void Update()
    {
        if (biosMainPage.activeSelf && Input.GetKeyDown(KeyCode.RightArrow))
        {
            biosMainPage.SetActive(false);
            overclockPage.SetActive(true);
        }
        else if (overclockPage.activeSelf && Input.GetKeyDown(KeyCode.LeftArrow))
        {
            overclockPage.SetActive(false);
            biosMainPage.SetActive(true);
        }

        if (canEscape && Input.GetKeyDown(KeyCode.Escape))
        {
            biosCanvas.SetActive(false);
        }
    } 

    public void ApplyOverclockedValue()
    {
        performanceManager.CPUScore += CPUFreq * 2;
    }

    public void RunStabilityTest()
    {
        if (CPUFreq < 1.2)
        { stabilityText.text = "Too Little!";}
        else if (CPUFreq > 1.7)
        { stabilityText.text = "Too Much!";}
        else
        { stabilityText.text = "Perfect!"; canEscape = true; bottomBar.SetActive(true); ApplyOverclockedValue();}

    }

    public IEnumerator TurnOnBIOS()
    {
        biosCanvas.SetActive(true);
        yield return new WaitForSeconds(3);
        biosMainPage.SetActive(true);
    }
    
    public void TurnOnBIOSReal()
    {
        StartCoroutine(TurnOnBIOS());
    }
}
