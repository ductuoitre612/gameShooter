
using UnityEngine;
public class Audio : MonoBehaviour
{
[SerializeField] private AudioSource offectAudioSource;
[SerializeField] private AudioClip shootClip;
[SerializeField]private AudioClip reloadClip;
[SerializeField] private AudioClip energyClip;
    public void PlayShootSound()
    {
        offectAudioSource.PlayOneShot(shootClip);
    }
    public void PlayReloadSound() {
        offectAudioSource.PlayOneShot(reloadClip);
    }
    public void PlayEnergySound()
    {
        offectAudioSource.PlayOneShot(energyClip);
    }


    

}