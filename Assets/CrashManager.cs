using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CrashManager : MonoBehaviour
{

    public AudioClip explodeSound;
    public AudioClip fansSound;
    public AudioSource adSrc;
    public GameObject crashUI;
    public TextMeshProUGUI text;
    public GameObject creditsUI;
    public GameObject blackUi;
    public AudioClip crashSnd;
    public AudioClip music;
    public AudioSource musicSource;

    void Start()
    {
        StartCoroutine(StartCountdownToCrash());
    }

    public IEnumerator StartCountdownToCrash()
    {

        if (PerformanfceManager.TotalScoreBetween <= 30)
        {
        adSrc.PlayOneShot(fansSound);
        yield return new WaitForSeconds(3f);
        adSrc.Stop();
        adSrc.PlayOneShot(crashSnd);
        crashUI.SetActive(true);
        yield return new WaitForSeconds(1f);
        text.text = "Your PC will explode in:	5";
        musicSource.PlayOneShot(music);
        yield return new WaitForSeconds(1f);
        text.text = "Your PC will explode in:	4";
        yield return new WaitForSeconds(1f);
        text.text = "Your PC will explode in:	3";
        yield return new WaitForSeconds(1f);
        text.text = "Your PC will explode in:	2";
        yield return new WaitForSeconds(1f);
        text.text = "Your PC will explode in:	1";
        yield return new WaitForSeconds(1f);
        text.text = "Your PC will explode in:	Soon";
        yield return new WaitForSeconds(1f);
        blackUi.SetActive(true);
        adSrc.PlayOneShot(explodeSound);
        yield return new WaitForSeconds(1.5f);
        musicSource.volume = .9f;
        creditsUI.SetActive(true);
        }
    }
}
