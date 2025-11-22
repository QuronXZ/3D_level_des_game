using UnityEngine;
using UnityEngine.Video;

public class tv_control : MonoBehaviour

{
    public VideoPlayer videoPlayer;
    public VideoClip video1;
    public VideoClip video2;

    private bool playingVideo1 = true;

    // ⭐ Separate timestamps for each video
    private double timeVideo1 = 0;
    private double timeVideo2 = 0;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
           change_channel();
        }
    }


    public void change_channel()
    {

        // ⭐ Save current video's time before switching
        if (playingVideo1)
            timeVideo1 = videoPlayer.time;
        else
            timeVideo2 = videoPlayer.time;

        if (playingVideo1)
        {
            videoPlayer.clip = video2;
        }
        else
        {
            videoPlayer.clip = video1;
        }

        playingVideo1 = !playingVideo1;

        // ⭐ Assign the saved timestamp for the new video
        if (playingVideo1)
            videoPlayer.time = timeVideo1;
        else
            videoPlayer.time = timeVideo2;
        videoPlayer.Play();
    }

}