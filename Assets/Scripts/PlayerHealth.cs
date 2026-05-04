using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour, IHealth
{
    public int maxHealth = 20;
    public int currentHealth;
    public int startingHealth;
    public bool dead;
    public Canvas canvas;
    public Slider healthSlider;
    public float sliderSpeed = .2f;
    public float canvasYPos = 1.5f;
    private Camera mainCam;
    public UnityEvent takeDamageEvent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        mainCam = Camera.main;
        dead = false;
        currentHealth = startingHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.DOValue(currentHealth, sliderSpeed);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        if(currentHealth <= 0)
        {
            dead = true;
            Debug.Log("dead");
        }
        
        healthSlider.DOValue(currentHealth, sliderSpeed);
        takeDamageEvent.Invoke();
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        
        healthSlider.DOValue(currentHealth, sliderSpeed);
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    private void Update()
    {
        canvas.transform.localPosition = new Vector3(0, canvasYPos, 0);

        if (mainCam != null)
        {
            canvas.transform.LookAt(transform.position + mainCam.transform.forward);
        }
    }
}
