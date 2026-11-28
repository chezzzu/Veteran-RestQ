
using UnityEngine;

public class ObjectiveArrow : MonoBehaviour
{
    [Header("References")]
    public MissionManager missionManager;
    public CharacterSwitcher characterSwitcher;
    public Transform target;

    [Header("Arrow Settings")]
    public bool arrowForEvacuation;

    [Header("Distance Settings")]
    public float maxDistance = 30f;
    public float minDistance = 3f;

    [Header("Scale Settings")]
    public float maxScale = 5f;
    public float minScale = 0.1f;

    [Header("Floating Animation")]
    public float amplitude = 0.4f;
    public float frequency = 2f;

    private Vector3 startPosition;
    private Vector3 originalScale;
    private Renderer[] arrowRenderers;

    void Start()
    {
        startPosition = transform.localPosition;
        originalScale = transform.localScale;
        arrowRenderers = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        if (missionManager == null ||
            characterSwitcher == null ||
            target == null)
        {
            AturPanah(false);
            return;
        }

        bool faseAktif = false;

        switch (missionManager.currentPhase)
        {
            case MissionManager.MissionPhase.Rescue:
                faseAktif = arrowForEvacuation;
                break;

            case MissionManager.MissionPhase.Transport:
                if (missionManager.currentTransportStep ==
                    MissionManager.TransportStep.PickupVictim)
                {
                    faseAktif = arrowForEvacuation;
                }
                else if (missionManager.currentTransportStep ==
                    MissionManager.TransportStep.DeliverVictim)
                {
                    faseAktif = !arrowForEvacuation;
                }
                break;
        }

        if (!faseAktif)
        {
            AturPanah(false);
            return;
        }

        Transform playerAktif = characterSwitcher.ActiveCharacter;

        if (playerAktif == null)
        {
            AturPanah(false);
            return;
        }

        float distance = Vector3.Distance(
            playerAktif.position,
            target.position
        );

        bool isVisible = distance > minDistance;

        AturPanah(isVisible);

        if (!isVisible)
            return;

        float t = Mathf.InverseLerp(
            minDistance,
            maxDistance,
            distance
        );

        float scale = Mathf.Lerp(
            minScale,
            maxScale,
            t
        );

        transform.localScale = originalScale * scale;

        float newY = Mathf.Sin(Time.time * frequency) * amplitude;

        transform.localPosition = startPosition +
            new Vector3(0f, newY, 0f);
    }

    void AturPanah(bool aktif)
    {
        foreach (Renderer rend in arrowRenderers)
        {
            rend.enabled = aktif;
        }
    }
}
