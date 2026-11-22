
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip mainMenuBGM;
    public AudioClip gameplayBGM;
    public AudioClip stageCompleteBGM;

    [Header("Fade Settings")]
    public float fadeInDuration = 5f;
    public float fadeOutDuration = 1.5f;

    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float bgmVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    private Coroutine musicCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;

        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = 0f;

        ApplyVolume();
    }

    private void Start()
    {
        PlaySceneBGM(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlaySceneBGM(scene.name);
    }

    private void PlaySceneBGM(string sceneName)
    {
        if (sceneName == "MainMenu")
        {
            PlayBGM(mainMenuBGM);
        }
        else if (sceneName == "Stage1" ||
                 sceneName == "Stage2" ||
                 sceneName == "Stage3")
        {
            PlayBGM(gameplayBGM);
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        if (musicCoroutine != null)
            StopCoroutine(musicCoroutine);

        musicCoroutine = StartCoroutine(ChangeBGM(clip));
    }

    private IEnumerator ChangeBGM(AudioClip newClip)
    {
        if (musicSource.isPlaying)
        {
            float startVolume = musicSource.volume;
            float elapsed = 0f;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;

                float t = fadeOutDuration > 0f
                    ? Mathf.Clamp01(elapsed / fadeOutDuration)
                    : 1f;

                musicSource.volume = Mathf.Lerp(startVolume, 0f, t);

                yield return null;
            }
        }

        musicSource.Stop();
        musicSource.clip = newClip;
        musicSource.loop = true;
        musicSource.volume = 0f;
        musicSource.Play();

        float fadeElapsed = 0f;

        while (fadeElapsed < fadeInDuration)
        {
            fadeElapsed += Time.unscaledDeltaTime;

            float t = fadeInDuration > 0f
                ? Mathf.Clamp01(fadeElapsed / fadeInDuration)
                : 1f;

            t = Mathf.SmoothStep(0f, 1f, t);

            float targetVolume = bgmVolume * masterVolume;

            musicSource.volume = Mathf.Lerp(0f, targetVolume, t);

            yield return null;
        }

        musicSource.volume = bgmVolume * masterVolume;
        musicCoroutine = null;
    }

    public void StopBGM()
    {
        if (musicCoroutine != null)
            StopCoroutine(musicCoroutine);

        musicCoroutine = StartCoroutine(FadeOutAndStop());
    }

    private IEnumerator FadeOutAndStop()
    {
        float startVolume = musicSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = fadeOutDuration > 0f
                ? Mathf.Clamp01(elapsed / fadeOutDuration)
                : 1f;

            musicSource.volume = Mathf.Lerp(startVolume, 0f, t);

            yield return null;
        }

        musicSource.Stop();
        musicSource.volume = 0f;
        musicCoroutine = null;
    }

    public void PauseBGM()
    {
        musicSource.Pause();
    }

    public void ResumeBGM()
    {
        musicSource.UnPause();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void ApplyVolume()
    {
        if (musicCoroutine == null)
            musicSource.volume = bgmVolume * masterVolume;

        sfxSource.volume = masterVolume;
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = value;
        ApplyVolume();
    }

    public void SetBGMVolume(float value)
    {
        bgmVolume = value;
        ApplyVolume();
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = value;
        ApplyVolume();
    }

    public void PlayStageCompleteBGM()
    {
        PlayBGM(stageCompleteBGM);
    }

    public void ChangeMasterVolume(float value)
{
    Debug.Log("Master: " + value);

    if (AudioManager.Instance != null)
        AudioManager.Instance.SetMasterVolume(value);
}

public void ChangeBGMVolume(float value)
{
    Debug.Log("BGM: " + value);

    if (AudioManager.Instance != null)
        AudioManager.Instance.SetBGMVolume(value);
}

public void ChangeSFXVolume(float value)
{
    Debug.Log("SFX: " + value);

    if (AudioManager.Instance != null)
        AudioManager.Instance.SetSFXVolume(value);
}
}
