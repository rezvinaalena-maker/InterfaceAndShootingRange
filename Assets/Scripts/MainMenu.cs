using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Панели экранов")]
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _aboutPanel;

    [Header("Кнопки главного меню")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _aboutButton;

    [Header("Кнопки возврата")]
    [SerializeField] private Button _settingsBackButton;
    [SerializeField] private Button _aboutBackButton;

    [Header("Звук интерфейса")]
    [SerializeField] private UiSoundPlayer _uiSoundPlayer;

    [Header("Событие запуска игры")]
    [SerializeField] private UnityEvent _onPlayClicked;

    private void OnEnable()
    {
        _playButton.onClick.AddListener(StartGame);
        _settingsButton.onClick.AddListener(ShowSettings);
        _aboutButton.onClick.AddListener(ShowAbout);
        _settingsBackButton.onClick.AddListener(OnBackClicked);
        _aboutBackButton.onClick.AddListener(OnBackClicked);
    }

    private void OnDisable()
    {
        _playButton.onClick.RemoveListener(StartGame);
        _settingsButton.onClick.RemoveListener(ShowSettings);
        _aboutButton.onClick.RemoveListener(ShowAbout);
        _settingsBackButton.onClick.RemoveListener(OnBackClicked);
        _aboutBackButton.onClick.RemoveListener(OnBackClicked);
    }

    private void Start()
    {
        ShowMainMenu();
    }

    private void PlayClickSound()
    {
        if (_uiSoundPlayer != null)
        {
            _uiSoundPlayer.PlayClick();
        }
    }

    private void OnBackClicked()
    {
        PlayClickSound();
        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        _mainMenuPanel.SetActive(true);
        _settingsPanel.SetActive(false);
        _aboutPanel.SetActive(false);
    }

    private void ShowSettings()
    {
        PlayClickSound();
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(true);
        _aboutPanel.SetActive(false);
    }

    private void ShowAbout()
    {
        PlayClickSound();
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(false);
        _aboutPanel.SetActive(true);
    }

    private void StartGame()
    {
        PlayClickSound();
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(false);
        _aboutPanel.SetActive(false);
        _onPlayClicked.Invoke();
    }
}
