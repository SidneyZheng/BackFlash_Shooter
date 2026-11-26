using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

public sealed class MovementSpeedTests
{
    private const int WarmupSteps = 5;
    private const int SampleSteps = 50;
    private const float ExpectedSpeed = 3f;
    private const float SpeedTolerance = ExpectedSpeed * 0.01f;
    private const float ZeroTolerance = 0.0001f;
    private const float DirectionToleranceDegrees = 1f;

    private GameObject floor;
    private GameObject player;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisibility;

    [UnityTest]
    public IEnumerator HorizontalSpeedMatchesAcrossDirectionsAndStopsForNeutralInput()
    {
        var cases = new (string Name, Vector2 Direction, KeyCode[] Keys)[]
        {
            ("W", Vector2.up, new[] { KeyCode.W }),
            ("A", Vector2.left, new[] { KeyCode.A }),
            ("S", Vector2.down, new[] { KeyCode.S }),
            ("D", Vector2.right, new[] { KeyCode.D }),
            ("W+A", new Vector2(-1, 1), new[] { KeyCode.W, KeyCode.A }),
            ("W+D", new Vector2(1, 1), new[] { KeyCode.W, KeyCode.D }),
            ("S+A", new Vector2(-1, -1), new[] { KeyCode.S, KeyCode.A }),
            ("S+D", new Vector2(1, -1), new[] { KeyCode.S, KeyCode.D }),
            ("No input", Vector2.zero, Array.Empty<KeyCode>()),
            ("W+S", Vector2.zero, new[] { KeyCode.W, KeyCode.S }),
            ("A+D", Vector2.zero, new[] { KeyCode.A, KeyCode.D })
        };

        previousCursorLock = Cursor.lockState;
        previousCursorVisibility = Cursor.visible;
        floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Movement test floor";
        floor.transform.position = Vector3.down * 0.5f;
        floor.transform.localScale = new Vector3(20f, 1f, 20f);

        var step = new WaitForFixedUpdate();
        var failedCases = new List<string>();
        float lowestMean = float.PositiveInfinity;
        float highestMean = 0f;
        float lowestTravelSpeed = float.PositiveInfinity;
        float highestTravelSpeed = 0f;
        foreach (var testCase in cases)
        {
            Rigidbody body = CreatePlayer(testCase.Keys);
            yield return null; // Allow Start and Update to read the keys before warming up.
            for (int i = 0; i < WarmupSteps; i++)
                yield return step;

            Vector2 start = Horizontal(body.position);
            double startTime = Time.fixedTimeAsDouble;
            float speedSum = 0f;
            float minSpeed = float.PositiveInfinity;
            float maxSpeed = 0f;
            for (int i = 0; i < SampleSteps; i++)
            {
                yield return step; // Read the solver result before the next FixedUpdate.
                float speed = Horizontal(body.velocity).magnitude;
                speedSum += speed;
                minSpeed = Mathf.Min(minSpeed, speed);
                maxSpeed = Mathf.Max(maxSpeed, speed);
            }

            double seconds = Time.fixedTimeAsDouble - startTime;
            Vector2 delta = Horizontal(body.position) - start;
            float distance = delta.magnitude;
            float meanSpeed = speedSum / SampleSteps;
            float travelSpeed = (float)(distance / seconds);
            bool moving = testCase.Direction != Vector2.zero;
            float target = moving ? ExpectedSpeed : 0f;
            float velocityError = Mathf.Abs(meanSpeed - target);
            float travelError = Mathf.Abs(travelSpeed - target);
            bool passed;
            if (moving)
            {
                passed = velocityError <= SpeedTolerance && travelError <= SpeedTolerance &&
                    Vector2.Angle(delta, testCase.Direction) <= DirectionToleranceDegrees;
                lowestMean = Mathf.Min(lowestMean, meanSpeed);
                highestMean = Mathf.Max(highestMean, meanSpeed);
                lowestTravelSpeed = Mathf.Min(lowestTravelSpeed, travelSpeed);
                highestTravelSpeed = Mathf.Max(highestTravelSpeed, travelSpeed);
            }
            else
            {
                passed = maxSpeed <= ZeroTolerance && travelSpeed <= ZeroTolerance;
            }

            string status = passed ? "PASS" : "FAIL";
            Debug.Log(FormattableString.Invariant(
                $"DAY02 | {testCase.Name} | {status} | t={seconds:F6} | dx={delta.x:F6} | dz={delta.y:F6} | distance={distance:F6} | rbMean={meanSpeed:F6} | rbMin={minSpeed:F6} | rbMax={maxSpeed:F6} | travelSpeed={travelSpeed:F6} | rbError={velocityError:F6} | travelError={travelError:F6}"));
            if (!passed)
                failedCases.Add(testCase.Name);

            Object.Destroy(player);
            yield return null;
        }

        float meanSpread = highestMean - lowestMean;
        float travelSpread = highestTravelSpeed - lowestTravelSpeed;
        bool directionsAgree = meanSpread <= SpeedTolerance && travelSpread <= SpeedTolerance;
        Debug.Log(FormattableString.Invariant(
            $"DAY02 | directional spread | {(directionsAgree ? "PASS" : "FAIL")} | rbSpread={meanSpread:F6} | travelSpread={travelSpread:F6}"));
        if (!directionsAgree)
            failedCases.Add("directional spread");

        Assert.That(failedCases, Is.Empty, "Failed Day 02 checks: " + string.Join(", ", failedCases));
    }

    [UnityTearDown]
    public IEnumerator CleanUp()
    {
        if (player != null)
            Object.Destroy(player);
        if (floor != null)
            Object.Destroy(floor);
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisibility;
        yield return null;
    }

    private Rigidbody CreatePlayer(KeyCode[] heldKeys)
    {
        player = new GameObject("Movement test player");
        // The capsule clears the flat floor so contact impulses cannot affect the measurement.
        player.transform.position = Vector3.up * 1.05f;
        player.AddComponent<CapsuleCollider>();
        var body = player.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.drag = 0f;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;

        var camera = new GameObject("Movement test camera");
        camera.transform.SetParent(player.transform, false);
        var controller = player.AddComponent<TestCameraMove>();
        controller.HeldKeys = heldKeys;
        controller.playerCamera = camera.transform;
        controller.sensMouse = 0f;
        return body;
    }

    private static Vector2 Horizontal(Vector3 vector)
    {
        return new Vector2(vector.x, vector.z);
    }
}
