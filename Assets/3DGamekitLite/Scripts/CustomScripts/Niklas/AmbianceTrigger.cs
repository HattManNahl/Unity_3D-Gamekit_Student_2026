using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class AmbianceTrigger : MonoBehaviour
{
    [SerializeField]private AmbianceType enterAmbiance;

    private AmbianceManager ambManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ambManager = AmbianceManager.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ambManager.PlayAmbiance(enterAmbiance);
        }
    }
}
