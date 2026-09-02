using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour, IInteractible
{
    public static event Action<Transform> OnPlayerDamaged;
    public static event Action OnMonsterHealed;

    public GameObject interactText { get; set; }
    public Slider patienceSlider;
    public Image floatingCure;


    //[Header("Cures")]
    //[SerializeField] private CureScriptableObject frostRemedy;
    //[SerializeField] private CureScriptableObject arcaneElixir;
    //[SerializeField] private CureScriptableObject emberTonic;

    public EnemyStateMachine stateMachine;
    public Animator animator;
    public EnemyMovement movement;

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

    void Start()
    {
        Transform textTransform = transform.Find("Canvas/InteractText");
        if (textTransform != null)
        {
            interactText = textTransform.gameObject;
            interactText.SetActive(false);

        }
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

        if (PlayerPocket.instance != null && stateMachine.currentState != calmState && stateMachine.currentState != exitState) {

            var pocket = PlayerPocket.instance;
            string monsterName = gameObject.name.Replace("(Clone)", "").Trim(); // removing the (clone) in enemy name for efficient comparing 

            //// giving frost remedy to monster 1
            //if (pocket.items.Any(i => i && i == frostRemedy))
            //{
            //    if (frostRemedy.requiredFor == monsterName)
            //    {
            //        Debug.Log("Enemy healed");
            //        pocket.RemoveSpecific(frostRemedy);
            //        stateMachine.ChangeState(calmState);
            //        OnMonsterHealed?.Invoke();
            //    }
            //    else
            //    {
            //        // damage player then leave
            //        Debug.Log("opps! wrong cure");
            //        stateMachine.ChangeState(angryState);
            //        OnPlayerDamaged?.Invoke();
            //        //stateMachine.ChangeState(exitState);
            //    }
            //}

            //// giving ember tonic to monster 2
            //else if (pocket.items.Any(i => i && i == emberTonic))
            //{
            //    if (emberTonic.requiredFor == monsterName)
            //    {
            //        Debug.Log("Enemy healed");
            //        pocket.RemoveSpecific(emberTonic);
            //        stateMachine.ChangeState(calmState);                    
            //        OnMonsterHealed?.Invoke();
            //    }
            //    else
            //    {
            //        // damage player then leave
            //        Debug.Log("opps! wrong cure");
            //        stateMachine.ChangeState(angryState);
            //        OnPlayerDamaged?.Invoke();
            //        //stateMachine.ChangeState(exitState);
            //    }
            //}

            //// giving arcane elixir to monster 3
            //else if (pocket.items.Any(i => i && i == arcaneElixir))
            //{
            //    if (arcaneElixir.requiredFor == monsterName)
            //    {
            //        Debug.Log("Enemy healed");
            //        pocket.RemoveSpecific(arcaneElixir);
            //        stateMachine.ChangeState(calmState);                    
            //        OnMonsterHealed?.Invoke();
            //    }
            //    else
            //    {
            //        // damage player then leave
            //        Debug.Log("opps! wrong cure");
            //        stateMachine.ChangeState(angryState);
            //        OnPlayerDamaged?.Invoke();
            //        //stateMachine.ChangeState(exitState);
            //    }

            //}
            //else
            //{
            //    // pocket empty from cures
            //    // angry state
            //    Debug.Log("pocket empty!!");
            //    stateMachine.ChangeState(angryState);
            //    OnPlayerDamaged?.Invoke();
            //}


            bool isHealed = HealMonster(monsterName, pocket);

            if (isHealed)
            {
                Debug.Log("Enemy healed");
                //pocket.RemoveSpecific(arcaneElixir);
                stateMachine.ChangeState(calmState);
                OnMonsterHealed?.Invoke();
            }
            else
            {
                Debug.Log("Wrong cure!!");
                stateMachine.ChangeState(angryState);
                OnPlayerDamaged?.Invoke(transform);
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

    public void showInteractText()
    {
        interactText.SetActive(true);
    }

    public void hideInteractText()
    {
        interactText.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Exit_Door") && 
            stateMachine.currentState == exitState)
        {
            Destroy(gameObject);
            // add a particle
        }

        if (collision.gameObject.CompareTag("Traps"))
        {
            Destroy(gameObject);
            // add a different particle 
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
