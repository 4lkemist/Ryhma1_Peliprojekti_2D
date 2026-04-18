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

    public static void PlaySound(SoundType sound, float volume = 1f)
    {
        AudioClip[] clip = _instance.soundlist[(int)sound].Sounds;
        AudioClip randomClip = clip[UnityEngine.Random.Range(0, clip.Length)];
         _instance._audioSource.PlayOneShot(randomClip, volume);
        //_instance._audioSource.PlayOneShot(clip, volume);
    }
# if UNITY_EDITOR
    private void OnEnable()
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
