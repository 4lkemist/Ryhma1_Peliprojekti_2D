using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Camera Controls")]
    public float speed = 1.0f;
    public GameObject objectToMove;
    public Transform current; // the position to move from.
    public Transform target; // The position to move towards.


    void Awake()
    {
        // objectToMove.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
        transform.position = new Vector3(0.0f, 0.0f, 0.0f);




    }


    void Update()
    {
        float step = speed * Time.deltaTime;

        objectToMove.transform.position = Vector3.MoveTowards(objectToMove.transform.position, transform.position, step);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

    // Credits scene ?
}
