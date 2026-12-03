using NUnit.Framework;

public sealed class ValorantSensitivityTests
{
    [Test]
    public void HorizontalDegreesMatchValorantScaleAcrossFrameBoundaries()
    {
        const float sensitivity = 0.350f;
        float oneFrame = ValorantSensitivity.HorizontalDegrees(1000, sensitivity);
        float threeFrames = ValorantSensitivity.HorizontalDegrees(200, sensitivity) +
            ValorantSensitivity.HorizontalDegrees(300, sensitivity) +
            ValorantSensitivity.HorizontalDegrees(500, sensitivity);

        Assert.That(oneFrame, Is.EqualTo(24.486f).Within(0.0001f));
        Assert.That(threeFrames, Is.EqualTo(oneFrame).Within(0.0001f));
        Assert.That(ValorantSensitivity.HorizontalDegrees(-1000, sensitivity),
            Is.EqualTo(-oneFrame).Within(0.0001f));
        Assert.That(ValorantSensitivity.HorizontalDegrees(0, sensitivity), Is.Zero);
    }
}
