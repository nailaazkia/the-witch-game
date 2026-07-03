using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Plays a looping video as the Main Menu background.
/// Attach this to the Background_Menu GameObject.
/// The video file should be placed in Assets/StreamingAssets/menu_background.mp4
/// </summary>
[RequireComponent(typeof(RawImage))]
public class MainMenuVideoBackground : MonoBehaviour
{
    [Header("Video Settings")]
    [Tooltip("Filename of the video in StreamingAssets folder.")]
    [SerializeField] private string videoFileName = "menu_background.mp4";

    [Tooltip("Should the video loop continuously?")]
    [SerializeField] private bool loop = true;

    [Tooltip("Playback speed multiplier.")]
    [SerializeField, Range(0.5f, 2.0f)] private float playbackSpeed = 1.0f;

    private VideoPlayer _videoPlayer;
    private RawImage _rawImage;
    private RenderTexture _renderTexture;

    void Awake()
    {
        _rawImage = GetComponent<RawImage>();

        // Create a VideoPlayer component if not already present
        _videoPlayer = GetComponent<VideoPlayer>();
        if (_videoPlayer == null)
        {
            _videoPlayer = gameObject.AddComponent<VideoPlayer>();
        }

        SetupVideoPlayer();
    }

    private void SetupVideoPlayer()
    {
        // Build the full path to the video in StreamingAssets
        string videoPath = System.IO.Path.Combine(Application.streamingAssetsPath, videoFileName);

        // Configure the VideoPlayer
        _videoPlayer.source = VideoSource.Url;
        _videoPlayer.url = videoPath;
        _videoPlayer.playOnAwake = false;
        _videoPlayer.isLooping = loop;
        _videoPlayer.playbackSpeed = playbackSpeed;
        _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        _videoPlayer.audioOutputMode = VideoAudioOutputMode.None; // Background video, no audio needed

        // Create a RenderTexture for the video output
        // We use a reasonable resolution; adjust if needed
        _renderTexture = new RenderTexture(1920, 1088, 0);
        _renderTexture.Create();

        _videoPlayer.targetTexture = _renderTexture;

        // Assign the RenderTexture to the RawImage so it displays on the UI Canvas
        _rawImage.texture = _renderTexture;

        // Subscribe to the prepareCompleted event so we start playback only when ready
        _videoPlayer.prepareCompleted += OnVideoPrepared;
        _videoPlayer.Prepare();
    }

    private void OnVideoPrepared(VideoPlayer source)
    {
        // Optionally update the RenderTexture size to match the actual video dimensions
        if (source.width > 0 && source.height > 0)
        {
            if (_renderTexture.width != (int)source.width || _renderTexture.height != (int)source.height)
            {
                _renderTexture.Release();
                _renderTexture.width = (int)source.width;
                _renderTexture.height = (int)source.height;
                _renderTexture.Create();
                _rawImage.texture = _renderTexture;
            }
        }

        source.Play();
        Debug.Log($"[VideoBackground] Playing: {videoFileName} ({source.width}x{source.height} @ {source.frameRate}fps)");
    }

    void OnDestroy()
    {
        if (_videoPlayer != null)
        {
            _videoPlayer.prepareCompleted -= OnVideoPrepared;
            _videoPlayer.Stop();
        }

        if (_renderTexture != null)
        {
            _renderTexture.Release();
            Destroy(_renderTexture);
        }
    }
}
