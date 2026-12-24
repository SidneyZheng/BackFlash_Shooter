// Attached to Main Camera.
//完成
// Handles shooting, ammunition and reloading.
// Handles shooting with unlimited ammunition.

using UnityEngine;

[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public sealed class RaycastShooter : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float shotsPerSecond = 5f;
    [SerializeField, Min(0.01f)] private float maxRange = 100f;
    //完成
    // [SerializeField, Min(1)] private int magazineCapacity = 12;
    // [SerializeField, Min(0f)] private float reloadDuration = 1.5f;
    [SerializeField] private ShootingTargets targets;
    [SerializeField, Range(0.3f, 2f)] private float crosshairScale = 0.5f;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private float hitMarkerDuration = 0.12f;
    [SerializeField] private TrainingStats trainingStats;

    private Camera aimCamera;
    private Transform shooterRoot;
    private bool shotRequested;
    private float nextShotTime;
    private float hitMarkerStartTime = float.PositiveInfinity;
    //完成
    // private int ammoInMagazine;
    // private bool isReloading;
    // private float reloadCompleteTime;

    private void Awake()
    {
        aimCamera = GetComponent<Camera>();
        Rigidbody playerBody = GetComponentInParent<Rigidbody>();
        // Find the player root to avoid hitting the player itself.
        shooterRoot = playerBody != null ? playerBody.transform : transform;
        //完成
        // ammoInMagazine = magazineCapacity;
    }

    private void Update()
    {
        //完成
        // float now = Time.time;
        // if (Input.GetKeyDown(KeyCode.R))
        //     TryReload(now);

        // FinishReloadIfReady(now);
        shotRequested = Input.GetMouseButtonDown(0);
    }

    private void LateUpdate()
    {
        if (shotRequested)
            TryShoot(Time.time);
    }

    //完成
    /*
    private void TryReload(float now)
    {
        if (isReloading || ammoInMagazine >= magazineCapacity)
            return;

        isReloading = true;
        reloadCompleteTime = now + reloadDuration;
    }

    private void FinishReloadIfReady(float now)
    {
        if (!isReloading || now < reloadCompleteTime)
            return;

        ammoInMagazine = magazineCapacity;
        isReloading = false;
    }
    */

    private void TryShoot(float now)
    {
        //完成
        // if (isReloading || ammoInMagazine <= 0 || now < nextShotTime)
        //     return;

        // ammoInMagazine--;
        if (now < nextShotTime)
            return;
        bool isHit = false;
        nextShotTime = now + 1f / shotsPerSecond;
        muzzleFlash.Play();
        // Use the viewport centre for aim and the camera position for range.
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        ray.origin = aimCamera.transform.position;

        // RaycastAll is unordered; keep the closest hit outside the player hierarchy.
        RaycastHit closest = default;
        foreach (RaycastHit hit in Physics.RaycastAll(ray, maxRange,
                     Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.transform.IsChildOf(shooterRoot))
                continue;

            if (closest.collider == null || hit.distance < closest.distance)
                closest = hit;
        }
        
        if (closest.collider is SphereCollider target && targets != null && targets.HandleHit(target))
        {
            isHit = true;
            hitMarkerStartTime = Time.unscaledTime;
        }
        trainingStats.RecordShot(isHit);
        
        //  Debug.Log($"Hit {target.name} | Distance: {closest.distance:F2} | Point: {closest.point.ToString("F2")}", target);
    }


    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint)
            return;

        Rect viewport = aimCamera.pixelRect;
        Vector2 center = viewport.center;
        center.y = Screen.height - center.y;
        Texture2D pixel = Texture2D.whiteTexture;
        Color previousColor = GUI.color;

        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(center.x - 9f * crosshairScale, center.y - 2f * crosshairScale, 18f * crosshairScale, 4f * crosshairScale), pixel);
        GUI.DrawTexture(new Rect(center.x - 2f * crosshairScale, center.y - 9f * crosshairScale, 4f * crosshairScale, 18f * crosshairScale), pixel);

        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(center.x - 8f * crosshairScale, center.y - 1f * crosshairScale, 16f * crosshairScale, 2f * crosshairScale), pixel);
        GUI.DrawTexture(new Rect(center.x - 1f * crosshairScale, center.y - 8f * crosshairScale, 2f * crosshairScale, 16f * crosshairScale), pixel);

        //完成
        /*
        string status = isReloading
    ? $"Reloading... {Mathf.Max(0f, reloadCompleteTime - Time.time):0.0}s"
    : ammoInMagazine == 0 ? "Out of ammo!"
    : ammoInMagazine == magazineCapacity ? "Ready" : "R: Reload";

    GUI.Box(new Rect(viewport.xMax - 156f, Screen.height - viewport.yMin - 66f, 144f, 54f),
    $"Ammo  {ammoInMagazine} / {magazineCapacity}\n{status}");
        */

        float elapsed = Time.unscaledTime - hitMarkerStartTime;

        if (elapsed >= 0f && elapsed < hitMarkerDuration)
        {
            float alpha = 1f - elapsed / hitMarkerDuration;
            GUI.color = new Color(1f, 1f, 1f, alpha);

            Matrix4x4 previousMatrix = GUI.matrix;

            GUIUtility.RotateAroundPivot(45f, center);

            GUI.DrawTexture(new Rect(center.x - 14f, center.y - 1f, 7f, 2f), pixel);
            GUI.DrawTexture(new Rect(center.x + 7f, center.y - 1f, 7f, 2f), pixel);
            GUI.DrawTexture(new Rect(center.x - 1f, center.y - 14f, 2f, 7f), pixel);
            GUI.DrawTexture(new Rect(center.x - 1f, center.y + 7f, 2f, 7f), pixel);

            GUI.matrix = previousMatrix;
            GUI.color = previousColor;
        }

        GUI.Box(new Rect(viewport.xMax - 156f, Screen.height - viewport.yMin - 48f, 144f, 36f),
            "Ammo ∞");

    GUI.color = previousColor;
    }
}
