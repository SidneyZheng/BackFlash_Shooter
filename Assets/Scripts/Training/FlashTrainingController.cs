using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashTrainingController : MonoBehaviour
{
    internal const string FadeDurationKey = "FlashFadeDuration";

    private float flashStartTime = float.PositiveInfinity;//Start time of the blank screen
    private float flashCheckTime = float.PositiveInfinity;//Orientation check time
    private float nextFlashTime;
    private bool useLeftRoute;
    private Transform selectedBurstPoint;

    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform flashPoint;// Starting point behind the right wall
    [SerializeField] private Transform flashSpawn;// Burst point where the flash check runs.
    [SerializeField] private Transform flashOrb;// The orb that moves between the two points.
    [SerializeField] private float flightDuration = 0.2f;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private Transform flashCurvePoint;
    [SerializeField] private Transform leftFlashSpawn;
    [SerializeField] private Transform leftFlashCurvePoint;
    [SerializeField] private Transform leftFlashPoint;
    [SerializeField] private Transform leftLowBurstPoint;
    [SerializeField] private Transform rightLowBurstPoint;
    [SerializeField, Min(0.1f)] private float minFlashInterval = 4f;
    [SerializeField, Min(0.1f)] private float maxFlashInterval = 8f;
    [SerializeField] private TrainingStats trainingStats;

    // Start is called before the first frame update
    void Start()
    {
        flashOrb.gameObject.SetActive(false);
        flightDuration = PlayerPrefs.GetFloat("FlashFlightDuration", flightDuration);
        fadeDuration = PlayerPrefs.GetFloat(FadeDurationKey, fadeDuration);
        ScheduleNextFlash(Time.unscaledTime);
    }

    // Update is called once per frame
    void Update()
    {
        float now = Time.unscaledTime;
        if (flashCheckTime == float.PositiveInfinity && now >= nextFlashTime)
        {
            useLeftRoute = Random.Range(0, 2) == 0;
            bool useLowRoute = Random.Range(0, 2) == 0;
            Transform highPoint = useLeftRoute ? leftFlashPoint : flashPoint;
            Transform lowPoint = useLeftRoute ? leftLowBurstPoint : rightLowBurstPoint;

            selectedBurstPoint = useLowRoute ? lowPoint : highPoint;
            flashOrb.gameObject.SetActive(true);
            flashCheckTime = now + flightDuration;
        }

        if (flashCheckTime != float.PositiveInfinity)
        {
            float remaining = flashCheckTime - now;//Flash trail duration
            float progress = 1f - remaining / flightDuration;//Flash Progress

            Vector3 start = (useLeftRoute ? leftFlashSpawn : flashSpawn).position;
            Vector3 control = (useLeftRoute ? leftFlashCurvePoint : flashCurvePoint).position;
            Vector3 end = selectedBurstPoint.position;

            Vector3 first = Vector3.Lerp(start, control, progress);
            Vector3 second = Vector3.Lerp(control, end, progress);
            flashOrb.position = Vector3.Lerp(first, second, progress);
        }

        if (now >= flashCheckTime)
        {
            flashCheckTime = float.PositiveInfinity;

            Vector3 burstPosition = selectedBurstPoint.position;
            Vector3 directionToFlash = burstPosition - playerCamera.position;
            float angle = Vector3.Angle(playerCamera.forward, directionToFlash);
            if(angle <= 45)
            {
                flashStartTime = now;
            }

            trainingStats.RecordFlash(angle>45);
            flashOrb.gameObject.SetActive(false);
            ScheduleNextFlash(now);
        }
    }

    private void ScheduleNextFlash(float now)
    {
        float minimum = Mathf.Max(0.1f, minFlashInterval);
        float maximum = Mathf.Max(minimum, maxFlashInterval);
        nextFlashTime = now + Random.Range(minimum, maximum);
    }

    private void OnGUI()
    {
        float elapsed = Time.unscaledTime - flashStartTime;//How much time has passed

        if (elapsed >= 0 && elapsed < fadeDuration)
        {
            float alpha = 1f - elapsed / fadeDuration;
            Rect fullScreen = new Rect(0, 0, Screen.width, Screen.height);

            Color previousColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(fullScreen, Texture2D.whiteTexture);
            GUI.color = previousColor;
        }
    }
}
