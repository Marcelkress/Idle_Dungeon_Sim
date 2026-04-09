using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Events;

public class TreasureHealth : MonoBehaviour, IHealth
{
    public int maxHealth = 20;
    public int currentHealth;
    public bool dead;
    public Canvas canvas;
    public Slider healthSlider;
    public float sliderSpeed = .2f;
    public float canvasYPos = 1.5f;
    private Camera mainCam;
    public UnityEvent takeDamageEvent;
    public bool isBeingAttacked;
    public float detectEnemyRadius = 2f;
    public string enemyLayerName = "Enemy";
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCam = Camera.main;
        dead = false;
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.DOValue(currentHealth, sliderSpeed);
        
        canvas.transform.localPosition = new Vector3(0, canvasYPos, 0);

        if (mainCam != null)
        {
            canvas.transform.LookAt(transform.position + mainCam.transform.forward);
        }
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
        // isBeingAttacked = true;
    }

    private float timer, updateWait = .3f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > updateWait)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, detectEnemyRadius, LayerMask.GetMask(enemyLayerName));

            if (hits.Length == 0)
            {
                isBeingAttacked = false;
            }
            else
            {
                isBeingAttacked = true;
            }
        }
    }

    public int GetHealth()
    {
        return currentHealth;
    }
}