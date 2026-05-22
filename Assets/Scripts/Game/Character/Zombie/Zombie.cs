using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Zombie : Character
{
    [Header("AI Settings")]
    [SerializeField] private float detectionRadius = 10f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float patrolRadius = 15f;
    [SerializeField] private float screamChance = 30f;
    [SerializeField] private float turnSpeed = 10f;

    [Header("Timers")]
    [SerializeField] private float idleDuration = 3f;

    private NavMeshAgent _agent;
    private Transform _target;
    private ZombieState _currentState;

    private float _stateTimer;
    private float _currentSpeed;
    private bool _hasScreamedOnce;

    private bool _isDead = false;
    private bool _isAttacking = false;

    [field: SerializeField]
    private AudioClip ScreawClip;

    [field: SerializeField]
    private AudioClip AttackClip;

    [field: SerializeField]
    private AudioClip SprintClip;

    [SerializeField]
    private LayerMask playerLayer;

    [SerializeField]
    private bool IsCrawl = false;

    protected override void Awake()
    {
        base.Awake();
        Animator.SetBool(AnimParams.Crawl, IsCrawl);

        _agent = GetComponent<NavMeshAgent>();
        _agent.updatePosition = false;
        _agent.updateRotation = true;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) _target = playerObj.transform;

        SwitchState(ZombieState.Patrol);
    }

    protected override void Update()
    {
        if (_isDead) return;

        base.Update();

        if (_target == null) return;

        HandleStateMachine();
        Movement();
    }

    private void HandleStateMachine()
    {
        Collider[] cols = Physics.OverlapSphere(transform.position + (transform.forward / 2) + Vector3.up, attackRange, playerLayer);
        float distanceToTarget = Vector3.Distance(transform.position, _target.position);

        if (_currentState != ZombieState.Chase && _currentState != ZombieState.Attack && _currentState != ZombieState.Scream)
        {
            if (distanceToTarget < detectionRadius)
            {
                TryTriggerChase();
            }
        }

        switch (_currentState)
        {
            case ZombieState.Idle:
                _stateTimer -= Time.deltaTime;
                Animator.SetFloat(AnimParams.Velocity, 0f, 0.1f, Time.deltaTime);

                if (_stateTimer <= 0) SwitchState(ZombieState.Patrol);
                break;

            case ZombieState.Patrol:
                if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
                {
                    SwitchState(ZombieState.Idle);
                }

                _currentSpeed = Mathf.Lerp(_currentSpeed, UnitData.MoveSpeed * 0.5f, Time.deltaTime * 2f);
                Animator.SetFloat(AnimParams.Velocity, 0.5f, 0.1f, Time.deltaTime);
                break;

            case ZombieState.Scream:
                _stateTimer -= Time.deltaTime;
                _agent.isStopped = true;
                RotateTowardsTarget();

                if (_stateTimer <= 0)
                {
                    _agent.isStopped = false;
                    SwitchState(ZombieState.Chase);
                }
                break;

            case ZombieState.Chase:
                _agent.SetDestination(_target.position);
                RotateTowardsTarget();

                _currentSpeed = Mathf.MoveTowards(_currentSpeed, UnitData.MoveSpeed * UnitData.SprintMultiplier, Time.deltaTime * 2f);
                Animator.SetFloat(AnimParams.Velocity, 1f, 0.1f, Time.deltaTime);

                if (cols.Length != 0)
                {
                    SwitchState(ZombieState.Attack);
                }
                else if (distanceToTarget > detectionRadius * 5f)
                {
                    SwitchState(ZombieState.Patrol);
                }
                break;

            case ZombieState.Attack:
                RotateTowardsTarget();
                if (_isAttacking) return;

                _isAttacking = true;
                Animator.SetTrigger(AnimParams.Attack);
                if (cols.Length != 0)
                {
                    cols[0].GetComponent<Player>()?.TakeDamage(UnitData.Damage);
                }
                AudioSource.PlayOneShot(AttackClip);
                break;
        }
    }

    public void OnAttackAnimationEnd()
    {
        _isAttacking = false;
        Collider[] cols = Physics.OverlapSphere(transform.position + (transform.forward / 2) + Vector3.up, attackRange, playerLayer);

        if (cols.Length == 0)
        {
            SwitchState(ZombieState.Chase);
        }
    }

    private void RotateTowardsTarget()
    {
        if (_target == null) return;

        Vector3 direction = (_target.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
        }
    }

    protected override void Movement()
    {
        if (_isDead) return;

        if (_agent.enabled && !_agent.isStopped)
        {
            Vector3 worldDeltaPosition = _agent.nextPosition - transform.position;
            float dx = worldDeltaPosition.x;
            float dz = worldDeltaPosition.z;
            Vector3 moveDir = new Vector3(dx, 0, dz);

            Vector3 targetVelocity;
            if (moveDir.magnitude > _agent.radius)
                targetVelocity = moveDir.normalized * _currentSpeed;
            else
                targetVelocity = _agent.desiredVelocity.normalized * _currentSpeed;

            targetVelocity.y = Rb.linearVelocity.y;
            Rb.linearVelocity = targetVelocity;

            _agent.nextPosition = transform.position;
        }
        else
        {
            Rb.linearVelocity = new Vector3(0, Rb.linearVelocity.y, 0);
        }
    }

    protected override void Die()
    {
        if (_isDead) return;
        _isDead = true;

        _agent.isStopped = true;
        _agent.enabled = false;
        Rb.linearVelocity = Vector3.zero;
        Rb.isKinematic = true;
        GetComponent<Collider>().enabled = false;

        Animator.ResetTrigger(AnimParams.Attack);
        Animator.SetFloat(AnimParams.Velocity, 0f);

        Animator.SetTrigger(AnimParams.Death);

        base.Die();
        enabled = false;
    }

    private void SwitchState(ZombieState newState)
    {
        AudioSource.Stop();
        AudioSource.loop = false;
        AudioSource.clip = null;
        _currentState = newState;
        _stateTimer = 0;

        _agent.updateRotation = false;

        switch (newState)
        {
            case ZombieState.Idle:
                _agent.isStopped = true;
                _stateTimer = idleDuration;
                _currentSpeed = 0;
                _agent.velocity = Vector3.zero;
                break;

            case ZombieState.Patrol:
                _agent.isStopped = false;
                _agent.updateRotation = true;
                SetRandomPatrolPoint();
                break;

            case ZombieState.Chase:
                AudioSource.loop = false;
                AudioSource.clip = SprintClip;
                AudioSource.Play();
                _agent.isStopped = false;
                _hasScreamedOnce = true;
                break;

            case ZombieState.Scream:
                AudioSource.PlayOneShot(ScreawClip);
                Animator.SetTrigger(AnimParams.Scream);
                _stateTimer = 2f;
                _agent.isStopped = true;
                _agent.velocity = Vector3.zero;
                break;

            case ZombieState.Attack:
                _agent.isStopped = true;
                _agent.ResetPath();
                _agent.velocity = Vector3.zero;
                Rb.linearVelocity = Vector3.zero;
                _currentSpeed = 0;
                Animator.SetFloat(AnimParams.Velocity, 0f);
                break;
        }
    }

    private void SetRandomPatrolPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
        randomDirection += transform.position;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, patrolRadius, 1))
            _agent.SetDestination(hit.position);
    }

    private void TryTriggerChase()
    {
        if (!_hasScreamedOnce && Random.Range(0, 100) < screamChance)
        {
            _hasScreamedOnce = true;
            SwitchState(ZombieState.Scream);
        }
        else
        {
            SwitchState(ZombieState.Chase);
        }
    }

    public override void TakeDamage(float value)
    {
        if (_isDead) return;

        base.TakeDamage(value);
        if (_currentState != ZombieState.Chase && _currentState != ZombieState.Attack)
        {
            SwitchState(ZombieState.Chase);
        }
    }

    protected override void Jump() { }

}