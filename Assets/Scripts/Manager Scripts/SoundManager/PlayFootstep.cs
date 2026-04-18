using UnityEngine;

public class PlayFootstep : MonoBehaviour
{
    public void PlaySound()
    {
        SoundManager.PlaySound(SoundType.Footstep, 0.5f);
    }
}
