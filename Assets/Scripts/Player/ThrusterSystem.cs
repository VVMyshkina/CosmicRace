using UnityEngine;
using UnityEngine.VFX;

public class ThrusterSystem : MonoBehaviour
{
    [SerializeField] private VisualEffect thrusterVFX;
    [SerializeField] private ParticleSystem thrusterParticles;

    private bool _isThrusting;

    public void SetThrusting(bool active)
    {
        if (_isThrusting == active) return;
        _isThrusting = active;

        if (thrusterVFX != null)
            thrusterVFX.SetBool("IsActive", active);

        if (thrusterParticles != null)
        {
            if (active)
                thrusterParticles.Play();
            else
                thrusterParticles.Stop();
        }
    }
}
