public static class ValorantSensitivity
{
    public const string ProfileKey = "MouseSensitivityProfile";
    public const string ValueKey = "ValorantMouseSensitivity";
    public const int ProfileIndex = 1;
    public const float Minimum = 0.001f;
    public const float Maximum = 10f;
    public const float Default = 0.350f;

    private const float DegreesPerCount = 0.06996f;

    public static float HorizontalDegrees(int mouseCounts, float sensitivity)
    {
        return mouseCounts * sensitivity * DegreesPerCount;
    }
}
