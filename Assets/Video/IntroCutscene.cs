using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using System.Collections;

public class IntroCutscene : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;

    void Start()
    {
        videoPlayer.playOnAwake = false;
        videoPlayer.Stop();
        videoPlayer.loopPointReached += OnVideoFinished;
        StartCoroutine(DelayPlay());
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            OnVideoFinished(videoPlayer);

    }

    private IEnumerator DelayPlay()
    {
        yield return new WaitForSeconds(2f);
        videoPlayer.Play();

    }
    private void OnVideoFinished(VideoPlayer vp)
    {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);//the scene that you want to load after the video has ended.

    }
}