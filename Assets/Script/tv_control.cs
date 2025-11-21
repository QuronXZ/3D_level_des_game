using UnityEngine;
using UnityEngine.Video;

public class tv_control : MonoBehaviour

{
    public VideoPlayer videoPlayer;
    public VideoClip video1;
    public VideoClip video2;

    private bool playingVideo1 = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Toggle
            if (playingVideo1)
            {
                videoPlayer.clip = video2;
            }
            else
            {
                videoPlayer.clip = video1;
            }

            playingVideo1 = !playingVideo1;

            // Restart playback
            videoPlayer.Stop();
            videoPlayer.Play();
        }
    }
}