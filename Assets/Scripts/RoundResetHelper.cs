using UnityEngine;

namespace Projectiles
{
    public static class RoundResetHelper
    {
        public static void ResetAllTargets()
        {
            DummyTarget[] allTargets = Object.FindObjectsOfType<DummyTarget>(true);

            foreach (DummyTarget target in allTargets)
            {
                if (target == null)
                    continue;

                target.gameObject.SetActive(true);

                Health health = target.GetComponent<Health>();
                if (health != null)
                {
                    health.ResetHealth();
                }
            }
        }

        public static void ResetScore()
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.score = 0;
                ScoreManager.Instance.UpdateScoreUI();
            }
        }

        public static void ResetAmmo()
        {
            WeaponMagazine[] magazines = Object.FindObjectsOfType<WeaponMagazine>(true);

            foreach (WeaponMagazine mag in magazines)
            {
                if (mag != null && mag.gameObject.name.Contains("PrimaryAction"))
                {
                    mag.ResetAmmo();
                }
            }
        }
    }
}