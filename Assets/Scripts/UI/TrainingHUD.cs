using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TrainingHUD : MonoBehaviour
{
    [SerializeField] private TrainingStats trainingStats;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text shotsText;
    [SerializeField] private TMP_Text hitsText;
    [SerializeField] private TMP_Text accuracyText;
    [SerializeField] private TMP_Text dodgeRateText;

    private void OnEnable()
    {
        trainingStats.OnStatsChanged += RefreshHUD;
        RefreshHUD();
    }

    private void OnDisable()
    {
        trainingStats.OnStatsChanged -= RefreshHUD;
    }

    private void RefreshHUD()
    {
        scoreText.text = $"{trainingStats.Score}";
        shotsText.text = $"{trainingStats.TotalShots}";
        hitsText.text = $"{trainingStats.TotalHits}";
        accuracyText.text = $"{trainingStats.Accuracy:F2}%";
        dodgeRateText.text = $"{trainingStats.DodgeRate:F2}%";
    }

}
