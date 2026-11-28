
using System.Collections;
using UnityEngine;

public class Stage1Cutscene : MonoBehaviour
{
    public PlayerController playerController;

    public GameObject cutscenePanel;
    public GameObject characterRevealPanel;

    public CanvasGroup characterRevealCanvasGroup;
    public RectTransform characterRevealRect;

    public float narrativeDuration = 5f;
    public float revealDuration = 3f;
    public float slideDuration = 0.8f;

    Vector2 revealTarget;

    void Start()
    {
        Time.timeScale = 0f;

        playerController.canMove = false;

        characterRevealPanel.SetActive(false);

        revealTarget = characterRevealRect.anchoredPosition;

        StartCoroutine(PlayCutscene());
    }

    IEnumerator PlayCutscene()
    {
        yield return WaitForGameTime(narrativeDuration);

        characterRevealPanel.SetActive(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayCharacterSwitchSFX();

        characterRevealCanvasGroup.alpha = 1f;

        characterRevealRect.anchoredPosition =
            revealTarget + new Vector2(-1920f, 0f);

        yield return Slide(
            characterRevealRect,
            characterRevealRect.anchoredPosition,
            revealTarget
        );

        cutscenePanel.SetActive(false);

        yield return WaitForGameTime(revealDuration);

        yield return Slide(
            characterRevealRect,
            revealTarget,
            revealTarget + new Vector2(1920f, 0f)
        );

        characterRevealPanel.SetActive(false);

        playerController.canMove = true;
        Time.timeScale = 1f;
    }

    IEnumerator WaitForGameTime(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (Time.timeScale > 0f)
                elapsed += Time.unscaledDeltaTime;

            yield return null;
        }
    }

    IEnumerator Slide(RectTransform target, Vector2 start, Vector2 end)
    {
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            if (Time.timeScale > 0f)
            {
                elapsed += Time.unscaledDeltaTime;

                float t = Mathf.Clamp01(elapsed / slideDuration);
                t = Mathf.SmoothStep(0f, 1f, t);

                target.anchoredPosition = Vector2.Lerp(start, end, t);
            }

            yield return null;
        }

        target.anchoredPosition = end;
    }
}
