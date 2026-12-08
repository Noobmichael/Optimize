using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.Rendering.UI;

public class JunkCleanerMngr : MonoBehaviour
{
    public Image progressBarPanel;
    public GameObject cleaningUI;
    public PerformanfceManager performanceManager;
    public GameObject junkCleanerAppUICon;
    public Button cleanBtn;

    public void StartCleaning()
    {
        StartCoroutine(CleanJunk());
    }

    private IEnumerator CleanJunk()
    {
        cleaningUI.SetActive(true);
        cleanBtn.interactable = false;
        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime * .1f;
            progressBarPanel.fillAmount = progress;
            yield return null;
        }
        cleaningUI.SetActive(false);
        performanceManager.RAMScore += 2;
    }

    public void InstallJunkCleaner()
    {
        junkCleanerAppUICon.SetActive(true);
    }
}
