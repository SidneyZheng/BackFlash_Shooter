using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;


public class GameSceneController : MonoBehaviour
{
    [SerializeField] private AudioSource gameplayMusic;
    [SerializeField] private float musicFadeDuration = 0.3f;
    [SerializeField] private TrainingStats trainingStats;

    private bool returningToMenu;

    private void Update()
    {
        if (returningToMenu)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            returningToMenu = true;
            StartCoroutine(FadeMusicAndReturnToMenu());
            return;
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            trainingStats.ResetStats();
        }

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.F2))
        {
            bool wasLocked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = wasLocked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = wasLocked;
        }
#endif
    }

    private IEnumerator FadeMusicAndReturnToMenu()
    {
        if (gameplayMusic != null && gameplayMusic.isPlaying && musicFadeDuration > 0f)
        {
            float startVolume = gameplayMusic.volume;
            float elapsed = 0f;

            while (elapsed < musicFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / musicFadeDuration);
                gameplayMusic.volume = Mathf.Lerp(startVolume, 0f, progress);
                yield return null;
            }
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MainMenu");
    }
}