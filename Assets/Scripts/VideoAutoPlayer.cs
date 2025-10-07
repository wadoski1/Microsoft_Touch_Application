using UnityEngine;
using UnityEngine.Video;
using System.Collections;

[RequireComponent(typeof(VideoPlayer))]
[RequireComponent(typeof(CanvasGroup))]
public class VideoAutoPlayer : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    private CanvasGroup canvasGroup;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;

    private void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        canvasGroup = GetComponent<CanvasGroup>();

        // Start hidden
        canvasGroup.alpha = 0;
        gameObject.SetActive(true);
    }

    private void OnEnable()
    {
        StartCoroutine(PlayWithFadeIn());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        videoPlayer.Stop();
        videoPlayer.frame = 0;
        canvasGroup.alpha = 0;
    }

    private IEnumerator PlayWithFadeIn()
    {
        // Prepare the video before playing
        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared)
            yield return null;

        // Once prepared, start playing and fade in
        videoPlayer.Play();
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 1;
    }
}
