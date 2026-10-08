using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer myMixer;
    [SerializeField] private Slider volumeSlider;

    private void Start()
    {
        SetVolume();
    }

    public void SetVolume()
    {
        float volume = volumeSlider.value;
        myMixer.SetFloat("Master", Mathf.Log10(volume)*20);
    }
}
