using UnityEngine;

namespace Projectiles
{
    public class GameOverByAmmo : MonoBehaviour
    {
        public GameObject noAmmoOverlay;

        private WeaponMagazine weaponMagazine;
        private bool finished = false;

        private void Update()
        {
            if (weaponMagazine == null)
            {
                WeaponMagazine[] magazines = FindObjectsOfType<WeaponMagazine>();

                foreach (WeaponMagazine mag in magazines)
                {
                    if (mag.gameObject.name.Contains("PrimaryAction"))
                    {
                        weaponMagazine = mag;
                        break;
                    }
                }
            }

            if (weaponMagazine == null)
                return;

            // Si el arma volvió a tener munición, rearmamos el checker
            if (finished && (weaponMagazine.MagazineAmmo > 0 || weaponMagazine.WeaponAmmo > 0))
            {
                finished = false;
            }

            if (finished)
                return;

            if (weaponMagazine.MagazineAmmo <= 0 &&
                weaponMagazine.WeaponAmmo <= 0 &&
                weaponMagazine.IsReloading == false)
            {
                finished = true;

                if (noAmmoOverlay != null)
                {
                    noAmmoOverlay.SetActive(true);
                }
            }
        }
    }
}