using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;


public class VideoTriggerScript : MonoBehaviour
{



    VideoPlayer video;

    private 



    void Awake()
    {
        video = GetComponent<VideoPlayer>();
        



    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only react to player
        if (!other.CompareTag("Player")) return;
        StartVideo();

    }

    void CheckOver(UnityEngine.Video.VideoPlayer vp)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);//the scene that you want to load after the video has ended.
    }

    void StartVideo()
    {
        video.Play();
        video.loopPointReached += CheckOver;
    }
}
