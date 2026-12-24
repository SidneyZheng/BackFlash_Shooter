using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FpsDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;

    int frames = 0;
    float elapsed = 0f;

    // Start is called before the first frame update
    void Start()
    {
        bool showFps = PlayerPrefs.GetInt("ShowFps", 1) == 1;
        gameObject.SetActive(showFps);
    }

    // Update is called once per frame
    void Update()
    {
        frames += 1;
        elapsed += Time.unscaledDeltaTime;
        if (elapsed >= 0.5f)
        {
            fpsText.text = "FPS:" + Mathf.RoundToInt(frames / elapsed);
            frames = 0;
            elapsed = 0;
        }

    }
}
