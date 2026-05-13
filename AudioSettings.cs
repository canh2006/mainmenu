using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    public AudioMixer audioMixer;

    public Slider volumeSlider;
        public Toggle fullscreenToggle;

    void Start()
    {
        // Load volume đã lưu
        volumeSlider.value =
            PlayerPrefs.GetFloat(
                "Volume",
                1f
            );

        SetVolume(volumeSlider.value);
    }

    public void SetVolume(float volume)
    {
        // Chuyển slider thành decibel
        audioMixer.SetFloat(
            "Volume",
            Mathf.Log10(volume) * 20
        );

        // Save volume
        PlayerPrefs.SetFloat(
            "Volume",
            volume
        );
    }
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen =
            isFullscreen;

        PlayerPrefs.SetInt(
            "Fullscreen",
            isFullscreen ? 1 : 0
        );
    }
}