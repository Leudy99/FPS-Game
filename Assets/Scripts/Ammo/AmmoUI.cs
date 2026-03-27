using UnityEngine;
using TMPro;

namespace Projectiles
{
    public class AmmoUI : MonoBehaviour
    {
        public TMP_Text ammoText;

        private WeaponMagazine weaponMagazine;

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

            if (ammoText == null || weaponMagazine == null)
                return;

            ammoText.text = "Ammo: " + weaponMagazine.MagazineAmmo + " / " + weaponMagazine.WeaponAmmo;
        }
    }
}