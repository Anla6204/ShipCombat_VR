using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class VideoPingPong : MonoBehaviour
{
    private VideoPlayer _videoPlayer;
    private bool _playingForward = true;

    void Awake()
    {
        _videoPlayer = GetComponent<VideoPlayer>();
        _videoPlayer.isLooping = false; // Disable default looping
    }

    void Update()
    {
        if (!_videoPlayer.isPrepared) return;

        double currentSpeed = _videoPlayer.playbackSpeed > 0 ? _videoPlayer.playbackSpeed : 1.0;

        if (_playingForward)
        {
            if (!_videoPlayer.isPlaying) _videoPlayer.Play();

            // If near the end, switch to backward
            if (_videoPlayer.time >= _videoPlayer.length - 0.05f)
            {
                _playingForward = false;
                _videoPlayer.Pause();
            }
        }
        else
        {
            // Manual backward scrubbing
            double newTime = _videoPlayer.time - (Time.unscaledDeltaTime * currentSpeed);
            if (newTime <= 0.05f)
            {
                _playingForward = true;
                _videoPlayer.time = 0;
                _videoPlayer.Play();
            }
            else
            {
                _videoPlayer.time = newTime;
            }
        }
    }
}
