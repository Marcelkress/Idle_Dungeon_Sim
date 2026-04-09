using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class EnemyHealthCanvas : MonoBehaviour
{
    private EnemyHealth health;
    private Canvas canvas;
    public Slider healthSlider;
    public float speed = 0.2f;
    public float canvasYPos = 1.5f;
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        canvas = GetComponent<Canvas>();
        health = GetComponentInParent<EnemyHealth>();
        health.TakeDamageEvent.AddListener(UpdateUI);
        healthSlider.maxValue = health.maxHealth;
        UpdateUI();
    }

    private void Update()
    {
        transform.localPosition = new Vector3(0, canvasYPos, 0);

        if (mainCam != null)
        {
            transform.LookAt(transform.position + mainCam.transform.forward);
        }
    }

    void UpdateUI()
    {
        healthSlider.DOValue(health.GetHealth(), speed);
    }
}
