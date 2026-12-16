using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    private const string MasterVolumeParam = "MasterVolume";
    private const string MusicVolumeParam = "MusicVolume";
    private const string SfxVolumeParam = "SfxVolume";
    private const float MinLinearVolume = 0.0001f;
    private const float MutedDb = -80f;
    private const float DbMultiplier = 20f;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Toggle _muteToggle;
    [SerializeField] private UiSoundPlayer _uiSoundPlayer;

    private void OnEnable()
    {
        _musicSlider.onValueChanged.AddListener(ApplyMusicVolume);
        _sfxSlider.onValueChanged.AddListener(ApplySfxVolume);
        _muteToggle.onValueChanged.AddListener(OnMuteToggleChanged);
    }

    private void OnDisable()
    {
        _musicSlider.onValueChanged.RemoveListener(ApplyMusicVolume);
        _sfxSlider.onValueChanged.RemoveListener(ApplySfxVolume);
        _muteToggle.onValueChanged.RemoveListener(OnMuteToggleChanged);
    }

    private void Start()
    {
        ApplyMusicVolume(_musicSlider.value);
        ApplySfxVolume(_sfxSlider.value);
        ApplyMuteState(_muteToggle.isOn);
    }

    private void ApplyMusicVolume(float sliderValue)
    {
        float safeValue = Mathf.Max(sliderValue, MinLinearVolume);
        _audioMixer.SetFloat(MusicVolumeParam, Mathf.Log10(safeValue) * DbMultiplier);
    }

    private void ApplySfxVolume(float sliderValue)
    {
        float safeValue = Mathf.Max(sliderValue, MinLinearVolume);
        _audioMixer.SetFloat(SfxVolumeParam, Mathf.Log10(safeValue) * DbMultiplier);
    }

    private void OnMuteToggleChanged(bool isMuted)
    {
        if (_uiSoundPlayer != null)
        {
            _uiSoundPlayer.PlayClick();
        }
        ApplyMuteState(isMuted);
    }

    private void ApplyMuteState(bool isMuted)
    {
        if (isMuted)
        {
            _audioMixer.SetFloat(MasterVolumeParam, MutedDb);
        }
        else
        {
            _audioMixer.SetFloat(MasterVolumeParam, 0f);
            ApplyMusicVolume(_musicSlider.value);
            ApplySfxVolume(_sfxSlider.value);
        }
    }
}
