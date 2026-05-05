using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public enum SoundType
{
    SWORD,
    Land,
    Jump,
    Hurt,
    Footstep,
    Attack,
    Death,
    Interact,
    Pickup,
    BossAttacks,
    
}








[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour

{
    [SerializeField] private Soundlist[] soundlist;
    private static SoundManager _instance;
    private AudioSource _audioSource;
    
    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public static void PlaySound(SoundType sound, float volume = 1f, float pitchMin = 1f, float pitchMax = 1f)
    {
        int index = (int)sound;

        if (_instance == null)
        {
            Debug.LogError("[SoundManager] No SoundManager instance found in scene.");
            return;
        }

        if (index >= _instance.soundlist.Length)
        {
            Debug.LogError($"[SoundManager] SoundType '{sound}' index {index} is out of range. Soundlist has {_instance.soundlist.Length} entries. Did you add a new enum value? Save the scene to trigger OnValidate.");
            return;
        }

        AudioClip[] clips = _instance.soundlist[index].Sounds;

        if (clips == null || clips.Length == 0)
        {
            Debug.LogWarning($"[SoundManager] No AudioClips assigned for SoundType '{sound}'. Assign clips in the Inspector.");
            return;
        }

        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
        _instance._audioSource.pitch = UnityEngine.Random.Range(pitchMin, pitchMax);
        _instance._audioSource.PlayOneShot(randomClip, volume);
    }
#if UNITY_EDITOR
    private void OnValidate()
    {
        string[] names = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref soundlist, names.Length);
        for (int i = 0; i < soundlist.Length; i++)
            soundlist[i].name = names[i];
    }
#endif
}
[Serializable]
public struct Soundlist
{
    public AudioClip[] Sounds {get => sounds;}
    [HideInInspector] public string name;
    [SerializeField] private AudioClip[] sounds;
}
