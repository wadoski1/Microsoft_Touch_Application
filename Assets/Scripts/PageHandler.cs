using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class PageHandler : MonoBehaviour
{
    [Header("Main Home Page")]
    public GameObject homePage;

    [Header("Sub Pages (each with a VideoPlayer)")]
    public GameObject[] subPages;

    private VideoPlayer[] subPageVideos;
    private CanvasGroup[] subPageCanvasGroups;
    private int currentPageIndex = -1;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;

    private void Start()
    {
        subPageVideos = new VideoPlayer[subPages.Length];
        subPageCanvasGroups = new CanvasGroup[subPages.Length];

        for (int i = 0; i < subPages.Length; i++)
        {
            subPageVideos[i] = subPages[i].GetComponentInChildren<VideoPlayer>(true);

            CanvasGroup cg = subPages[i].GetComponent<CanvasGroup>();
            if (cg == null) cg = subPages[i].AddComponent<CanvasGroup>();
            subPageCanvasGroups[i] = cg;
        }

        ShowHomePage();
    }

    public void ShowHomePage()
    {
        homePage.SetActive(true);
        currentPageIndex = -1;

        for (int i = 0; i < subPages.Length; i++)
        {
            subPages[i].SetActive(false);
            subPageCanvasGroups[i].alpha = 0;

            if (subPageVideos[i] != null)
            {
                subPageVideos[i].Stop();
                subPageVideos[i].frame = 0;
            }
        }
    }

    public void ShowSubPage(int index)
    {
        homePage.SetActive(false);
        currentPageIndex = index;

        for (int i = 0; i < subPages.Length; i++)
        {
            bool isActive = (i == index);
            subPages[i].SetActive(isActive);

            if (isActive)
            {
                StartCoroutine(FadeInPage(i));
            }
            else
            {
                subPageVideos[i]?.Stop();
                subPageVideos[i].frame = 0;
                subPageCanvasGroups[i].alpha = 0;
            }
        }
    }

    IEnumerator FadeInPage(int i)
    {
        CanvasGroup cg = subPageCanvasGroups[i];
        cg.alpha = 0;

        if (subPageVideos[i] != null)
        {
            subPageVideos[i].Stop();
            subPageVideos[i].frame = 0;
            subPageVideos[i].Play();
        }

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            yield return null;
        }
        cg.alpha = 1;
    }

    public void GoBack()
    {
        if (currentPageIndex != -1)
        {
            ShowHomePage();
        }
    }
}
