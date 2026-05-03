using UnityEngine;
using System.Collections;

public class BossTrigger : MonoBehaviour
{
    private bool triggered = false; // Prevents multiple triggers
    public BossControl boss; // Reference to BossControl script
    public float delay = 2f;  // Delay before boss fight starts

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true;
            StartCoroutine(StartBoss()); // Start delayed boss activation
        }
    }

    private IEnumerator StartBoss()
    {
        // Wait before starting boss fight (dramatic effect)
        yield return new WaitForSeconds(delay);

        // Activate boss if reference exists
        boss.ActivateBoss();

    }

    public void ResetTrigger()
    {
        triggered = false;
    }
}
