using UnityEngine;
using UnityEngine.UI;

public class UISoundManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;
    public AudioClip sliderSound;

    void Start()
    {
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
}
