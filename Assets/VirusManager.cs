using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VirusManager : MonoBehaviour
{
    public GameObject virusPrefab;
    public RectTransform canvasRect;
    public float spawnInterval = 1f;
    public bool canVirus = false;
    public int virusCount = 0;
    public TMPro.TMP_Text antivirusText;
    public UnityEngine.UI.Button antivirusButton;
    public UnityEngine.UI.Button freeRamSiteBtn;
    public GameObject Ending;
    public AudioClip music;
    public AudioSource audioSource;
    public AudioSource musicSource;

    public void SpawnVirus(Vector3 position)
    {
        GameObject virus = Instantiate(virusPrefab, canvasRect);

        RectTransform virusRect = virus.GetComponent<RectTransform>();

        float halfWidth = canvasRect.rect.width / 4;
        float halfHeight = canvasRect.rect.height / 4;

        virusRect.anchoredPosition = new Vector2(
            Random.Range(-halfWidth, halfWidth),
            Random.Range(-halfHeight, halfHeight)
        );

        virusCount++;
    }

    public IEnumerator BeginVirusing()
    {
        while (canVirus && virusCount < 50)
        {
            SpawnVirus(Vector3.zero);
            yield return new WaitForSeconds(spawnInterval);
        } 

        if (virusCount >= 40)
        {
            musicSource.Stop();
            audioSource.PlayOneShot(music);
            Ending.SetActive(true);
        }
    }

    public void StartVirusing()
    {
        if (canVirus) return;

        canVirus = true;
        antivirusText.text = "WARNING: VIRUS DETECTED!";
        antivirusText.color = Color.red;
        StartCoroutine(BeginVirusing());
    }

    public IEnumerator ResetCycle()
    {
        if (virusCount < 50 )
        {
            yield return new WaitForSeconds(10f);
            canVirus = true;
            StartVirusing();
        }
    }

    public void ToggleAntivirus()
    {
        canVirus = false;
        antivirusText.text = "ANTIVIRUS ACTIVATED";
        freeRamSiteBtn.interactable = false;
        antivirusText.color = Color.green;
        antivirusButton.interactable = false;
    }
}
