using System;
using UnityEngine;

public class Particles : MonoBehaviour
{
  
    [SerializeField] private ParticleSystem _particleSystem;



    void OnEnable()
    {
        GameEvents.OnGameOverEvent += EnableParticleSystem; // Subscribe to the event when the script is enabled
    }



    private void OnDisable()
    {
        GameEvents.OnGameOverEvent -= EnableParticleSystem;

    }



    void EnableParticleSystem()
    {
        _particleSystem.Play();
    }
}
