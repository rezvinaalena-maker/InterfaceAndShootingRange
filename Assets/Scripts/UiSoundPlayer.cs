using UnityEngine;

public class UiSoundPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _clickClip;

    public void PlayClick()
    {
        if (_audioSource != null && _clickClip != null)
        {
            _audioSource.PlayOneShot(_clickClip);
        }
    }
}