using UnityEngine;
using Zenject;

public class CameraController : MonoBehaviour
{
    [Inject]
    private EventBus EventBus { get; set; }

    [Inject]
    private ISubcriber Subcriber { get; set; }

    [Inject]
    private ILookInput LookInput { get; set; }

    [Header("Referanslar")]
    [SerializeField]
    private Transform _cameraRoot;

    [Header("Ayarlar")]
    [SerializeField]
    private float _mouseSensitivity = 20f;

    [SerializeField]
    private float _topClamp = -40f;

    [SerializeField]
    private float _bottomClamp = 60f;

    private float _xRotation;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        HandleRotation();
    }

    private void HandleRotation()
    {
        if (LookInput == null) return;

        Vector2 mouseInput = _mouseSensitivity * Time.deltaTime * LookInput.LookInput;

        if (_rb != null)
        {
            Quaternion deltaRotation = Quaternion.Euler(0f, mouseInput.x, 0f);

            _rb.MoveRotation(_rb.rotation * deltaRotation);
        }
        else
        {
            transform.Rotate(Vector3.up * mouseInput.x);
        }
        _xRotation -= mouseInput.y;
        _xRotation = Mathf.Clamp(_xRotation, _topClamp, _bottomClamp);

        _cameraRoot.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
    }

    private void OnEnable()
    {
        EventBus.Subscribe(GameEvents.CharacterDied, OnPlayerDied, Subcriber);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe(GameEvents.CharacterDied, OnPlayerDied, Subcriber);
    }

    private void OnPlayerDied()
    {
        enabled = false;
    }
}