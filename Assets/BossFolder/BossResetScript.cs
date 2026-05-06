using UnityEngine;

public class BossResetScript : MonoBehaviour
{
    [Header("Boss")]
    [SerializeField] private BossControl bossControl;

    [Header("Objects to disable")]
    [SerializeField] private GameObject bossMob1;
    [SerializeField] private GameObject bossMob2;

    [Header("Objects to reset")]
    [SerializeField] private GameObject phase1Slime;
    [SerializeField] private GameObject phase2Slime;
    [SerializeField] private GameObject phase2Potion;
    [SerializeField] private GameObject phase3Slime;
    [SerializeField] private GameObject phase3Potion;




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

        bossMob1.SetActive(false); // ranged mobi disabled
        bossMob2.SetActive(false); // ranged mobi disabled

    }
}
