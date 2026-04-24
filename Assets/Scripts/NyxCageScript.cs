using System.Collections;
using UnityEngine;

public class NyxCageScript : MonoBehaviour, IDamageable
{
    [Header("Cage")]
    [SerializeField] private GameObject nyxMagicCage;
    [SerializeField] private float cageBreakDelay = 0.2f;

    [Header("Nyx Dialogue")]
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private float dialogueTime = 2f;

    [Header("Nyx Movement Up")]
    [SerializeField] private Transform nyx;
    [SerializeField] private float moveUpAmount = 2f;
    [SerializeField] private float moveUpSpeed = 2f;

    [Header("Bezier Curve")]
    [SerializeField] private Transform pointA; // Curve start position
    [SerializeField] private Transform pointB; // Curve control point (direction)
    [SerializeField] private Transform pointC; // Curve end target
    [SerializeField] private float curveSpeed = 1f;

    [Header("End Objects")]
    [SerializeField] private GameObject objectToDisable;
    [SerializeField] private GameObject objectToEnable;



    private bool hasTriggered = false;


    private void Start()
    {
       // objectToEnable = objToEnab objectToEnable.GetComponent<SpriteRenderer>();
    }
    private IEnumerator NyxCageSequence()
    {
        yield return new WaitForSeconds(cageBreakDelay);

        if (nyxMagicCage != null)
            nyxMagicCage.SetActive(false);

        if (nyx != null)
        {
            Vector3 startPos = nyx.position;
            Vector3 targetPos = startPos + Vector3.up * moveUpAmount;

            while (Vector3.Distance(nyx.position, targetPos) > 0.05f)
            {
                nyx.position = Vector3.MoveTowards(
                    nyx.position,
                    targetPos,
                    moveUpSpeed * Time.deltaTime
                );

                yield return null;
            }

            nyx.position = targetPos;
        }

        if (dialogueBox != null)
        {
            dialogueBox.SetActive(true);
            yield return new WaitForSeconds(dialogueTime);
            dialogueBox.SetActive(false);
        }

        yield return StartCoroutine(MoveNyxAlongCurve());

       
            objectToDisable.SetActive(false);

        
            //objectToEnable.
    }



    private IEnumerator MoveNyxAlongCurve()
    {
       

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / curveSpeed;
            float curveTime = Mathf.Clamp01(t);

            nyx.position = QuadraticBezier(curveTime, pointA.position, pointB.position, pointC.position);

            yield return null;
        }

        nyx.position = pointC.position;
    }

    private Vector3 QuadraticBezier(float t, Vector3 a, Vector3 b, Vector3 c)
    {
        float u = 1f - t;

        return
            u * u * a +
            2f * u * t * b +
            t * t * c;
    }



    public void TakeDamage(int damage)
    {
        if (hasTriggered) return;

        hasTriggered = true;
        StartCoroutine(NyxCageSequence());
    }
}
