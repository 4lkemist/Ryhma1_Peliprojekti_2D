using System.Collections;
using UnityEngine;

public class NyxCageScript : MonoBehaviour, IDamageable
{
    [Header("Cage")]
    [SerializeField] private GameObject nyxMagicCage;
    [SerializeField] private float cageBreakDelay = 0.2f;
    [SerializeField] private int fullHp = 2;
    [SerializeField] private int currentHp;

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
    [SerializeField] private GameObject objectRealNyxColor;
    [SerializeField] private GameObject cageBrokenDisableChatBox;

    private SpriteRenderer spriteRenderer;


    private bool hasTriggered = false;


    private void Start()
    {
        // Get SpriteRenderer from this object
        spriteRenderer = GetComponent<SpriteRenderer>();
   
       

        // Set current health to full at start
        currentHp = fullHp;
    }
    private IEnumerator NyxCageSequence()
    {
        // Step 1: Small delay before cage breaks
        yield return new WaitForSeconds(cageBreakDelay);

        // step 2:Nyx moves upward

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

        // Step 4: Show dialogue then hide it


        dialogueBox.SetActive(true);
        yield return new WaitForSeconds(dialogueTime);
        dialogueBox.SetActive(false);


        yield return StartCoroutine(MoveNyxAlongCurve());


        objectToDisable.SetActive(false);

        // color  alpha change on objectToEnable;
        SpriteRenderer sr = objectRealNyxColor.GetComponent<SpriteRenderer>();
        Color color = sr.color;
        color.a = 1f;
        sr.color = color;

        gameObject.SetActive(false);

    }



    private IEnumerator MoveNyxAlongCurve()
    {
        // Safety check — all three points required
        if (nyx == null || pointA == null || pointB == null || pointC == null)
        {
            Debug.LogWarning("NyxCageScript: Bezier curve points missing!");
            yield break;
        }

        float t = 0f;
        Vector3 lockedBezierEnd = Vector3.zero;
        bool bezierEndLocked = false;

        // Move Nyx along quadratic bezier curve A → B (control) → C
        while (t < 1f)
        {
            t += Time.deltaTime / curveSpeed;
            float curveTime = Mathf.Clamp01(t);

            if (curveTime > 0.85f)
            {
                if (!bezierEndLocked)
                {
                    lockedBezierEnd = QuadraticBezier(0.85f, pointA.position, pointB.position, pointC.position);
                    bezierEndLocked = true;
                }
                float localT = Mathf.InverseLerp(0.85f, 1f, curveTime);
                
                nyx.position = Vector3.Lerp(lockedBezierEnd, pointC.position, localT);
            }
            else
            {
                nyx.position = QuadraticBezier(curveTime, pointA.position, pointB.position, pointC.position);
            }

            yield return null;
        }
        // Snap to exact end position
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

        currentHp -= damage;


        if (currentHp <= 0)
        {
            cageBrokenDisableChatBox.SetActive(false);
            // Make sprite invisible
            Color color = spriteRenderer.color;
            color.a = 0f;
            spriteRenderer.color = color;

            hasTriggered = true;
            StartCoroutine(NyxCageSequence());

        }
    }


    public void ChatBoxAuto()
    {
        dialogueBox.SetActive(true);
    }

}
