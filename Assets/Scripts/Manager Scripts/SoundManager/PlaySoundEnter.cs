using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class PlaySoundEnter : StateMachineBehaviour
{
     [SerializeField] private SoundType sound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
   
    override public void OnStateEnter(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        SoundManager.PlaySound(sound, volume);
    }
        


}
