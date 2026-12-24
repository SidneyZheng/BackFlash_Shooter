using System;
using UnityEngine;
using Random = UnityEngine.Random;

[DisallowMultipleComponent]
public sealed class ShootingTargets : MonoBehaviour
{
    [SerializeField] private SphereCollider[] targets = Array.Empty<SphereCollider>();
    [SerializeField] private Bounds spawnBounds = new Bounds(new Vector3(0f, 2.6f, 1f), new Vector3(7f, 2f, 5f));
    [SerializeField, Min(0f)] private float spawnPadding = 0.05f;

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

        if (min.x <= max.x && min.y <= max.y && min.z <= max.z)
        {
            // Check the latest collider positions before trying candidates, including the player's collider.
            Physics.SyncTransforms();
            for (int attempt = 0; attempt < 64; attempt++)
            {
                var candidate = new Vector3(Random.Range(min.x, max.x), Random.Range(min.y, max.y), Random.Range(min.z, max.z));
                if (Physics.CheckSphere(candidate, clearance, Physics.AllLayers, QueryTriggerInteraction.Ignore))
                    continue;

                target.transform.position += candidate - target.transform.TransformPoint(target.center);
                Physics.SyncTransforms();
                return;
            }
        }

        // A blocked or undersized spawn area must not remove a target or force it into a collider.
        Debug.LogWarning($"No clear spawn position found for {target.name}. Check Shooting Targets spawn bounds.", this);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(spawnBounds.center, spawnBounds.size);
    }
}
