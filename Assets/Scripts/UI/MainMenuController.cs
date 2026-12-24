using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider slider;
    [SerializeField] private Slider flashFlightTimeSlider;
    [SerializeField] private Slider flashFadeTimeSlider;
    [SerializeField] private InputField mouseSensitivityInput;
    [SerializeField] private InputField flashFlightTimeInput;
    [SerializeField] private InputField flashFadeTimeInput;
    [SerializeField] private Dropdown profileDropdown;
    [SerializeField] private Toggle showFpsToggle;
    private float backFlashMinimum;
    private float backFlashMaximum;
    private bool backFlashWholeNumbers;
    private bool useValorant;

    private void Start()
    {
        backFlashMinimum = slider.minValue;
        backFlashMaximum = slider.maxValue;
        backFlashWholeNumbers = slider.wholeNumbers;
        if (profileDropdown != null && !WindowsRawMouse.IsSupported)
            profileDropdown.transform.parent.gameObject.SetActive(false);
        BackToMainMenu();
    }

    private bool isStartingGame;

    public void StartGame()
    {
        if (isStartingGame)
            return;

        isStartingGame = true;
        StartCoroutine(LoadGameAfterClick());
    }

    private IEnumerator LoadGameAfterClick()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        SceneManager.LoadScene("SampleScene");
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        bool showFps = PlayerPrefs.GetInt("ShowFps", 1) == 1;
        showFpsToggle.SetIsOnWithoutNotify(showFps);

        int profileIndex = profileDropdown != null && WindowsRawMouse.IsSupported &&
            PlayerPrefs.GetInt(ValorantSensitivity.ProfileKey) == ValorantSensitivity.ProfileIndex
            ? ValorantSensitivity.ProfileIndex
            : 0;
        if (profileDropdown != null)
            profileDropdown.SetValueWithoutNotify(profileIndex);
        ApplyProfile(profileIndex);

        float savedFlightDuration = PlayerPrefs.GetFloat("FlashFlightDuration", flashFlightTimeSlider.value);
        flashFlightTimeSlider.SetValueWithoutNotify(savedFlightDuration);
        flashFlightTimeInput.SetTextWithoutNotify(flashFlightTimeSlider.value.ToString("0.00"));

        float savedFadeDuration = PlayerPrefs.GetFloat(FlashTrainingController.FadeDurationKey, flashFadeTimeSlider.value);
        flashFadeTimeSlider.SetValueWithoutNotify(savedFadeDuration);
        flashFadeTimeInput.SetTextWithoutNotify(flashFadeTimeSlider.value.ToString("0.00"));
    }

    public void OnProfileChanged(int index)
    {
        if (!WindowsRawMouse.IsSupported)
            return;

        PlayerPrefs.SetInt(ValorantSensitivity.ProfileKey, index);
        ApplyProfile(index);
    }


    public void OnSensitivityChanged(float value)
    {
        if (useValorant)
        {
            value = Mathf.Round(value * 1000f) / 1000f;
            slider.SetValueWithoutNotify(value);
        }

        PlayerPrefs.SetFloat(useValorant ? ValorantSensitivity.ValueKey : BackFlashHorizontalSensitivity.ValueKey, value);
        RefreshSensitivityText();
    }

    public void OnSensitivityInputEnded(string text)
    {
        if (float.TryParse(text, out float number) && !float.IsNaN(number) && !float.IsInfinity(number))
        {
            slider.value = number;
        }
        RefreshSensitivityText();
    }

    private void ApplyProfile(int index)
    {
        useValorant = index == ValorantSensitivity.ProfileIndex;
        float value = useValorant
            ? PlayerPrefs.GetFloat(ValorantSensitivity.ValueKey, ValorantSensitivity.Default)
            : BackFlashHorizontalSensitivity.Read(
                PlayerPrefs.GetFloat(BackFlashHorizontalSensitivity.LegacyKey, BackFlashHorizontalSensitivity.Default));

        // Changing slider limits may fire its event. Keep the other profile's saved value intact.
        var sensitivityChanged = slider.onValueChanged;
        slider.onValueChanged = new Slider.SliderEvent();
        slider.wholeNumbers = !useValorant && backFlashWholeNumbers;
        if (useValorant)
        {
            slider.minValue = ValorantSensitivity.Minimum;
            slider.maxValue = ValorantSensitivity.Maximum;
        }
        else
        {
            slider.maxValue = backFlashMaximum;
            slider.minValue = backFlashMinimum;
        }
        slider.SetValueWithoutNotify(value);
        slider.onValueChanged = sensitivityChanged;
        RefreshSensitivityText();
    }

    private void RefreshSensitivityText()
    {
        mouseSensitivityInput.SetTextWithoutNotify(slider.value.ToString(useValorant ? "0.000" : "0.##"));
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game clicked!");
        Application.Quit();
    }

    public void BackToMainMenu()
    {
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void  OnShowFpsChanged(bool show)
    {
        if (show)
            PlayerPrefs.SetInt("ShowFps", 1);
        else
            PlayerPrefs.SetInt("ShowFps", 0);
    }

    public void OnFlashFlightTimeChanged(float seconds)
    {
        PlayerPrefs.SetFloat("FlashFlightDuration", seconds);
        flashFlightTimeInput.SetTextWithoutNotify(seconds.ToString("0.00"));
    }

    public void OnFlashFadeTimeChanged(float seconds)
    {
        PlayerPrefs.SetFloat(FlashTrainingController.FadeDurationKey, seconds);
        flashFadeTimeInput.SetTextWithoutNotify(seconds.ToString("0.00"));
    }

    public void OnFlashFlightTimeInputEnded(string text)
    {
        if (float.TryParse(text, out float seconds) &&
            !float.IsNaN(seconds) && !float.IsInfinity(seconds))
        {
            flashFlightTimeSlider.SetValueWithoutNotify(seconds);
        }

        OnFlashFlightTimeChanged(flashFlightTimeSlider.value);
    }

    public void OnFlashFadeTimeInputEnded(string text)
    {
        if (float.TryParse(text, out float seconds) &&
            !float.IsNaN(seconds) && !float.IsInfinity(seconds))
        {
            flashFadeTimeSlider.SetValueWithoutNotify(seconds);
        }

        OnFlashFadeTimeChanged(flashFadeTimeSlider.value);
    }
}
