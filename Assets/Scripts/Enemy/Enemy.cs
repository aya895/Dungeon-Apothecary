using System;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    // needed events
    public static event Action<Transform> OnPlayerDamaged;
    public static event Action OnMonsterHealed;
    public static event Action OnMonsterTrapDeath;

    [Header("Particles")]
    [SerializeField]private ParticleSystem scoreDecrease;

    // from here all public so other scripts could access
    public ParticleSystem smokeParticle;
    public ParticleSystem healParticle;
    public ParticleSystem scoreIncrease;

    [Header("Visuals")]
    public Slider patienceSlider;
    public Image floatingCure;

    [Header("Leave None")]
    public EnemyStateMachine stateMachine;
    public Animator animator;
    public EnemyMovement movement;
    public Rigidbody2D rb;

    //enemy states instances
    public WaitingState waitState { get; set; }
    public ChasingState chaseState { get; set; }
    public CalmingState calmState{ get; set; }
    public AngryState angryState{ get; set; }
    public ExitingState exitState{ get; set; }

    void Awake()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<EnemyMovement>();
        rb = GetComponent<Rigidbody2D>();

        stateMachine = new EnemyStateMachine();

        waitState = new WaitingState(this, stateMachine);
        chaseState = new ChasingState(this, stateMachine);
        calmState = new CalmingState(this, stateMachine);
        angryState = new AngryState(this, stateMachine);
        exitState = new ExitingState(this, stateMachine);
    }

    private void OnEnable()
    {
        EnemyMovement.OnMonsterArrived += InitState;
    }

    private void OnDisable()
    {
        EnemyMovement.OnMonsterArrived -= InitState;
    }

    void Update()
    {
        if (stateMachine != null && stateMachine.currentState != null)
        {
            stateMachine.currentState.UpdateState();
        }
    }

    public virtual void interact()
    {
        if (stateMachine == null || stateMachine.currentState == null) return;

        if (PlayerPocket.instance != null && stateMachine.currentState != calmState && stateMachine.currentState != exitState
            && stateMachine.currentState != angryState) {

            var pocket = PlayerPocket.instance;
            string monsterName = gameObject.name.Replace("(Clone)", "").Trim(); // removing the (clone) in enemy name for efficient comparing 

            bool isHealed = HealMonster(monsterName, pocket);

            if (isHealed)
            {
                stateMachine.ChangeState(calmState);
                OnMonsterHealed?.Invoke();
            }
            else
            {
                OnPlayerDamaged?.Invoke(transform);
                if (stateMachine.currentState != chaseState)
                {
                    stateMachine.ChangeState(angryState);
                }
            }
        }
    }

    // implementation in child (monster) classes
    public virtual bool HealMonster(string monsterName, PlayerPocket pocket) 
    {
        return false;
    }

    private void InitState(EnemyMovement arrivedMonster)
    {
        if (arrivedMonster == movement && stateMachine != null)
        {
            if (stateMachine.currentState == null)
            {
                stateMachine.Initialize(waitState);

            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            interact();
        }

        if (collision.gameObject.CompareTag("Exit_Door") && 
            stateMachine.currentState == exitState)
        {
            Destroy(gameObject);
            AudioManager.Instance.PlaySound(AudioManager.Instance.doorShut, 0.6f);
        }


        if (collision.gameObject.CompareTag("Traps"))
        {
            // play particles
            if (smokeParticle != null)
            {
                smokeParticle.transform.SetParent(null); // Detach from parent
                smokeParticle.Play();
            }

            if (scoreDecrease != null)
            {
                scoreDecrease.transform.SetParent(null);
                scoreDecrease.Play();
            }

            // trap sfx
            if (collision.gameObject.name.Contains("Flames"))
            {
                AudioManager.Instance.PlaySound(AudioManager.Instance.flameTrap, 0.8f);
            }
            else if (collision.gameObject.name.Contains("Arrows"))
            {
                AudioManager.Instance.PlaySound(AudioManager.Instance.arrowTrap, 0.8f);
            }

            // enemy destroy & sfx
            AudioManager.Instance.PlaySound(AudioManager.Instance.monsterDeath, 0.7f);
            OnMonsterTrapDeath?.Invoke();
            Destroy(gameObject);
        }

    }

    // Decrement the chasingEnemies count when the enemy is destroyed
    void OnDestroy()
    {
        if (stateMachine != null && stateMachine.currentState == chaseState)
        {
            if (EnemyStateMachine.chasingEnemies > 0)
            {
                EnemyStateMachine.chasingEnemies--;
            }
        }
    }
}
