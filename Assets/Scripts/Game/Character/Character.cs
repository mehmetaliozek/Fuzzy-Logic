using UnityEngine;
using Zenject;

// Rigidbody zorunlu kýlýyoruz
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public abstract class Character : MonoBehaviour, ISubcriber
{
    [Inject]
    protected EventBus EventBus { get; private set; }

    [field: SerializeField]
    protected UnitData UnitData { get; private set; }

    [field: SerializeField]
    protected Rigidbody Rb { get; private set; }

    [field: SerializeField]
    protected Animator Animator { get; private set; }

    [field: SerializeField]
    protected AudioSource AudioSource { get; set; }

    [field: SerializeField]
    private AudioClip DeathClip;

    protected float CurrentHealth { get; set; }
    protected bool IsGrounded { get; private set; }
    protected bool IsSprinting { get; private set; }

    [Header("Physics Settings")]
    [SerializeField]
    private float _groundCheckDistance = 0.2f;

    [SerializeField]
    private LayerMask _groundLayer;

    protected virtual void Awake()
    {
        CurrentHealth = UnitData.MaxHealth;
    }

    protected virtual void Update()
    {
        CheckGrounded();
    }

    protected virtual void OnEnable()
    {
        EventBus.Subscribe(GameEvents.CharacterDied, Die, this);
    }

    protected virtual void OnDisable()
    {
        EventBus.Unsubscribe(GameEvents.CharacterDied, Die, this);
    }

    protected abstract void Movement();
    protected abstract void Jump();

    protected void Sprint(bool value)
    {
        IsSprinting = value;
    }

    private void CheckGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        IsGrounded = Physics.Raycast(origin, Vector3.down, out RaycastHit hit, _groundCheckDistance + 0.1f, _groundLayer);

        Debug.DrawRay(origin, Vector3.down * (_groundCheckDistance + 0.1f), IsGrounded ? Color.green : Color.red);
    }

    public virtual void TakeDamage(float value)
    {
        CurrentHealth -= value;
        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            EventBus.Fire(GameEvents.CharacterDied, this);
        }
    }

    protected virtual void Die()
    {
        AudioSource.volume = 1f;
        AudioSource.PlayOneShot(DeathClip);
        Rb.linearVelocity = Vector3.zero;
        Rb.angularVelocity = Vector3.zero;

        Animator.SetTrigger(AnimParams.Death);
        enabled = false;
    }
}