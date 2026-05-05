using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class PlaySoundExit : StateMachineBehaviour
{
     [SerializeField] private SoundType sound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;


    [Header("Pitch range (1 = no change)")]
    [SerializeField] private float pitchMin = 1f;
    [SerializeField] private float pitchMax = 1f;
   
    override public void OnStateExit(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        SoundManager.PlaySound(sound, volume, pitchMin, pitchMax);
    }
        


}
