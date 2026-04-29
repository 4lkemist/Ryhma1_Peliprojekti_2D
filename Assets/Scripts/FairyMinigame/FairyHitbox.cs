using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FairyHitbox : MonoBehaviour
{
    public Image[] lives;
    public int livesRemaining;
    // 3 lives - 3 heart images (0, 1, 2)
    // 2 lives - 2 heart images (0, 1, [2])
    // 1 life - 1 heart image (0, [1], [2])
    // 0 lives 0 heart images ([0], [1], [2]) Game Over

    public ParticleSystem explosionParticles; // Referencing particle system for the death explosion effect

    public GameObject gameOver; // referencing the GameOver gameObject which will be spawned when player loses all lives

    public void LoseLife()
    {
        // decrease lives remaining
        livesRemaining--;
        // hide hearts as lives are lost
        lives[livesRemaining].enabled = false;
        // when all lives are lost, lose minigame
        if (livesRemaining == 0)
        {
            Debug.Log("You lost haha too bad");
            Instantiate(explosionParticles, transform.position, Quaternion.identity); // This spawns particle explosion upon death, similar to Megaman death explosion
            Instantiate(gameOver); // spawn GameOver GameObject which waits a few second and then loads a scene
            Destroy(transform.parent.gameObject); // Destroy Fairy player and it's childobjects along with it
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Obstacle")) // when player hits hazards with "Obstacle" tag, damage is taken
        {
            Debug.Log("OUCHIEEEEEEE THAT FUCKIN HURT");
            LoseLife(); // goes to the LoseLife section, where 1 life will be taken from the player
            Destroy(other.gameObject); // destroy the hazard that hit the player
        }
    }
}
