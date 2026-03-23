using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System;


public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public Slider easeHealthSlider;
    public float maxHealth = 100;
    public float currentHealth;
    public ManaBar manaBarRef;
    [SerializeField] private RespawnManager respawnManagerRef;
    private float lerpSpeed = 0.02f;
    

    void Start()
    {
        respawnManagerRef = GameObject.FindGameObjectWithTag("RespawnManager").GetComponent<RespawnManager>();
        currentHealth = maxHealth;  
    }

    void Update()
    {
        if(healthSlider.value != currentHealth)
        {
            healthSlider.value = currentHealth;
        }
        if (healthSlider.value != easeHealthSlider.value)
        {
            easeHealthSlider.value = Mathf.Lerp(easeHealthSlider.value,currentHealth, lerpSpeed);
        }
        CheckDamage();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("Damage Taken");
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public void CheckDamage()
    {
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Debug.Log("Dying");
        StartCoroutine(respawnManagerRef.RespawnObj());
        manaBarRef.ResetManaBar();
        ResetHP();
    }

    public void ResetHP()
    { 
        currentHealth = 100; 
    }
}
