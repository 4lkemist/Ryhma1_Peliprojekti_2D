using UnityEngine;

public class FlowerBallDestroy : MonoBehaviour
{
    private FlowerBallScript flowerBall;
    private FlowerBallScriptRight flowerBallRight;

    private void Awake()
    {
        // Get either FlowerBallScript from parent
        flowerBall = GetComponentInParent<FlowerBallScript>();
        flowerBallRight = GetComponentInParent<FlowerBallScriptRight>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Destroy whichever parent script exists
        if (flowerBall != null)
            flowerBall.DestroySelf();

        if (flowerBallRight != null)
            flowerBallRight.DestroySelf();
    }
}
