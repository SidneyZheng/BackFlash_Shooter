using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashTrainingController : MonoBehaviour
{
    internal const string FadeDurationKey = "FlashFadeDuration";

    private float flashStartTime = float.PositiveInfinity;//Start time of the blank screen
    private float flashCheckTime = float.PositiveInfinity;//Orientation check time

    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform flashPoint;// Starting point behind the right wall
    [SerializeField] private Transform flashSpawn;// Burst point where the flash check runs.
    [SerializeField] private Transform flashOrb;// The orb that moves between the two points.
    [SerializeField] private float flightDuration = 0.2f;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private Transform flashCurvePoint;
    // Start is called before the first frame update
    void Start()
    {
        flashOrb.gameObject.SetActive(false);
        flightDuration = PlayerPrefs.GetFloat("FlashFlightDuration", flightDuration);
        fadeDuration = PlayerPrefs.GetFloat(FadeDurationKey, fadeDuration);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            flashOrb.gameObject.SetActive(true);
            flashCheckTime = Time.unscaledTime + flightDuration;
        }

        if (flashCheckTime != float.PositiveInfinity)
        {
            float remaining = flashCheckTime - Time.unscaledTime;//Flash trail duration
            float progress = 1f - remaining / flightDuration;//Flash Progress

            Vector3 start = flashSpawn.position;
            Vector3 end = flashPoint.position;

            Vector3 control = flashCurvePoint.position;

            Vector3 first = Vector3.Lerp(start, control, progress);
            Vector3 second = Vector3.Lerp(control, end, progress);
            flashOrb.position = Vector3.Lerp(first, second, progress);
        }

        if (Time.unscaledTime >= flashCheckTime)
        {
            flashCheckTime = float.PositiveInfinity;

            Vector3 directionToFlash = flashPoint.position - playerCamera.position;
            float angle = Vector3.Angle(playerCamera.forward, directionToFlash);
            if(angle <= 45)
            {
                flashStartTime = Time.unscaledTime;
            }
            flashOrb.gameObject.SetActive(false);
        }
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
