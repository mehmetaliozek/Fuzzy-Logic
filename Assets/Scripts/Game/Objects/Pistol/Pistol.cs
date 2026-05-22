using TMPro;
using UnityEngine;
using Zenject;

public class Pistol : MonoBehaviour
{
    [Inject]
    private EventBus EventBus { get; set; }

    [Inject]
    private ISubcriber Subcriber { get; set; }

    [Inject]
    private IAttackInput AttackInput { get; set; }

    [Inject]
    private IReloadInput ReloadInput { get; set; }

    [Inject]
    private GameManager GameManager { get; set; }

    [field: SerializeField]
    private ParticleSystem MuzzleFlash { get; set; }

    [field: SerializeField]
    private AudioSource AudioSource { get; set; }

    [field: SerializeField]
    private AudioClip ShootClip { get; set; }

    [field: SerializeField]
    private AudioClip ReloadClip { get; set; }

    [field: SerializeField]
    private AudioClip DryFire { get; set; }

    [field: SerializeField]
    private ParticleSystem Blood { get; set; }

    [field: SerializeField]
    private TextMeshProUGUI AmmoText { get; set; }

    private Camera _mainCamera;

    private float _damage;

    private float _maxAmmo = 100;
    private float _currentAmmo = 100;
    private float _currentBullet = 0;

    private float _hit = 0;
    private float _allHits = 0;

    private void Awake()
    {
        _mainCamera = Camera.main;
        AmmoText.text = $"{_currentBullet} / {_currentAmmo}";
        OnReload();
    }

    private void OnEnable()
    {
        AttackInput.OnAttack += OnAttack;
        ReloadInput.OnReload += OnReload;
        EventBus.Subscribe(GameEvents.CharacterDied, OnPlayerDied, Subcriber);
    }

    private void OnDisable()
    {
        AttackInput.OnAttack -= OnAttack;
        ReloadInput.OnReload -= OnReload;
        EventBus.Unsubscribe(GameEvents.CharacterDied, OnPlayerDied, Subcriber);
    }

    public void SetStats(float damageAmount)
    {
        _damage = damageAmount;
    }

    private void OnAttack()
    {
        if (_currentAmmo <= 0 && _currentBullet <= 0)
        {
            AudioSource.PlayOneShot(DryFire);
            return;
        }
        MuzzleFlash.Play();
        AudioSource.PlayOneShot(ShootClip);
        if (Physics.Raycast(_mainCamera.transform.position, _mainCamera.transform.forward, out RaycastHit hitInfo, 7.5f))
        {
            if (hitInfo.collider.TryGetComponent(out Character character))
            {
                character.TakeDamage(_damage);
                Blood.transform.SetPositionAndRotation(hitInfo.point, Quaternion.LookRotation(hitInfo.normal));
                Blood.Play();
                _hit++;
            }
        }

        _allHits++;
        _currentBullet--;
        if (_currentBullet == 0)
        {
            if (_currentAmmo != 0)
            {
                OnReload();
            }
        }
        AmmoText.text = $"{_currentBullet} / {_currentAmmo}";
        GameManager.Ammo = (_maxAmmo - _allHits) / _maxAmmo;
        GameManager.Accuracy = _hit / _allHits;
    }

    private void OnReload()
    {
        AudioSource.PlayOneShot(ReloadClip);
        int temp = 10 - (int)_currentBullet;
        _currentBullet = 10;
        _currentAmmo -= temp;
    }

    private void OnPlayerDied()
    {
        enabled = false;
    }

    public void AddAmmo(int ammoAmount)
    {
        _currentAmmo = Mathf.Min(_currentAmmo + ammoAmount, _maxAmmo);
        OnReload();
        AmmoText.text = $"{_currentBullet} / {_currentAmmo}";
    }
}