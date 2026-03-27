using TMPro;
using UnityEngine;
using System.Collections;

namespace Projectiles.UI
{
    public class DeathOverlayCustom : MonoBehaviour
    {
        public TMP_Text scoreText;
        public float visibleTime = 2f;

        private void OnEnable()
        {
            if (scoreText != null)
            {
                int finalScore = ScoreManager.Instance != null
                    ? ScoreManager.Instance.score
                    : 0;

                scoreText.text = "Score final: " + finalScore;
            }

            StartCoroutine(ResetAfterDelay());
        }

        private IEnumerator ResetAfterDelay()
        {
            yield return new WaitForSeconds(visibleTime);

            RoundResetHelper.ResetScore();
            RoundResetHelper.ResetAllTargets();
        }
    }
}