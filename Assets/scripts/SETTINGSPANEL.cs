using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    public Slider musicSlider;
    public Slider soundSlider;

    void OnEnable()
    {
        if (AudioManager.Instance != null)
        {
            // Update slider values to live AudioManager values
            musicSlider.value = AudioManager.Instance.GetbgMusicVolume();
            soundSlider.value = AudioManager.Instance.GetsoundFXVolume();

            // Remove old listeners to avoid stacking
            musicSlider.onValueChanged.RemoveAllListeners();
            soundSlider.onValueChanged.RemoveAllListeners();

            // Add listeners again pointing to the live AudioManager
            musicSlider.onValueChanged.AddListener(AudioManager.Instance.SetbgMusicVolume);
            soundSlider.onValueChanged.AddListener(AudioManager.Instance.SetsoundFXVolume);
        }
    }
}
