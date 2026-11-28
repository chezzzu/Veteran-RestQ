
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSwitchTransition : MonoBehaviour
{
    public CharacterSwitcher characterSwitcher;

    public GameObject characterSwitchPanel;
    public CanvasGroup panelCanvasGroup;
    public RectTransform panelRect;

    public Image characterPortrait;
    public TMP_Text characterName;

    public Sprite elliotPortrait;
    public Sprite clairePortrait;

    public PlayerController arthurController;
    public PlayerController elliotController;
    public PlayerController claireController;

    public float revealDuration = 3f;
    public float slideDuration = 0.8f;

    Vector2 panelTarget;
    bool isTransitioning;

    void Start()
    {
        panelTarget = panelRect.anchoredPosition;
        characterSwitchPanel.SetActive(false);
    }

    public void SwitchToElliot()
    {
        StartCoroutine(PlayTransition(
            elliotPortrait,
            "ELLIOT",
            characterSwitcher.GantiKeElliot
        ));
    }

    public void SwitchToClaire()
    {
        StartCoroutine(PlayTransition(
            clairePortrait,
            "CLAIRE",
            characterSwitcher.GantiKeClaire
        ));
    }

    IEnumerator PlayTransition(Sprite portrait, string nama, System.Action switchCharacter)
    {
        if (isTransitioning)
            yield break;

        isTransitioning = true;

        Time.timeScale = 0f;

        arthurController.canMove = false;
        elliotController.canMove = false;
        claireController.canMove = false;

        characterPortrait.sprite = portrait;
        characterName.text = nama;

        characterSwitchPanel.SetActive(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayCharacterSwitchSFX();

        panelCanvasGroup.alpha = 1f;

        panelRect.anchoredPosition =
            panelTarget + new Vector2(-1920f, 0f);

        yield return Slide(
            panelRect,
            panelRect.anchoredPosition,
            panelTarget
        );

        switchCharacter?.Invoke();

        yield return new WaitForSecondsRealtime(revealDuration);

        yield return Slide(
            panelRect,
            panelTarget,
            panelTarget + new Vector2(1920f, 0f)
        );

        characterSwitchPanel.SetActive(false);

        Time.timeScale = 1f;

        if (arthurController.gameObject.activeInHierarchy)
            arthurController.canMove = true;

        if (elliotController.gameObject.activeInHierarchy)
            elliotController.canMove = true;

        if (claireController.gameObject.activeInHierarchy)
            claireController.canMove = true;

        isTransitioning = false;
    }

    IEnumerator Slide(RectTransform target, Vector2 start, Vector2 end)
    {
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / slideDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            target.anchoredPosition = Vector2.Lerp(start, end, t);

            yield return null;
        }

        target.anchoredPosition = end;
    }
}
