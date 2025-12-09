using UnityEngine;
using UnityEngine.UI;

public class MusicController : MonoBehaviour
{
    public Slider slider;
    public AudioSource audioSource;

    void Start()
    {
        slider.value = 100;
        slider.onValueChanged.AddListener(delegate { ChangeVolume(); });
    

    }

    private void ChangeVolume()
    {
        audioSource.volume = slider.value;
    }
}
