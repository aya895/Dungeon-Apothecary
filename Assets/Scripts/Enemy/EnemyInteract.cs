using System.Linq;
using UnityEngine;

public class EnemyInteract : MonoBehaviour, IInteractible
{
public enum AnimationTriggers
{
    PaienceStart, 
    playerInRange,
    PatienceEnd,
    isCured,
}
    public GameObject interactText { get; set; }

    [Header("Cures")]
    [SerializeField] private CureScriptableObject frostRemedy;
    [SerializeField] private CureScriptableObject arcaneElixir;
    [SerializeField] private CureScriptableObject emberTonic;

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

    void Start()
    {
        Transform textTransform = transform.Find("Canvas/InteractText");
        Transform sliderTransform = transform.Find("Canvas/Slider");
        if (textTransform != null)
        {
            interactText = textTransform.gameObject;
            interactText.SetActive(false);

        }

        //if (movement.hasReachedStopPoint)
        //{
            stateMachine.Initialize(waitState);
        //}
    }

    void Update()
    {
        if(stateMachine != null)
        {
        stateMachine.currentState.UpdateState();

        }
    }

    public void interact()
    {

        if (PlayerPocket.instance != null && stateMachine.currentState != calmState && stateMachine.currentState != exitState) {

            var pocket = PlayerPocket.instance;
            string monsterName = gameObject.name.Replace("(Clone)", "").Trim(); // removing the (clone) in enemy name for efficient comparing 

            // giving frost remedy to monster 1
            if (pocket.items.Any(i => i && i == frostRemedy))
            {
                if (frostRemedy.requiredFor == monsterName)
                {
                    Debug.Log("Enemy healed");
                    pocket.RemoveSpecific(frostRemedy);
                    stateMachine.ChangeState(calmState);                    
                }
                else
                {
                    // angry state                   
                    // damage player then leave
                    stateMachine.ChangeState(angryState);
                    Debug.Log("opps! wrong cure");
                }
            }

            // giving ember tonic to monster 2
            else if (pocket.items.Any(i => i && i == emberTonic))
            {
                if (emberTonic.requiredFor == monsterName)
                {
                    Debug.Log("Enemy healed");
                    pocket.RemoveSpecific(emberTonic);
                    stateMachine.ChangeState(calmState);                    
                }
                else
                {
                    // angry state
                    // damage player then leave
                    Debug.Log("opps! wrong cure");
                    stateMachine.ChangeState(angryState);
                }
            }

            // giving arcane elixir to monster 3
            else if (pocket.items.Any(i => i && i == arcaneElixir))
            {
                if (arcaneElixir.requiredFor == monsterName)
                {
                    Debug.Log("Enemy healed");
                    pocket.RemoveSpecific(arcaneElixir);
                    stateMachine.ChangeState(calmState);                    
                }
                else
                {
                    // angry state
                    // damage player then leave
                    Debug.Log("opps! wrong cure");
                    stateMachine.ChangeState(angryState);
                }

            }
            else
            {
                // pocket empty from cures
                // angry state
                stateMachine.ChangeState(angryState);
                Debug.Log("pocket empty!!");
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
}
