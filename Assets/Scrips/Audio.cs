using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AudioForGame
{
    BallGroundPitch, BallHoophit, ScorerSound
}
public class Audio : MonoBehaviour
{
   
    public static Audio instance;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _auidoClips;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }
    
    public static void PlayAudio(AudioForGame clip)
    {
        if (instance == null || instance._audioSource == null || instance._auidoClips == null)
        {
            Debug.LogError("Audio instance or components are missing!");
            return;
        }

        instance._audioSource.PlayOneShot(instance._auidoClips[(int)clip], Random.Range(0.8f, 1.2f));
    }


}

