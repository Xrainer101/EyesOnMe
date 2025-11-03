using UnityEngine;
using UnityEngine.UI;

public class MonsterBehavior : MonoBehaviour
{
    [SerializeField] private Monster monsterStats;

    private int health;
    private int maxHealth;
    private float attackRate;
    public float timeRemaining;
    private Transform monsterTransform;
    private SpriteRenderer monsterSprite;

    public int monsterStage;
    public bool timerIsRunning = false;
    public bool isAttacking = false;
    public GameObject staticSound;

    public GameObject healthBarContainer;
    public Image healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FeatherMeter.OnPlayerDied += StopStatic;
        GameManager.OnReset += ResetMonster;
        GameManager.OnWin += StopStatic;

        monsterTransform = GetComponent<Transform>();
        monsterSprite = GetComponent<SpriteRenderer>();

        attackRate = monsterStats.attackDrainRate;

        ResetMonster();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerIsRunning)
        {
            if(timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                if (monsterStage < 2 && timeRemaining < 1.5f)
                {
                    Squirm();
                }
            } else
            {
                monsterStage++;
                if (monsterStage > 1)
                {
                    timerIsRunning = false;
                    //Start attack phase
                }
                NewMonsterStage(monsterStage);
            }
        } else
        {
            //Debug.Log("Stage 2");
            if (health > 0)
            {
                if (timeRemaining > 0)
                {
                    timeRemaining -= Time.deltaTime;
                }
                else {
                    //Attack phase
                    Squirm();
                    if (!isAttacking)
                    {
                        FeatherMeter.Instance.ModifyDrainRate(attackRate);
                        staticSound.SetActive(true);
                        isAttacking = true;
                    }
                }
            }
            else
            {
                //Reset to stage 0
                if (isAttacking)
                {
                    FeatherMeter.Instance.ModifyDrainRate(-attackRate);
                }
                ResetMonster();
            }
        }
        if(monsterStage == 2)
        {
            healthBarContainer.SetActive(true);
        }
    }

    void ResetMonster()
    {
        maxHealth = monsterStats.health;
        health = maxHealth;
        UpdateHealthBar();
        isAttacking = false;
        timerIsRunning = true;
        healthBarContainer.SetActive(false);
        staticSound.SetActive(false);
        NewMonsterStage(0);
    }

    public void NewMonsterStage(int newMonsterStage)
    {
        monsterStage = newMonsterStage;
        if (monsterStage == 2)
        {
            timeRemaining = 3f;
        }
        else
        {
            timeRemaining = monsterStats.timeBetweenStages + Random.Range(-5f, 5f);
        }
        monsterTransform.position = monsterStats.positionStages[monsterStage];
        monsterSprite.sprite = monsterStats.spriteStages[monsterStage];
        monsterTransform.localScale = monsterStats.scaleStages[monsterStage];
    }

    void Squirm()
    {
        monsterTransform.position = new Vector2(monsterStats.positionStages[monsterStage].x + Random.Range(-0.1f - (0.25f * monsterStage), 0.1f + (0.25f * monsterStage)), monsterStats.positionStages[monsterStage].y);
    }

    public void DamageMonster(int damage)
    {
        if (FeatherCounter.changeFeatherCount(-1))
        {
            SoundEffectManager.Play("Attack");
            health -= damage;
            UpdateHealthBar();
        }
    }

    public void UpdateHealthBar()
    {
        healthBar.fillAmount = (float) health / (float) maxHealth;
    }

    void StopStatic()
    {
        staticSound.SetActive(false);
    }
}
