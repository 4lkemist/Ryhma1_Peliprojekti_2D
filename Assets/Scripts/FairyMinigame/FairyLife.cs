using UnityEngine;
using UnityEngine.UI;

public class FairyLife : MonoBehaviour
{
    public Image[] lives;
    public int livesRemaining;

    // 3 lives - 3 heart images (0, 1, 2)
    // 2 lives - 2 heart images (0, 1, [2])
    // 1 life - 1 heart image (0, [1], [2])
    // 0 lives 0 heart images ([0], [1], [2]) Game Over

    public void LoseLife()
    {
        // decrease lives remaining
        livesRemaining--;
        // hide hearts as lives are lost
        lives[livesRemaining].enabled = false;
        // when all lives are lost, lose minigame
        if(livesRemaining == 0)
        {
            Debug.Log("You lost haha too bad");
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("OUCHIEEEEEEE THAT FUCKIN HURT");
            LoseLife();
            Destroy(other.gameObject);
        }
    }
}
