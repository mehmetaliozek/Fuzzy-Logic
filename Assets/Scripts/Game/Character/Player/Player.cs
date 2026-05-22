using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class Player : Character
{
    [Inject]
    private IMoveInput MoveInput { get; set; }

    [Inject]
    private IJumpInput JumpInput { get; set; }

    [Inject]
    private ISprintInput SprintInput { get; set; }

    [Inject]
    private GameManager GameManager { get; set; }

    [field: SerializeField]
    private Image HealthBar { get; set; }


    protected override void Awake()
    {
        base.Awake();
        GetComponentInChildren<Pistol>()?.SetStats(UnitData.Damage);
        HealthBar.fillAmount = CurrentHealth / UnitData.MaxHealth;
    }

    protected override void Update()
    {
        base.Update();
        Movement();
        Jump();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        SprintInput.OnSprint += Sprint;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        SprintInput.OnSprint -= Sprint;
    }

    protected override void Movement()
    {
        Vector3 input = MoveInput.MovementInput;

        Vector3 moveDirection = transform.right * input.x + transform.forward * input.z;
        moveDirection.Normalize();

        float targetSpeed = IsSprinting ? UnitData.MoveSpeed * UnitData.SprintMultiplier : UnitData.MoveSpeed;

        float currentYVelocity = Rb.linearVelocity.y;

        Vector3 targetVelocity = moveDirection * targetSpeed;
        targetVelocity.y = currentYVelocity;

        Rb.linearVelocity = targetVelocity;

        float targetAnimValue = input.sqrMagnitude > 0.01f ? (IsSprinting ? 1f : 0.5f) : 0f;
        Animator.SetFloat(AnimParams.Velocity, targetAnimValue, 0.1f, Time.deltaTime);

        if (input.sqrMagnitude > 0.01f)
        {
            if (!AudioSource.isPlaying)
            {
                AudioSource.Play();
            }
        }
        else
        {
            if (AudioSource.isPlaying)
            {
                AudioSource.Stop();
            }
        }
    }

    protected override void Jump()
    {
        if (IsGrounded && JumpInput.IsJumpTriggered)
        {
            float jumpVelocity = Mathf.Sqrt(-2f * Physics.gravity.y * UnitData.JumpForce);

            Vector3 velocity = Rb.linearVelocity;
            velocity.y = jumpVelocity;
            Rb.linearVelocity = velocity;

            Animator.SetTrigger(AnimParams.Jump);
        }
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        HealthBar.fillAmount = CurrentHealth / UnitData.MaxHealth;
        GameManager.Health = CurrentHealth / UnitData.MaxHealth;
    }

    protected override void Die()
    {
        base.Die();
        EventBus.Fire(GameEvents.GameOver, null);
    }

    public void Heal(float healAmount)
    {
        CurrentHealth = Math.Min(CurrentHealth + healAmount, UnitData.MaxHealth);
        HealthBar.fillAmount = CurrentHealth / UnitData.MaxHealth;
    }
}