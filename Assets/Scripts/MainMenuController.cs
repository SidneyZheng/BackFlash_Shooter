using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider slider;
    [SerializeField] private InputField mouseSensitivityInput;
    private const string BackFlashSensitivityKey = "MouseSensitivity";
    private Dropdown profileDropdown;
    private float backFlashMinimum;
    private float backFlashMaximum;
    private bool backFlashWholeNumbers;
    private bool useValorant;

    private void Start()
    {
        backFlashMinimum = slider.minValue;
        backFlashMaximum = slider.maxValue;
        backFlashWholeNumbers = slider.wholeNumbers;
        if (WindowsRawMouse.IsSupported)
            CreateProfileDropdown();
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

        int profileIndex = profileDropdown != null &&
            PlayerPrefs.GetInt(ValorantSensitivity.ProfileKey) == ValorantSensitivity.ProfileIndex
            ? ValorantSensitivity.ProfileIndex
            : 0;
        if (profileDropdown != null)
            profileDropdown.SetValueWithoutNotify(profileIndex);
        ApplyProfile(profileIndex);
    }

    public void OnSensitivityChanged(float value)
    {
        if (useValorant)
        {
            value = Mathf.Round(value * 1000f) / 1000f;
            slider.SetValueWithoutNotify(value);
        }

        PlayerPrefs.SetFloat(useValorant ? ValorantSensitivity.ValueKey : BackFlashSensitivityKey, value);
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
            : PlayerPrefs.GetFloat(BackFlashSensitivityKey, 100f);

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

    private void CreateProfileDropdown()
    {
        var sensitivityRow = (RectTransform)slider.transform.parent;
        GameObject rowObject = new GameObject("GameProfileRow", typeof(RectTransform));
        var row = (RectTransform)rowObject.transform;
        row.SetParent(settingsPanel.transform, false);
        row.anchorMin = row.anchorMax = new Vector2(0.5f, 0.5f);
        row.anchoredPosition = sensitivityRow.anchoredPosition + Vector2.up * 85f;
        row.sizeDelta = new Vector2(sensitivityRow.rect.width, 50f);
        row.SetAsLastSibling();

        Font font = mouseSensitivityInput.textComponent.font;
        var label = new GameObject("GameProfileLabel", typeof(Text)).GetComponent<Text>();
        label.rectTransform.SetParent(row, false);
        label.rectTransform.anchorMin = new Vector2(0f, 0f);
        label.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        label.font = font;
        label.fontSize = 28;
        label.alignment = TextAnchor.MiddleCenter;
        label.text = "Game Profile";
        label.raycastTarget = false;

        GameObject dropdownObject = DefaultControls.CreateDropdown(new DefaultControls.Resources());
        dropdownObject.name = "GameProfileDropdown";
        profileDropdown = dropdownObject.GetComponent<Dropdown>();
        var dropdownRect = (RectTransform)dropdownObject.transform;
        dropdownRect.SetParent(row, false);
        dropdownRect.anchorMin = new Vector2(0.5f, 0f);
        dropdownRect.anchorMax = Vector2.one;
        dropdownRect.offsetMin = new Vector2(12f, 4f);
        dropdownRect.offsetMax = new Vector2(-14f, -4f);
        profileDropdown.captionText.font = profileDropdown.itemText.font = font;
        profileDropdown.captionText.fontSize = 22;
        profileDropdown.itemText.fontSize = 18;
        dropdownObject.GetComponent<Image>().color = new Color32(55, 58, 61, 255);
        profileDropdown.captionText.color = Color.white;
        StyleProfileOptions();
        var arrow = dropdownObject.transform.Find("Arrow");
        arrow.GetComponent<Image>().enabled = false;
        var arrowText = new GameObject("Expand", typeof(Text)).GetComponent<Text>();
        arrowText.rectTransform.SetParent(arrow, false);
        arrowText.font = font;
        arrowText.fontSize = 20;
        arrowText.alignment = TextAnchor.MiddleCenter;
        arrowText.text = "▼";
        arrowText.raycastTarget = false;
        profileDropdown.ClearOptions();
        profileDropdown.AddOptions(new System.Collections.Generic.List<string>
        {
            "BackFlash Shooter", "VALORANT (Horizontal)"
        });
        profileDropdown.onValueChanged.AddListener(index =>
        {
            PlayerPrefs.SetInt(ValorantSensitivity.ProfileKey, index);
            ApplyProfile(index);
        });
    }

    private void StyleProfileOptions()
    {
        Text itemText = profileDropdown.itemText;
        var item = (RectTransform)itemText.transform.parent;
        var content = (RectTransform)item.parent;
        item.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 30f);
        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 38f);
        itemText.color = Color.white;
        itemText.verticalOverflow = VerticalWrapMode.Overflow;

        var toggle = item.GetComponent<Toggle>();
        toggle.targetGraphic.color = new Color32(55, 58, 61, 255);
        var colors = toggle.colors;
        colors.normalColor = new Color32(220, 220, 220, 255);
        colors.highlightedColor = Color.white;
        colors.selectedColor = Color.white;
        toggle.colors = colors;
        toggle.graphic.rectTransform.sizeDelta = new Vector2(6f, 6f);
        profileDropdown.template.GetComponent<Image>().color = new Color32(40, 43, 46, 255);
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
