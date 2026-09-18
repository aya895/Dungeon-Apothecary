using UnityEngine;
using UnityEngine.UI;

public class WaitingState : EnemyState
{
    public WaitingState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    private Image sliderFillImage;
    private float maxPatience;
    private float currentPatience;
    private bool hasTransitioned = false;

    public override void EnterState()
    {
        hasTransitioned = false;
        enemy.animator.Play("Idle");

        maxPatience = GameManager.Instance.patienceTimer;
        currentPatience = maxPatience;
        enemy.floatingCure.gameObject.SetActive(true);

        if (enemy.patienceSlider != null)
        {
            enemy.patienceSlider.gameObject.SetActive(true);
            enemy.patienceSlider.minValue = 0f;
            enemy.patienceSlider.maxValue = maxPatience;
            enemy.patienceSlider.value = currentPatience;

            sliderFillImage = enemy.patienceSlider.fillRect.GetComponent<Image>(); // defult color cached
            if (sliderFillImage != null)
            {
                sliderFillImage.color = Color.green;
            }
        }
    }

    public override void ExitState()
    {
        enemy.patienceSlider.gameObject.SetActive(false);
    }

    public override void UpdateState()
    {
        if (!hasTransitioned)
        {
            currentPatience -= Time.deltaTime;

            // Update UI Slider
            if (enemy.patienceSlider != null)
            {
                enemy.patienceSlider.value = currentPatience;
                if (currentPatience <= maxPatience / 3f && sliderFillImage != null)
                {
                    sliderFillImage.color = Color.red;
                }
            }

            if (currentPatience <= 0f)
            {
                hasTransitioned = true;
                enemyState.ChangeState(enemy.angryState);
            }
        }
    }
}
