using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireWorks : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particle;
    [SerializeField] private ParticleSystem _particle1;

    private void PlayParticle(ParticleSystem particle)
    {
        particle.Play();
    }

    private void StopParticle(ParticleSystem particle)
    {
        particle.Stop();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            PlayParticle(_particle);
            StopParticle(_particle1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            StopParticle(_particle);
            PlayParticle(_particle1);
        }
    }
}
