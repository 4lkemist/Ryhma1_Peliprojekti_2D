using UnityEngine;

public class BossResetScript : MonoBehaviour
{
    [Header("Boss")]
    [SerializeField] private BossControl bossControl;

    private bool _hasVisitedBefore = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (!_hasVisitedBefore)
        {
            _hasVisitedBefore = true;
            Debug.Log("visited first time");
            return;
        }
        bossControl.ResetBoss();
    }
}
