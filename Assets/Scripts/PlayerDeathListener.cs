using UnityEngine;

namespace Projectiles
{
    public class PlayerDeathListener : MonoBehaviour
    {
        private Health playerHealth;
        private bool subscribed = false;

        private void Update()
        {
            if (subscribed)
                return;

            PlayerAgent agent = FindObjectOfType<PlayerAgent>();
            if (agent == null)
                return;

            playerHealth = agent.GetComponent<Health>();
            if (playerHealth == null)
                return;

            playerHealth.FatalHitTaken += OnFatalHit;
            subscribed = true;
        }

        private void OnFatalHit(HitData hitData)
        {
            if (string.IsNullOrEmpty(MatchEndInfo.Reason))
            {
                MatchEndInfo.Reason = "YOU ARE DEAD";
            }

            MatchEndInfo.Score = ScoreManager.Instance != null ? ScoreManager.Instance.score : 0;
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.FatalHitTaken -= OnFatalHit;
            }
        }
    }
}