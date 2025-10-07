using System.Collections;
using UnityEngine;
using RenderHeads.Media.AVProVideo;

public class MidVideoController2 : MonoBehaviour
{
    [SerializeField] private MediaPlayer m_videoPlayer;
    [SerializeField] private GameObject m_videoPanel;
    [SerializeField] private CanvasGroup m_canvasGroup;   
    [SerializeField] private float fadeDuration = 0.5f;

    private string path;

    private void Start()
    {
        path = $"{Application.streamingAssetsPath}/TopicVideos/";
        m_videoPlayer.Events.AddListener(OnVideoEvent);

        if (m_canvasGroup != null)
        {
            m_canvasGroup.alpha = 0f;
            m_videoPanel.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (m_videoPanel != null)
            m_videoPanel.SetActive(false);
    }

    public void SelectVideo(string videoName)
    {
        string fullPath = path + videoName;
        if (!videoName.EndsWith(".mp4") && !videoName.EndsWith(".webm") && !videoName.EndsWith(".mov"))
            fullPath += ".mp4"; 

        m_videoPanel.SetActive(true);
        StartCoroutine(FadeCanvasGroup(m_canvasGroup, 0f, 1f, fadeDuration));

        m_videoPlayer.OpenVideoFromFile(MediaPlayer.FileLocation.RelativeToStreamingAssetsFolder, fullPath);
        m_videoPlayer.Control.Seek(0);
    }

    private void OnVideoEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
    {
        switch (et)
        {
            case MediaPlayerEvent.EventType.ReadyToPlay:
                mp.Control.Play();
                break;

            case MediaPlayerEvent.EventType.FinishedPlaying:
                StartCoroutine(FadeOutAndDeactivate());
                break;
        }
    }

    private IEnumerator FadeOutAndDeactivate()
    {
        yield return FadeCanvasGroup(m_canvasGroup, 1f, 0f, fadeDuration);
        m_videoPanel.SetActive(false);
        m_videoPlayer.Control.Stop();
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup group, float start, float end, float duration)
    {
        float elapsed = 0f;
        group.alpha = start;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(start, end, elapsed / duration);
            yield return null;
        }
        group.alpha = end;
    }
}
