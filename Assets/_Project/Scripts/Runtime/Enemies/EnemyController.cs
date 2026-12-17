using Prototype.Core;
using UnityEngine;
using UnityEngine.AI;

namespace Prototype.Enemies
{
    [RequireComponent(typeof(NavMeshAgent), typeof(Health))]
    public sealed class EnemyController : MonoBehaviour
    {
        private enum State { Idle, Chase, WindUp, Recover, Stagger, Dead }

        [SerializeField] private EnemyDefinition definition;
        [Tooltip("Ground ring that grows during the wind-up so the player sees the slam coming.")]
        [SerializeField] private Transform telegraph;
        [Tooltip("Visual root scaled and re-materialed per definition. Kept separate from the telegraph.")]
        [SerializeField] private Renderer body;
        [SerializeField, Range(0.05f, 1f)] private float repathInterval = 0.2f;

        private NavMeshAgent agent;
        private Health health;
        private Health target;
        private State state;
        private float stateEndsAt;
        private float nextRepathAt;
        private Vector3 knockbackVelocity;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            health = GetComponent<Health>();
            SetTelegraph(0f);
        }

        private void OnEnable()
        {
            health.Damaged += OnDamaged;
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
        }

        public void Initialise(EnemyDefinition def, Health targetHealth)
        {
            if (def != null) definition = def;
            target = targetHealth;

            health.Initialise(definition.MaxHealth, Team.Enemy);
            agent.speed = definition.MoveSpeed;
            agent.acceleration = definition.Acceleration;
            agent.stoppingDistance = definition.AttackTriggerDistance * 0.8f;

            if (body != null)
            {
                if (definition.BodyMaterial != null) body.sharedMaterial = definition.BodyMaterial;
                body.transform.localScale *= definition.VisualScale;
            }

            Enter(State.Chase);
        }

        private void Start()
        {
            if (state == State.Idle && definition != null)
                Initialise(definition, target);
        }

        private void Update()
        {
            switch (state)
            {
                case State.Chase: TickChase(); break;
                case State.WindUp: TickWindUp(); break;
                case State.Recover: TickTimer(State.Chase); break;
                case State.Stagger: TickStagger(); break;
            }
        }

        private void TickChase()
        {
            if (!HasLiveTarget())
            {
                Enter(State.Idle);
                return;
            }

            if (Time.time >= nextRepathAt && agent.isOnNavMesh)
            {
                agent.SetDestination(target.transform.position);
                nextRepathAt = Time.time + repathInterval;
            }

            if (FlatDistanceToTarget() <= definition.AttackTriggerDistance)
                Enter(State.WindUp);
        }

        private void TickWindUp()
        {
            float progress = 1f - Mathf.Clamp01((stateEndsAt - Time.time) / definition.WindUpSeconds);
            SetTelegraph(progress);

            if (Time.time >= stateEndsAt)
            {
                Slam();
                Enter(State.Recover);
            }
        }

        private void TickStagger()
        {
            knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, 60f * Time.deltaTime);
            if (agent.isOnNavMesh)
                agent.Move(knockbackVelocity * Time.deltaTime);

            TickTimer(State.Chase);
        }

        private void TickTimer(State next)
        {
            if (Time.time >= stateEndsAt)
                Enter(next);
        }

        private void Enter(State next)
        {
            state = next;
            SetTelegraph(0f);

            bool moving = next == State.Chase;
            if (agent.isOnNavMesh)
            {
                agent.isStopped = !moving;
                if (!moving) agent.velocity = Vector3.zero;
            }

            switch (next)
            {
                case State.Chase: nextRepathAt = 0f; break;
                case State.WindUp: stateEndsAt = Time.time + definition.WindUpSeconds; break;
                case State.Recover: stateEndsAt = Time.time + definition.RecoverSeconds; break;
                case State.Stagger: stateEndsAt = Time.time + definition.StaggerSeconds; break;
            }
        }

        private void Slam()
        {
            if (!HasLiveTarget() || FlatDistanceToTarget() > definition.AttackRadius)
                return;

            Vector3 away = CameraRelative.Flatten(target.transform.position - transform.position);
            away = away.sqrMagnitude > 0.0001f ? away.normalized : transform.forward;
            var info = new DamageInfo(definition.Damage, Team.Enemy, gameObject, target.transform.position,
                                      away * definition.Knockback, definition.HitFeel);
            target.TryApplyDamage(info);
        }

        private void OnDamaged(DamageInfo info)
        {
            if (state == State.Dead) return;
            knockbackVelocity = CameraRelative.Flatten(info.Knockback) * definition.KnockbackTaken;
            Enter(State.Stagger);
        }

        private void OnDied()
        {
            Enter(State.Dead);
            if (agent.isOnNavMesh) agent.ResetPath();
            agent.enabled = false;
        }

        private bool HasLiveTarget() => target != null && !target.IsDead;

        private float FlatDistanceToTarget() =>
            CameraRelative.Flatten(target.transform.position - transform.position).magnitude;

        private void SetTelegraph(float progress)
        {
            if (telegraph == null) return;
            telegraph.gameObject.SetActive(progress > 0f);
            float diameter = definition != null ? definition.AttackRadius * 2f : 1f;
            telegraph.localScale = new Vector3(diameter * progress, telegraph.localScale.y, diameter * progress);
        }
    }
}
