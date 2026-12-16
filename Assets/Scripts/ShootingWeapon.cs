using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShootingWeapon : MonoBehaviour
{
    [Header("Камера и ввод")]
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private InputActionReference _fireAction;
    [SerializeField] private InputActionReference _reloadAction;

    [Header("Обойма и перезарядка")]
    [SerializeField] private int _maxAmmo = 8;
    [SerializeField] private float _reloadDuration = 1.2f;
    [SerializeField] private float _maxShootDistance = 100f;

    [Header("Звуки стрельбы")]
    [SerializeField] private AudioSource _sfxSource;
    [SerializeField] private AudioClip _shotClip;
    [SerializeField] private AudioClip _hitClip;
    [SerializeField] private AudioClip _emptyClip;
    [SerializeField] private AudioClip _reloadClip;

    public Action onAmmoChanged;
    public Action onTargetScored;

    private int _currentAmmo;
    private int _lastHitPoints;
    private bool _isReloading = false;
    private bool _canShoot = false;

    public int CurrentAmmo => _currentAmmo;
    public int MaxAmmo => _maxAmmo;
    public bool IsReloading => _isReloading;
    public int LastHitPoints => _lastHitPoints;

    private void OnEnable()
    {
        if (_fireAction != null)
        {
            _fireAction.action.Enable();
            _fireAction.action.performed += OnFirePerformed;
        }
        if (_reloadAction != null)
        {
            _reloadAction.action.Enable();
            _reloadAction.action.performed += OnReloadPerformed;
        }
    }

    private void OnDisable()
    {
        if (_fireAction != null)
        {
            _fireAction.action.performed -= OnFirePerformed;
            _fireAction.action.Disable();
        }
        if (_reloadAction != null)
        {
            _reloadAction.action.performed -= OnReloadPerformed;
            _reloadAction.action.Disable();
        }
    }

    public void ResetWeapon(bool active)
    {
        StopAllCoroutines();
        _isReloading = false;
        _canShoot = active;
        _currentAmmo = _maxAmmo;
        onAmmoChanged?.Invoke();
    }

    public void SetCanShoot(bool canShoot)
    {
        _canShoot = canShoot;
    }

    private void OnFirePerformed(InputAction.CallbackContext ctx)
    {
        if (!_canShoot || _isReloading || Time.timeScale == 0f) return;

        if (_currentAmmo == 0)
        {
            PlaySound(_emptyClip);
            return;
        }

        _currentAmmo--;
        onAmmoChanged?.Invoke();
        PlaySound(_shotClip);

        Vector2 pointerPos = Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;
        Ray ray = _mainCamera.ScreenPointToRay(pointerPos);

        if (Physics.Raycast(ray, out RaycastHit hit, _maxShootDistance))
        {
            Target target = hit.collider.GetComponent(typeof(Target)) as Target;
            if (target != null)
            {
                int points = target.Hit();
                if (points != 0)
                {
                    _lastHitPoints = points;
                    PlaySound(_hitClip);
                    onTargetScored?.Invoke();
                }
            }
        }
    }

    private void OnReloadPerformed(InputAction.CallbackContext ctx)
    {
        if (!_canShoot || _isReloading || _currentAmmo == _maxAmmo || Time.timeScale == 0f) return;

        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        _isReloading = true;
        onAmmoChanged?.Invoke();
        PlaySound(_reloadClip);

        yield return new WaitForSeconds(_reloadDuration);

        _currentAmmo = _maxAmmo;
        _isReloading = false;
        onAmmoChanged?.Invoke();
    }

    private void PlaySound(AudioClip clip)
    {
        if (_sfxSource != null && clip != null)
        {
            _sfxSource.PlayOneShot(clip);
        }
    }
}
