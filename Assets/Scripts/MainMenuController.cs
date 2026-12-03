using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider slider;
    [SerializeField] private InputField mouseSensitivityInput;
    [SerializeField] private Dropdown profileDropdown;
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

    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);

        int profileIndex = profileDropdown != null && WindowsRawMouse.IsSupported &&
            PlayerPrefs.GetInt(ValorantSensitivity.ProfileKey) == ValorantSensitivity.ProfileIndex
            ? ValorantSensitivity.ProfileIndex
            : 0;
        if (profileDropdown != null)
            profileDropdown.SetValueWithoutNotify(profileIndex);
        ApplyProfile(profileIndex);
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
}
