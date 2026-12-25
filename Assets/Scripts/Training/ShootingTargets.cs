using System;
using UnityEngine;
using Random = UnityEngine.Random;

[DisallowMultipleComponent]
public sealed class ShootingTargets : MonoBehaviour
{
    [SerializeField] private SphereCollider[] targets = Array.Empty<SphereCollider>();
    [SerializeField] private Bounds spawnBounds = new Bounds(new Vector3(0f, 2.6f, 1f), new Vector3(7f, 2f, 5f));
    [SerializeField, Min(0f)] private float spawnPadding = 0.05f;

    [SerializeField] private Transform playerCamera;
    [SerializeField, Min(0f)] private float minSpawnAngle = 1f;

    [SerializeField, Min(0f)] private float nearHalfWidth = 2.5f;
    [SerializeField, Min(0f)] private float farHalfWidth = 5.5f;

    public bool HandleHit(SphereCollider target)
    {
        if (target == null || Array.IndexOf(targets, target) < 0)
            return false;

        AudioSource hitSound = GetComponent<AudioSource>();
        if (hitSound != null && hitSound.clip != null)
        {
            hitSound.PlayOneShot(hitSound.clip);
        }
        Respawn(target);
        return true;
    }

    private void Respawn(SphereCollider target)
    {
        Vector3 scale = target.transform.lossyScale;
        float radius = target.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
        float clearance = radius + spawnPadding;
        Vector3 margin = Vector3.one * clearance;
        Vector3 min = spawnBounds.min + margin;
        Vector3 max = spawnBounds.max - margin;

        if (min.y <= max.y && min.z <= max.z && spawnBounds.size.z > 0f)
        {
            // Check the latest collider positions before trying candidates, including the player's collider.
            Physics.SyncTransforms();
            float slope = (farHalfWidth - nearHalfWidth) / spawnBounds.size.z;
            float horizontalMargin = clearance * Mathf.Sqrt(1f + slope * slope);
            for (int attempt = 0; attempt < 64; attempt++)
            {
                float z = Random.Range(min.z, max.z);
                float t = Mathf.InverseLerp(spawnBounds.min.z, spawnBounds.max.z, z);

                float halfWidth = Mathf.Lerp(nearHalfWidth, farHalfWidth, t);
                float availableWidth = halfWidth - horizontalMargin;

                if (availableWidth < 0f)
                    continue;

                // 修改：在安全范围内随机生成
                float x = Random.Range(-availableWidth, availableWidth);
                var candidate = new Vector3(x, Random.Range(min.y, max.y),z);
                if (Physics.CheckSphere(candidate, clearance, Physics.AllLayers, QueryTriggerInteraction.Ignore))
                    continue;

                if (!IsPositionValid(candidate, target))
                    continue;

                target.transform.position += candidate - target.transform.TransformPoint(target.center);
                Physics.SyncTransforms();
                return;
            }
        }

        // A blocked or undersized spawn area must not remove a target or force it into a collider.
        Debug.LogWarning($"No clear spawn position found for {target.name}. Check Shooting Targets spawn bounds.", this);
    }

    private bool IsPositionValid(Vector3 candidate, SphereCollider target)
    {
        Vector3 candidateDirection = candidate-playerCamera.position;
        foreach (SphereCollider other in targets)
        {
            if (other == target)
                continue;

            Vector3 otherDirection = other.bounds.center - playerCamera.position;
            if (Vector3.Angle(candidateDirection, otherDirection) < minSpawnAngle)
                return false;
        }
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        // Respawn samples X symmetrically around world zero.
        Vector3 min = spawnBounds.min;
        Vector3 max = spawnBounds.max;
        Vector3 nearLeft = new Vector3(-nearHalfWidth, min.y, min.z);
        Vector3 nearRight = new Vector3(nearHalfWidth, min.y, min.z);
        Vector3 farRight = new Vector3(farHalfWidth, min.y, max.z);
        Vector3 farLeft = new Vector3(-farHalfWidth, min.y, max.z);
        Vector3 height = Vector3.up * spawnBounds.size.y;

        DrawSpawnSide(nearLeft, nearRight, height);
        DrawSpawnSide(nearRight, farRight, height);
        DrawSpawnSide(farRight, farLeft, height);
        DrawSpawnSide(farLeft, nearLeft, height);
    }

    private static void DrawSpawnSide(Vector3 start, Vector3 end, Vector3 height)
    {
        Gizmos.DrawLine(start, end);
        Gizmos.DrawLine(start + height, end + height);
        Gizmos.DrawLine(start, start + height);
    }
}
