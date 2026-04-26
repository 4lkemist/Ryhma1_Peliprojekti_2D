using UnityEngine;

public class BossPlatformAttack : MonoBehaviour
{

    [SerializeField] private float moveAmount = 5f; // how much object will raise
    [SerializeField] private float raiseSpeed = 2f; // how fast will raise start to finish

    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private bool _isMoving = false;

    private void OnEnable()
    {
       
        // Reset and start moving when object is activated
        _startPosition = transform.position;
        _targetPosition = _startPosition + new Vector3(0f, moveAmount, 0f);
        
        _isMoving = true;
    }

    private void Update()
    {
        if (!_isMoving) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            _targetPosition,
            raiseSpeed * Time.deltaTime
        );

        // Stop when target reached
        if (transform.position == _targetPosition)
        {
            _isMoving = false;
        }
    }
}