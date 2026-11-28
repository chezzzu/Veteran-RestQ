
using UnityEngine;
using TMPro;
using System.Collections;

public class AutoScrollObjective : MonoBehaviour
{
    [Header("References")]
    public TMP_Text objectiveText;
    public RectTransform textRect;

    [Header("Settings")]
    public float scrollSpeed = 50f;
    public float delay = 1.5f;

    private RectTransform viewportRect;
    private Vector2 startPosition;
    private Coroutine scrollCoroutine;

    void Awake()
    {
        viewportRect = GetComponent<RectTransform>();

        if (textRect != null)
            startPosition = textRect.anchoredPosition;
    }

    public void UpdateScroll()
    {
        if (objectiveText == null || textRect == null || viewportRect == null)
            return;

        if (scrollCoroutine != null)
            StopCoroutine(scrollCoroutine);

        textRect.anchoredPosition = startPosition;

        Canvas.ForceUpdateCanvases();

        float textWidth = objectiveText.preferredWidth;

        textRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            textWidth
        );

        if (textWidth > viewportRect.rect.width)
        {
            scrollCoroutine = StartCoroutine(ScrollText());
        }
    }

    IEnumerator ScrollText()
    {
        yield return new WaitForSeconds(delay);

        float batasGerak = objectiveText.preferredWidth -
            viewportRect.rect.width;

        while (textRect.anchoredPosition.x > startPosition.x - batasGerak)
        {
            textRect.anchoredPosition = Vector2.MoveTowards(
                textRect.anchoredPosition,
                new Vector2(startPosition.x - batasGerak, startPosition.y),
                scrollSpeed * Time.deltaTime
            );

            yield return null;
        }

        yield return new WaitForSeconds(delay);

        textRect.anchoredPosition = startPosition;

        scrollCoroutine = StartCoroutine(ScrollText());
    }
}
