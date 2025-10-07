using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonAnimator : MonoBehaviour
{
    [System.Serializable]
    public class PageInfo
    {
        public Button button;                
        public GameObject targetPage;        
        public RectTransform targetPosition; 
        public Button backButton;            
    }

    [SerializeField] private PageInfo[] pages;  
    [SerializeField] private GameObject page1;  
    [SerializeField] private float moveDuration = 0.6f;

    private PageInfo activePageInfo;
    private RectTransform activeButtonRect;
    private Transform originalParent;
    private Vector2 originalPosition;

    private void Start()
    {
        // Assign click and back listeners
        foreach (var p in pages)
        {
            if (p.button != null)
                p.button.onClick.AddListener(() => OnButtonSelected(p));

            if (p.backButton != null)
                p.backButton.onClick.AddListener(OnBackPressed);
        }
    }

    private void OnButtonSelected(PageInfo pageInfo)
    {
        activePageInfo = pageInfo;
        activeButtonRect = pageInfo.button.GetComponent<RectTransform>();

        originalParent = activeButtonRect.parent;
        originalPosition = activeButtonRect.anchoredPosition;

        pageInfo.targetPage.SetActive(true);

        activeButtonRect.SetParent(pageInfo.targetPage.transform, true);

        activeButtonRect.DOAnchorPos(pageInfo.targetPosition.anchoredPosition, moveDuration)
            .SetEase(Ease.OutQuad);
        activeButtonRect.DOScale(new Vector3(0.6f, 0.6f, 0.6f), moveDuration)
            .SetEase(Ease.OutQuad);

        foreach (var p in pages)
        {
            if (p != pageInfo)
            {
                CanvasGroup cg = p.button.GetComponent<CanvasGroup>();
                if (cg == null) cg = p.button.gameObject.AddComponent<CanvasGroup>();
                cg.DOFade(0, 0.3f);
                p.button.interactable = false;
            }
        }
    }

    private void OnBackPressed()
    {
        if (activePageInfo == null) return;

        activeButtonRect.SetParent(originalParent, true);
        activeButtonRect.DOAnchorPos(originalPosition, moveDuration)
            .SetEase(Ease.InOutQuad);
        activeButtonRect.DOScale(Vector3.one, moveDuration)
            .SetEase(Ease.InOutQuad);

        foreach (var p in pages)
        {
            CanvasGroup cg = p.button.GetComponent<CanvasGroup>();
            if (cg != null)
                cg.DOFade(1, 0.3f);

            p.button.interactable = true;
        }

        DOVirtual.DelayedCall(moveDuration, () =>
        {
            activePageInfo.targetPage.SetActive(false);
        });

        activePageInfo = null;
    }
}
