using System;
using UnityEngine;

[Serializable] public class HealStation : MonoBehaviour
{
    public int healAmount;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int Heal()
    {
        return healAmount;
    }
}
