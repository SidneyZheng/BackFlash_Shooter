#if UNITY_EDITOR_WIN
using System;
using System.Collections;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class HorizontalMouseReplayTests
{
    private const string PriorSensitivityKey = "MouseSensitivity";
    private const string NativeHorizontalKey = "BackFlashHorizontalSensitivity";
    private const float NativeHorizontalSetting = 33.58671955f;
    private const float ValorantSetting = 0.400f;
    private const double EqualDegreesPerCount = 0.027984;
    private const float VerticalDegreesPerCount = 0.0833186461f;
    private const float Tolerance = 0.002f;
    private const BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.NonPublic;
    private const int ChannelCountsOffset = 0;
    private const int ChannelStateOffset = 4;
    private const int ChannelVerticalCountsOffset = 8;
    private const int ChannelStopRequested = 2;

    private static readonly Type Backend = typeof(CameraMove).Assembly.GetType("WindowsRawMouse", true);
    private static readonly FieldInfo SharedChannel = Backend.GetField("input", BindingFlags.Static | BindingFlags.NonPublic);
    private static readonly FieldInfo UsingRaw = typeof(CameraMove).GetField("usingRawMouse", InstanceFields);
    private static readonly FieldInfo Received = typeof(CameraMove).GetField("receivedRawMouseX", InstanceFields);
    private static readonly FieldInfo Applied = typeof(CameraMove).GetField("appliedRawMouseX", InstanceFields);
    private static readonly FieldInfo ReceivedY = typeof(CameraMove).GetField("receivedRawMouseY", InstanceFields);
    private static readonly FieldInfo AppliedY = typeof(CameraMove).GetField("appliedRawMouseY", InstanceFields);

    private GameObject player;
    private HorizontalReplayCameraMove controller;
    private Rigidbody body;
    private MemoryMappedViewAccessor channel;
    private int published;
    private int publishedY;
    private float captureDeltaTimeWas, timeScaleWas, fixedDeltaTimeWas;
    private CursorLockMode lockWas;
    private bool visibleWas;
    private Action restorePrefs;

    [SetUp]
    public void RememberEnvironment()
    {
        bool hadProfile = PlayerPrefs.HasKey(ValorantSensitivity.ProfileKey);
        int oldProfile = PlayerPrefs.GetInt(ValorantSensitivity.ProfileKey);
        restorePrefs = () =>
        {
            if (hadProfile)
                PlayerPrefs.SetInt(ValorantSensitivity.ProfileKey, oldProfile);
            else
                PlayerPrefs.DeleteKey(ValorantSensitivity.ProfileKey);
        };
        restorePrefs += RememberFloat(PriorSensitivityKey);
        restorePrefs += RememberFloat(NativeHorizontalKey);
        restorePrefs += RememberFloat(ValorantSensitivity.ValueKey);
        PlayerPrefs.SetFloat(PriorSensitivityKey, 100f);
        PlayerPrefs.SetFloat(NativeHorizontalKey, NativeHorizontalSetting);
        PlayerPrefs.SetFloat(ValorantSensitivity.ValueKey, ValorantSetting);

        captureDeltaTimeWas = Time.captureDeltaTime;
        timeScaleWas = Time.timeScale;
        fixedDeltaTimeWas = Time.fixedDeltaTime;
        lockWas = Cursor.lockState;
        visibleWas = Cursor.visible;
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }

    [UnityTearDown]
    public IEnumerator RestoreEnvironment()
    {
        EndPlayer();
        Scene menu = SceneManager.GetSceneByName("MainMenu");
        if (menu.isLoaded)
            yield return SceneManager.UnloadSceneAsync(menu);

        restorePrefs?.Invoke();
        Time.captureDeltaTime = captureDeltaTimeWas;
        Time.timeScale = timeScaleWas;
        Time.fixedDeltaTime = fixedDeltaTimeWas;
        Cursor.lockState = lockWas;
        Cursor.visible = visibleWas;
    }

    [UnityTest]
    public IEnumerator EquivalentProfilesAt60UpdatesPerSimulatedSecond() => CheckProfiles(60);

    [UnityTest]
    public IEnumerator EquivalentProfilesAt144UpdatesPerSimulatedSecond() => CheckProfiles(144);

    [UnityTest]
    public IEnumerator EquivalentProfilesAt240UpdatesPerSimulatedSecond() => CheckProfiles(240);

    [UnityTest]
    public IEnumerator VerticalCountsRetainDirectionAndClampAtBothLimits()
    {
        Time.captureFramerate = 60;
        foreach (bool valorant in new[] { false, true })
        {
            yield return StartPlayer(valorant);
            Queue(0, 240);
            yield return null;
            CheckPitch(240 * VerticalDegreesPerCount);
            Assert.That(controller.playerCamera.forward.y, Is.Negative, "Moving the mouse down must look down.");

            Queue(0, -480);
            yield return null;
            CheckPitch(-240 * VerticalDegreesPerCount);
            Assert.That(controller.playerCamera.forward.y, Is.Positive, "Moving the mouse up must look up.");

            Queue(0, 4000);
            yield return null;
            CheckPitch(90f);
            Queue(0, -60);
            yield return null;
            CheckPitch(90f - 60 * VerticalDegreesPerCount);

            Queue(0, -4000);
            yield return null;
            CheckPitch(-90f);
            Queue(0, 120);
            yield return null;
            CheckPitch(-90f + 120 * VerticalDegreesPerCount);

            CheckVerticalTotals(-180, -180);
            CheckRawTotals(0, 0);
            CheckYaw(0);
            yield return CheckBodyAndIdle();
            CheckPitch(-90f + 120 * VerticalDegreesPerCount);
            TestContext.Out.WriteLine($"VERTICAL_CLAMP PASS | {ProfileName(valorant)} up/down and both pitch limits");
            EndPlayer();
            yield return null;
        }
    }

    [UnityTest]
    public IEnumerator SimultaneousYawPitchAndDiagonalMovementStayIndependent()
    {
        Time.captureFramerate = 60;
        foreach (bool valorant in new[] { false, true })
        {
            yield return StartPlayer(valorant);
            controller.HeldKeys = new[] { KeyCode.W, KeyCode.D };
            body.velocity = Vector3.up * 1.25f;
            Queue(144, 600);
            yield return null;
            CheckYaw(144);
            CheckPitch(600 * VerticalDegreesPerCount);
            CheckRawTotals(144, 144);
            CheckVerticalTotals(600, 600);
            yield return CheckBodyAndIdle();

            Quaternion expectedFacing = Quaternion.Euler(0f, (float)(144 * EqualDegreesPerCount), 0f);
            Vector3 expectedVelocity = expectedFacing * new Vector3(1f, 0f, 1f).normalized * 3f +
                Vector3.up * 1.25f;
            Assert.That(Vector3.Distance(body.velocity, expectedVelocity), Is.LessThan(0.001f));
            Assert.That(body.rotation * Vector3.up, Is.EqualTo(Vector3.up), "Pitch must not tilt the player body.");
            CheckPitch(600 * VerticalDegreesPerCount);
            TestContext.Out.WriteLine(FormattableString.Invariant(
                $"MOUSE_AXES_MOVEMENT PASS | {ProfileName(valorant)} yaw={controller.yRotation:F6} pitch={controller.xRotation:F6} speedXZ=3 preservedY={body.velocity.y:F2}"));
            EndPlayer();
            yield return null;
        }
    }

    [UnityTest]
    public IEnumerator BothProfilesDiscardInactiveAndFirstRestoredSamples()
    {
        Time.captureFramerate = 60;

        foreach (bool valorant in new[] { false, true })
        {
            yield return StartPlayer(valorant);
            Queue(120, 120);
            yield return null;
            CheckRawTotals(120, 120);
            CheckYaw(120);
            CheckPitch(120 * VerticalDegreesPerCount);

            controller.Focused = false;
            Queue(-53, -61);
            yield return null;
            CheckRawTotals(67, 120);
            CheckYaw(120);
            CheckPitch(120 * VerticalDegreesPerCount);

            controller.Focused = true;
            controller.CursorLocked = false;
            Queue(71, 44);
            yield return null;
            CheckRawTotals(138, 120);
            CheckYaw(120);
            CheckPitch(120 * VerticalDegreesPerCount);

            controller.CursorLocked = true;
            Queue(34, 19);
            yield return null;
            CheckRawTotals(172, 120);
            CheckYaw(120);
            CheckPitch(120 * VerticalDegreesPerCount);

            Queue(-40, -30);
            yield return null;
            CheckRawTotals(132, 80);
            CheckYaw(80);
            CheckPitch(90 * VerticalDegreesPerCount);

            // Focus may change while Unity is between Updates. The callback marks the next drain.
            controller.SendMessage("OnApplicationFocus", false);
            controller.SendMessage("OnApplicationFocus", true);
            Queue(63, 55);
            yield return null;
            CheckRawTotals(195, 80);
            CheckYaw(80);
            CheckPitch(90 * VerticalDegreesPerCount);

            Queue(20, 20);
            yield return null;
            CheckRawTotals(215, 100);
            CheckYaw(100);
            CheckPitch(110 * VerticalDegreesPerCount);
            yield return CheckBodyAndIdle();
            CheckRawTotals(215, 100);
            CheckVerticalTotals(167, 110);
            Assert.That(controller.LegacyReads, Is.Zero);
            Assert.That(controller.LegacyVerticalReads, Is.Zero);
            TestContext.Out.WriteLine($"HORIZONTAL_FOCUS PASS | {ProfileName(valorant)} received=215 applied=100");
            EndPlayer();
            yield return null;
        }
    }

    [UnityTest]
    public IEnumerator BothProfilesFallBackOnNextFrameAndStillRespectFocus()
    {
        Time.captureFramerate = 60;

        foreach (bool valorant in new[] { false, true })
        {
            yield return StartPlayer(valorant);
            Queue(120, -120);
            yield return null;
            CheckRawTotals(120, 120);
            float yawBeforeFailure = controller.yRotation;
            float pitchBeforeFailure = controller.xRotation;

            controller.LegacyAxis = 0.5f;
            controller.LegacyVerticalAxis = 0.75f;
            Queue(800, 400);
            LogAssert.Expect(LogType.Warning, "Raw mouse receiver stopped. Using the BackFlash Shooter mouse axes.");
            channel.Write(ChannelStateOffset, ChannelStopRequested);
            yield return null;
            Assert.That((bool)UsingRaw.GetValue(controller), Is.False);
            Assert.That(controller.LegacyReads, Is.Zero);
            Assert.That(controller.LegacyVerticalReads, Is.Zero);
            Assert.That(controller.yRotation, Is.EqualTo(yawBeforeFailure));
            CheckPitch(pitchBeforeFailure);
            CheckRawTotals(120, 120);

            yield return null;
            float expected = yawBeforeFailure + 0.5f / 60f * NativeHorizontalSetting;
            float expectedPitch = pitchBeforeFailure - 0.75f / 60f * 100f;
            Assert.That(controller.LegacyReads, Is.EqualTo(1));
            Assert.That(controller.yRotation, Is.EqualTo(expected).Within(Tolerance));
            CheckPitch(expectedPitch);

            controller.Focused = false;
            controller.LegacyAxis = 1f;
            controller.LegacyVerticalAxis = 1f;
            yield return null;
            Assert.That(controller.LegacyReads, Is.EqualTo(1));
            Assert.That(controller.yRotation, Is.EqualTo(expected).Within(Tolerance));
            CheckPitch(expectedPitch);

            controller.Focused = true;
            yield return null;
            Assert.That(controller.LegacyReads, Is.EqualTo(1), "The first restored frame is discarded.");
            Assert.That(controller.yRotation, Is.EqualTo(expected).Within(Tolerance));
            Assert.That(controller.LegacyVerticalReads, Is.EqualTo(1));
            CheckPitch(expectedPitch);
            controller.LegacyAxis = -0.25f;
            controller.LegacyVerticalAxis = -0.125f;
            yield return null;
            Assert.That(controller.LegacyReads, Is.EqualTo(2));
            Assert.That(controller.yRotation, Is.EqualTo(expected - 0.25f / 60f * NativeHorizontalSetting)
                .Within(Tolerance));
            CheckPitch(expectedPitch + 0.125f / 60f * 100f);
            yield return CheckBodyAndIdle();
            CheckRawTotals(120, 120);
            CheckVerticalTotals(-120, -120);
            TestContext.Out.WriteLine($"HORIZONTAL_FALLBACK PASS | {ProfileName(valorant)} transition batch discarded, legacy resumes and respects focus");
            EndPlayer();
            yield return null;
        }
    }

    [UnityTest]
    public IEnumerator OldPreferencesSeedHorizontalAndMenuKeepsVerticalUnchanged()
    {
        // An existing user may have a customized value rather than the default of 100.
        PlayerPrefs.SetFloat(PriorSensitivityKey, 75f);
        PlayerPrefs.DeleteKey(NativeHorizontalKey);
        PlayerPrefs.SetInt(ValorantSensitivity.ProfileKey, 0);
        yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
        yield return null;
        Scene menu = SceneManager.GetSceneByName("MainMenu");
        var roots = menu.GetRootGameObjects();
        var controllerMenu = roots.SelectMany(root => root.GetComponentsInChildren<MainMenuController>(true)).Single();
        controllerMenu.OpenSettings();
        var slider = roots.SelectMany(root => root.GetComponentsInChildren<Slider>(true)).Single();
        var profile = roots.SelectMany(root => root.GetComponentsInChildren<Dropdown>(true)).Single();
        Assert.That(slider.value, Is.EqualTo(75f));
        Assert.That(PlayerPrefs.HasKey(NativeHorizontalKey), Is.False);

        slider.value = 33.59f;
        Assert.That(PlayerPrefs.GetFloat(NativeHorizontalKey), Is.EqualTo(33.59f));
        Assert.That(PlayerPrefs.GetFloat(PriorSensitivityKey), Is.EqualTo(75f));
        profile.value = ValorantSensitivity.ProfileIndex;
        slider.value = 0.4516f;
        Assert.That(PlayerPrefs.GetFloat(ValorantSensitivity.ValueKey), Is.EqualTo(0.452f).Within(0.000001f));
        profile.value = 0;
        Assert.That(slider.value, Is.EqualTo(33.59f));
        yield return SceneManager.UnloadSceneAsync(menu);

        PlayerPrefs.DeleteKey(NativeHorizontalKey);
        yield return StartPlayer(false, previousSensitivity: 75f);
        Queue(1200);
        yield return null;
        CheckRawTotals(1200, 1200);
        Assert.That(controller.yRotation, Is.EqualTo(74.98678149).Within(Tolerance));
        yield return CheckBodyAndIdle();
        TestContext.Out.WriteLine("HORIZONTAL_PREFS PASS | old value 75 seeds yaw; menu updates the horizontal key without changing vertical");
    }

    private IEnumerator CheckProfiles(int fps)
    {
        Time.captureFramerate = fps;
        float nativeYaw = 0f;
        foreach (bool valorant in new[] { false, true })
        {
            yield return StartPlayer(valorant);
            int initialFrame = Time.frameCount;
            double initialTime = Time.timeAsDouble;
            int sum = 0;
            int verticalSum = 0;
            int third = fps / 3;

            for (int i = 0; i < fps; i++)
            {
                int delta = i < third ? Partition(7200, i, third) :
                    i < 2 * third ? 0 : Partition(-768, i - 2 * third, fps - 2 * third);
                int vertical = i < third ? Partition(600, i, third) :
                    i < 2 * third ? 0 : Partition(-200, i - 2 * third, fps - 2 * third);
                if (delta != 0 || vertical != 0)
                {
                    Queue(delta / 2, vertical / 2);
                    Queue(delta - delta / 2, vertical - vertical / 2);
                }
                sum += delta;
                verticalSum += vertical;
                yield return null;
                Assert.That(Time.frameCount - initialFrame, Is.EqualTo(i + 1));
                Assert.That(Time.deltaTime, Is.EqualTo(1f / fps).Within(0.00001f));
                CheckRawTotals(sum, sum);
                CheckVerticalTotals(verticalSum, verticalSum);
                CheckYaw(sum);
                CheckPitch(verticalSum * VerticalDegreesPerCount);
            }

            Assert.That(sum, Is.EqualTo(6432));
            Assert.That(verticalSum, Is.EqualTo(400));
            Assert.That(Time.timeAsDouble - initialTime, Is.EqualTo(1.0).Within(0.00005));
            Assert.That(controller.LegacyReads, Is.Zero);
            Assert.That(controller.LegacyVerticalReads, Is.Zero);
            yield return CheckBodyAndIdle();
            CheckRawTotals(6432, 6432);
            CheckVerticalTotals(400, 400);
            CheckPitch(400 * VerticalDegreesPerCount);

            if (valorant)
                Assert.That(controller.yRotation, Is.EqualTo(nativeYaw).Within(Tolerance));
            else
                nativeYaw = controller.yRotation;

            TestContext.Out.WriteLine(FormattableString.Invariant(
                $"MOUSE_REPLAY PASS | fps={fps} profile={ProfileName(valorant)} rawX={sum} rawY={verticalSum} yaw={controller.yRotation:F6} pitch={controller.xRotation:F6} bodyYaw={body.rotation.eulerAngles.y:F6}"));
            EndPlayer();
            yield return null;
        }
    }

    private IEnumerator StartPlayer(bool valorant, float previousSensitivity = 100f)
    {
        PlayerPrefs.SetInt(ValorantSensitivity.ProfileKey, valorant ? ValorantSensitivity.ProfileIndex : 0);
        player = new GameObject("Horizontal replay player");
        player.SetActive(false);
        body = player.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        var view = new GameObject("Camera pivot");
        view.transform.SetParent(player.transform, false);
        controller = player.AddComponent<HorizontalReplayCameraMove>();
        controller.playerCamera = view.transform;
        player.SetActive(true);
        yield return null;
        yield return null;

        Assert.That((bool)UsingRaw.GetValue(controller), Is.True, "Both profiles start the real Windows receiver.");
        Assert.That(controller.sensMouse, Is.EqualTo(previousSensitivity));
        channel = (MemoryMappedViewAccessor)SharedChannel.GetValue(null);
        Assert.That(channel, Is.Not.Null);
        published = channel.ReadInt32(ChannelCountsOffset);
        publishedY = channel.ReadInt32(ChannelVerticalCountsOffset);
        CheckRawTotals(0, 0);
        CheckVerticalTotals(0, 0);
        CheckYaw(0);
        CheckPitch(0);
    }

    private static Action RememberFloat(string key)
    {
        bool existed = PlayerPrefs.HasKey(key);
        float value = PlayerPrefs.GetFloat(key);
        return () =>
        {
            if (existed)
                PlayerPrefs.SetFloat(key, value);
            else
                PlayerPrefs.DeleteKey(key);
        };
    }

    private void Queue(int horizontal, int vertical = 0)
    {
        published = unchecked(published + horizontal);
        publishedY = unchecked(publishedY + vertical);
        channel.Write(ChannelCountsOffset, published);
        channel.Write(ChannelVerticalCountsOffset, publishedY);
    }

    private void CheckYaw(int counts) =>
        Assert.That(controller.yRotation, Is.EqualTo(counts * EqualDegreesPerCount).Within(Tolerance));

    private void CheckRawTotals(long received, long applied)
    {
        Assert.That((long)Received.GetValue(controller), Is.EqualTo(received));
        Assert.That((long)Applied.GetValue(controller), Is.EqualTo(applied));
    }

    private void CheckVerticalTotals(long received, long applied)
    {
        Assert.That((long)ReceivedY.GetValue(controller), Is.EqualTo(received));
        Assert.That((long)AppliedY.GetValue(controller), Is.EqualTo(applied));
    }

    private void CheckPitch(float expected)
    {
        Assert.That(controller.xRotation, Is.EqualTo(expected).Within(Tolerance));
        float cameraPitch = controller.playerCamera.localEulerAngles.x;
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(cameraPitch, expected)), Is.LessThan(Tolerance));
    }

    private IEnumerator CheckBodyAndIdle()
    {
        float target = controller.yRotation;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        yield return null;
        Assert.That(controller.yRotation, Is.EqualTo(target), "An empty read cannot turn the player again.");
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(body.rotation.eulerAngles.y, target)), Is.LessThan(Tolerance));
    }

    private void EndPlayer()
    {
        if (player == null)
            return;

        player.SetActive(false);
        UnityEngine.Object.Destroy(player);
        player = null;
        channel = null;
    }

    private static string ProfileName(bool valorant) => valorant ? "VALORANT" : "BackFlash";

    private static int Partition(int count, int index, int length) =>
        count * (index + 1) / length - count * index / length;
}
#endif
