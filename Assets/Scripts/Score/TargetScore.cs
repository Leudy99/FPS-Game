using UnityEngine;
using Fusion;
using System.Collections;

namespace Projectiles
{
    [RequireComponent(typeof(Health))]
    public class TargetScore : NetworkBehaviour
    {
        public int points = 10;
        public float scoreResetDelay = 1f;

        private Health _health;
        private bool _alreadyScored = false;

        private void Awake()
        {
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.FatalHitTaken += OnFatalHitTaken;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.FatalHitTaken -= OnFatalHitTaken;
            }
        }

        private void OnFatalHitTaken(HitData hitData)
        {
            if (_alreadyScored)
                return;

            _alreadyScored = true;

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(points);
            }

            StartCoroutine(ResetScoredFlag());
        }

        private IEnumerator ResetScoredFlag()
        {
            yield return new WaitForSeconds(scoreResetDelay);
            _alreadyScored = false;
        }
    }
}