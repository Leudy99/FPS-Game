using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelVictoryManager : MonoBehaviour
{
    public int totalEnemies = 4;
    public int destroyedEnemies = 0;

    public GameObject victoryPanel;
    public TMP_Text victoryText;
    public TMP_Text scoreText;

    private bool levelCompleted = false;

    public void EnemyDestroyed()
    {
        if (levelCompleted)
            return;

        destroyedEnemies++;

        if (destroyedEnemies >= totalEnemies)
        {
            levelCompleted = true;
            StartCoroutine(ShowVictoryAndLoadNext());
        }
    }

    private IEnumerator ShowVictoryAndLoadNext()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        if (victoryText != null)
            victoryText.text = "YOU WIN!";

        if (scoreText != null && ScoreManager.Instance != null)
            scoreText.text = "Final Score: " + ScoreManager.Instance.score;

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("03_Boss");
    }
}