#if UNITY_EDITOR_WIN
using System;
using UnityEngine;

public sealed class HorizontalReplayCameraMove : CameraMove
{
    public bool Focused { get; set; } = true;
    public bool CursorLocked { get; set; } = true;
    public float LegacyAxis { get; set; }
    public int LegacyReads { get; private set; }
    public float LegacyVerticalAxis { get; set; }
    public int LegacyVerticalReads { get; private set; }
    public KeyCode[] HeldKeys { get; set; } = Array.Empty<KeyCode>();

    protected override bool MouseLookFocused => Focused;
    protected override bool MouseLookCursorLocked => CursorLocked;

    protected override float ReadLegacyHorizontalAxis()
    {
        LegacyReads++;
        float axis = LegacyAxis;
        LegacyAxis = 0f;
        return axis;
    }

    protected override float ReadLegacyVerticalAxis()
    {
        LegacyVerticalReads++;
        float axis = LegacyVerticalAxis;
        LegacyVerticalAxis = 0f;
        return axis;
    }

    protected override bool IsMoveKeyHeld(KeyCode key) => Array.IndexOf(HeldKeys, key) >= 0;
}
#endif
