using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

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
    public AudioSource audiosourcv;
    public AudioClip audioClip;
    public GameObject canvasStartup;
    public bool cputhingapplied = false;


    public Slider ramSlider;
    public GameObject ramPage;
    public TextMeshProUGUI ramText;
    float previValue = 1;

    public Slider profileSlider;
    public TextMeshProUGUI profileText;
    float previProfile = 1;
    public GameObject restartPanel;
    public bool isInBIOS;
    public UISoundManager sfxManager;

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
        else if (overclockPage.activeSelf && Input.GetKeyDown(KeyCode.RightArrow))
        {
            overclockPage.SetActive(false);
            ramPage.SetActive(true);
        } else if (ramPage.activeSelf && Input.GetKeyDown(KeyCode.RightArrow))
        {
            ramPage.SetActive(false);
            biosMainPage.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            biosCanvas.SetActive(false);
            StartCoroutine(TurnOffBIOS());
        }
    } 

    public void ApplyOverclockedValue()
    {
        if (cputhingapplied) return;
        performanceManager.CPUScore += CPUFreq * 2;
        cputhingapplied = true;
    }

    public void ToggleRestartPanel()
    {
        restartPanel.SetActive(!restartPanel.activeSelf);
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
        isInBIOS = true;
        sfxManager.PlayBios();
        yield return new WaitForSeconds(0.01f);
    }

    public IEnumerator TurnOffBIOS()
    {
        canvasStartup.SetActive(true);
        yield return new WaitForSeconds(2);
        isInBIOS = false;
        sfxManager.PlayBios();
        canvasStartup.SetActive(false);
    }
    
    public void TurnOnBIOSReal()
    {
        StartCoroutine(TurnOnBIOS());
    }


    public void ChangeRamSpeed()
    {
        float ramSpeedSelected = ramSlider.value;

        if (previValue == 1)
        {
            performanceManager.AddRamValue(0);
        } else if (previValue == 2)
        {
            performanceManager.AddRamValue(-5);
        } else if (previValue == 3)
        {
            performanceManager.AddRamValue(-10);
        }

        if (ramSpeedSelected == 1)
        {
         ramText.text = "ram speed: 640mhz";
         performanceManager.AddRamValue(0);
         previValue = 1;
        } else if (ramSpeedSelected == 2)
        {
            ramText.text = "ram speed: 1280mhz";
            performanceManager.AddRamValue(5);
            previValue = 2;
        } else if (ramSpeedSelected == 3)
        {
            performanceManager.AddRamValue(10);
            ramText.text = "ram speed: 2560mhz";
            previValue = 3;
        }
    }

    public void ChangeRamProfile()
    {
        float profileSelected = profileSlider.value;

        if (previProfile == 1)
        {
            performanceManager.AddRamValue(0);
        } else if (previProfile == 2)
        {
            performanceManager.AddRamValue(-4);
        }

        if (profileSelected == 1)
        {
            profileText.text = "ram profile: abc";
            performanceManager.AddRamValue(0);
        } else if (profileSelected == 2)
        {
            profileText.text = "Ram profile: NBL";
            performanceManager.AddRamValue(4);
        }
    }
}
