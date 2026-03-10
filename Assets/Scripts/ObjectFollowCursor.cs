using UnityEngine;

public class ObjectFollowCursor : MonoBehaviour
{
    private Vector3 mousePosition;
    public float moveSpeed = 5f;
    private float MouseMovement;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       
            mousePosition = Input.mousePosition;
            mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
            transform.position = Vector2.Lerp(transform.position, mousePosition, moveSpeed * Time.deltaTime);
        

    }
}
