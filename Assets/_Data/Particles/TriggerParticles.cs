using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerParticles : MonoBehaviour
{
    public ParticleSystem particle;
    private void Start()
    {
        this.particle = GetComponent<ParticleSystem>();

    }
    private void OnParticleTrigger()
    {

        List<ParticleSystem.Particle> enterParticles = new List<ParticleSystem.Particle>();
        int numInside = particle.GetTriggerParticles(ParticleSystemTriggerEventType.Inside, enterParticles);

        for(int i = 0; i < numInside; i++)
        {
            ParticleSystem.Particle particles = enterParticles[i];
            particles.startColor = new Color32(0, 255, 0, 255);
            enterParticles[i] = particles;

        }

        particle.SetTriggerParticles(ParticleSystemTriggerEventType.Inside, enterParticles);
    }
}
