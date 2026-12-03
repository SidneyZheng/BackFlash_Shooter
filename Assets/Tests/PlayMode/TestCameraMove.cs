using System;
using UnityEngine;

public sealed class TestCameraMove : CameraMove
{
    public KeyCode[] HeldKeys { get; set; } = Array.Empty<KeyCode>();

    protected override bool MouseLookFocused => false;

    protected override bool IsMoveKeyHeld(KeyCode key)
    {
        return Array.IndexOf(HeldKeys, key) >= 0;
    }
}
