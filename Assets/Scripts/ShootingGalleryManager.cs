using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShootingGalleryManager : MonoBehaviour
{
    [Header("Параметры раунда")]
    [SerializeField] private float _roundDuration = 45f;

    [Header("Ссылки на механику")]
    [SerializeField] private TargetSpawner _spawner;
    [SerializeField] private ShootingWeapon _weapon;
    [SerializeField] private InputActionReference _pauseAction;

    [Header("Панели UI")]
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _hudPanel;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _resultsPanel;

    [Header("Тексты HUD и итогов")]
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _ammoText;
    [SerializeField] private TMP_Text _finalScoreText;

    [Header("Кнопки HUD, Паузы и Итогов")]
    [SerializeField] private Button _hudPauseButton;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _pauseToMenuButton;
    [SerializeField] private Button _playAgainButton;
    [SerializeField] private Button _resultsToMenuButton;

    [Header("Звук кнопок")]
    [SerializeField] private UiSoundPlayer _uiSoundPlayer;

    private int _score;
    private float _timeLeft;
    private bool _isRoundRunning;
    private bool _isPaused;
    private Coroutine _timerCoroutine;

    private void OnEnable()
    {
        _weapon.onAmmoChanged += UpdateAmmoUI;
        _weapon.onTargetScored += HandleTargetScored;

        _hudPauseButton.onClick.AddListener(PauseGame);
        _resumeButton.onClick.AddListener(ResumeGame);
        _pauseToMenuButton.onClick.AddListener(ReturnToMainMenu);
        _playAgainButton.onClick.AddListener(StartNewRound);
        _resultsToMenuButton.onClick.AddListener(ReturnToMainMenu);

        if (_pauseAction != null)
        {
            _pauseAction.action.Enable();
            _pauseAction.action.performed += OnPauseKeyPressed;
        }
    }

    private void OnDisable()
    {
        _weapon.onAmmoChanged -= UpdateAmmoUI;
        _weapon.onTargetScored -= HandleTargetScored;

        _hudPauseButton.onClick.RemoveListener(PauseGame);
        _resumeButton.onClick.RemoveListener(ResumeGame);
        _pauseToMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        _playAgainButton.onClick.RemoveListener(StartNewRound);
        _resultsToMenuButton.onClick.RemoveListener(ReturnToMainMenu);

        if (_pauseAction != null)
        {
            _pauseAction.action.performed -= OnPauseKeyPressed;
            _pauseAction.action.Disable();
        }
    }

    private void Start()
    {
        _hudPanel.SetActive(false);
        _pausePanel.SetActive(false);
        _resultsPanel.SetActive(false);
    }

    // Этот метод подключается к событию OnPlayClicked в MainMenu!
    public void StartNewRound()
    {
        PlayClick();
        Time.timeScale = 1f;
        _isPaused = false;
        _isRoundRunning = true;

        _score = 0;
        _timeLeft = _roundDuration;

        _mainMenuPanel.SetActive(false);
        _pausePanel.SetActive(false);
        _resultsPanel.SetActive(false);
        _hudPanel.SetActive(true);

        _spawner.ClearAllTargets();
        _spawner.StartSpawning();
        _weapon.ResetWeapon(true);

        UpdateScoreUI();
        UpdateTimerUI();
        UpdateAmmoUI();

        if (_timerCoroutine != null) StopCoroutine(_timerCoroutine);
        _timerCoroutine = StartCoroutine(RoundTimerRoutine());
    }

    private IEnumerator RoundTimerRoutine()
    {
        while (_timeLeft != 0f)
        {
            yield return null;
            _timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);
            UpdateTimerUI();
        }

        EndRound();
    }

    private void EndRound()
    {
        _isRoundRunning = false;
        _spawner.StopSpawning();
        _spawner.ClearAllTargets();
        _weapon.ResetWeapon(false);

        _hudPanel.SetActive(false);
        _pausePanel.SetActive(false);
        _resultsPanel.SetActive(true);

        _finalScoreText.text = "Итоговый счёт: " + _score;
    }

    private void OnPauseKeyPressed(InputAction.CallbackContext ctx)
    {
        if (!_isRoundRunning) return;

        if (_isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        if (!_isRoundRunning || _isPaused) return;

        PlayClick();
        _isPaused = true;
        Time.timeScale = 0f;
        _weapon.SetCanShoot(false);
        _pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!_isPaused) return;

        PlayClick();
        _isPaused = false;
        Time.timeScale = 1f;
        _weapon.SetCanShoot(true);
        _pausePanel.SetActive(false);
    }

    public void ReturnToMainMenu()
    {
        PlayClick();
        Time.timeScale = 1f;
        _isPaused = false;
        _isRoundRunning = false;

        if (_timerCoroutine != null) StopCoroutine(_timerCoroutine);
        _spawner.StopSpawning();
        _spawner.ClearAllTargets();
        _weapon.ResetWeapon(false);

        _hudPanel.SetActive(false);
        _pausePanel.SetActive(false);
        _resultsPanel.SetActive(false);
        _mainMenuPanel.SetActive(true);
    }

    private void HandleTargetScored()
    {
        if (!_isRoundRunning) return;
        _score += _weapon.LastHitPoints;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        _scoreText.text = "Счёт: " + _score;
    }

    private void UpdateTimerUI()
    {
        _timerText.text = "Время: " + Mathf.CeilToInt(_timeLeft);
    }

    private void UpdateAmmoUI()
    {
        if (_weapon.IsReloading)
        {
            _ammoText.text = "Перезарядка...";
        }
        else
        {
            _ammoText.text = "Патроны: " + _weapon.CurrentAmmo + " / " + _weapon.MaxAmmo;
        }
    }

    private void PlayClick()
    {
        if (_uiSoundPlayer != null)
        {
            _uiSoundPlayer.PlayClick();
        }
    }
}
