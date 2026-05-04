using System;
using UnityEngine;

public class SawDamage : MonoBehaviour
{
    public int sawBladeDamage = 2;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out EnemyHealth enemyHealth))
        {
            enemyHealth.TakeDamage(sawBladeDamage);
        }
    }
}
