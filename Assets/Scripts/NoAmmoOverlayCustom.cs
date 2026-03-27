using TMPro;
using UnityEngine;
using System.Collections;

namespace Projectiles.UI
{
    public class NoAmmoOverlayCustom : MonoBehaviour
    {
        public TMP_Text scoreText;
        public float visibleTime = 2f;

        private void OnEnable()
        {
            int finalScore = ScoreManager.Instance != null
                ? ScoreManager.Instance.score
                : 0;

            if (scoreText != null)
            {
                scoreText.text = "Score final: " + finalScore;
            }

            StartCoroutine(HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(visibleTime);

            RoundResetHelper.ResetAmmo();
            RoundResetHelper.ResetScore();
            RoundResetHelper.ResetAllTargets();

            gameObject.SetActive(false);
        }
    }
}