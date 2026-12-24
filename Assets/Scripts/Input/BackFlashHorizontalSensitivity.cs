using UnityEngine;

internal static class BackFlashHorizontalSensitivity
{
    internal const string LegacyKey = "MouseSensitivity";
    internal const string ValueKey = "BackFlashHorizontalSensitivity";
    internal const float Default = 100f;

    // Unity Mouse X units per raw count, fitted from the ordinary-mode physical baseline.
    private const float AxisUnitsPerCount = 0.04999118766f;

    internal static float Read(float previousSensitivity) =>
        PlayerPrefs.GetFloat(ValueKey, previousSensitivity);

    internal static float FromRawCounts(int counts, float sensitivity) =>
        FromLegacyAxis(counts * AxisUnitsPerCount, sensitivity);

    internal static float FromLegacyAxis(float axis, float sensitivity) =>
        axis * (1f / 60f) * sensitivity;
}
