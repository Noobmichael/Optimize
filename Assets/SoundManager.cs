using UnityEngine;
using UnityEngine.UI;

public class UISoundManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;
    public AudioClip sliderSound;
    public AudioClip MainThing;
    public AudioSource MusicSource;
    public BIOSManager biosManager;
    public AudioClip biosMusic;

    void Start()
    {
        MusicSource.PlayOneShot(MainThing);
        Button[] buttons = FindObjectsOfType<Button>(true);

        foreach (Button button in buttons)
        {
            button.onClick.AddListener(PlayClick);
        }

        Slider[] sliders = FindObjectsOfType<Slider>(true);

        foreach (Slider slider in sliders)
        {
            slider.onValueChanged.AddListener(PlaySlider);
        }
    }

    void PlayClick()
    {
        audioSource.PlayOneShot(clickSound);
    }

    void PlaySlider(float value)
    {
        audioSource.PlayOneShot(sliderSound);
    }
    public void PlayBios()
    {
        if (biosManager.isInBIOS == true)
        {
            MusicSource.Stop();
            MusicSource.PlayOneShot(biosMusic);
        } else if (biosManager.isInBIOS == false)
        {
            MusicSource.Stop();
            MusicSource.PlayOneShot(MainThing);
        }
    }
}
