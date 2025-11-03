using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FeatherMeter : MonoBehaviour
{
    public static FeatherMeter Instance;

    public Image shieldBar;
    public Image shieldBorder;
    public TMP_Text refillText;
    public float currShield = 100f;
    public float maxShield = 100f;
    public Gradient gradient;

    [Tooltip("The amount of feathers to lose per second.")]
    public float currentDrainRate = 1f;

    public static bool IsPlayerAlive;
    public static event Action OnPlayerDied;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        } else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetMeter();

        GameManager.OnReset += ResetMeter;
    }

    // Update is called once per frame
    void Update()
    {
        if(currShield > 0)
        {
            currShield -= currentDrainRate * Time.deltaTime;

            currShield = Mathf.Clamp(currShield, 0, maxShield);

            UpdateShieldBar();
        } else
        {
            //Game over
            if (IsPlayerAlive && GameManager.GameIsRunning)
            {
                OnPlayerDied.Invoke();
                IsPlayerAlive = false;
            }
        }

        if(currentDrainRate > 1f)
        {
            shieldBorder.color = Color.red;
            refillText.color = Color.red;
        } else
        {
            shieldBorder.color = Color.white;
            refillText.color = Color.white;
        }
    }

    void ResetMeter()
    {
        IsPlayerAlive = true;
        currShield = 100f;
        UpdateShieldBar();
        SetDrainRate(1f);
        shieldBorder.color = Color.white;
        refillText.color = Color.white;
    }

    public void ModifyDrainRate(float amount)
    {
        currentDrainRate += amount;
        // Optional: Clamp the drain rate so it can't go below zero
        if (currentDrainRate < 0)
        {
            currentDrainRate = 0;
        }
    }

    public void SetDrainRate(float amount)
    {
        currentDrainRate = amount;
    }

    public void UpdateShieldBar()
    {
        shieldBar.fillAmount = currShield / maxShield;

        shieldBar.color = gradient.Evaluate(shieldBar.fillAmount);
    }

    public void LoseMeter(float damage)
    {
        currShield -= damage;
        currShield = Mathf.Clamp(currShield, 0, maxShield);
        UpdateShieldBar();
    }

    public void GainMeter(float heal)
    {
        if (FeatherCounter.changeFeatherCount(-1))
        {
            SoundEffectManager.Play("Heal", true);
            currShield += heal;
            currShield = Mathf.Clamp(currShield, 0, maxShield);

            UpdateShieldBar();
        }
    }
}
