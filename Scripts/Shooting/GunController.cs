using UniRx;
using UnityEngine;
using TopDown.Audio;

namespace TopDown.Shooting
{
    public class GunController : MonoBehaviour
    {
        [Header("Cooldown")]
        [SerializeField] private float cooldown = 0.25f;
        private float cooldownTimer;

        [Header("References")]
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firepoint;
        [SerializeField] private Animator muzzleFlashAnimator;

        [Header("Sound Effects")]
        [SerializeField] private AudioClip shotSound;
        [SerializeField] private AudioClip reloadSound;
        [SerializeField] private AudioClip emptySound;

        [Header("Ammo")]
        [SerializeField] private int initialAmmo;
        [SerializeField] private int clipSize;
        [SerializeField] private int maxAmmo;

        public IntReactiveProperty TotalAmmo { get; private set; } = new IntReactiveProperty(0);
        public IntReactiveProperty CurrentAmmoInClip { get; private set; } = new IntReactiveProperty(0);
        
        private void Awake()
        {
            //Set initial values
            TotalAmmo.Value = initialAmmo;

            if (initialAmmo <= clipSize)
                CurrentAmmoInClip.Value = initialAmmo;
            else
                CurrentAmmoInClip.Value = clipSize;
        }

        private void Update()
        {
            cooldownTimer += Time.deltaTime;
        }

        private void Shoot()
        {
            if (cooldownTimer < cooldown) return;
            if (CurrentAmmoInClip.Value <= 0)
            {
                SoundManager.Instance?.PlaySound(emptySound);
                return;
            }


            GameObject bullet = Instantiate(bulletPrefab, firepoint.position, firepoint.rotation, null);
            bullet.GetComponent<Projectile>().ShootBullet(firepoint);

            muzzleFlashAnimator.SetTrigger("shoot");
            cooldownTimer = 0;
            CurrentAmmoInClip.Value--;
            SoundManager.Instance?.PlaySound(shotSound);
        }
        
        private void Reload()
        {
            //Check if we have enough ammo to reload
            if (TotalAmmo.Value <= 0) return;

            int missingAmmo;
            missingAmmo = clipSize - CurrentAmmoInClip.Value;

            //If we're not missing ammo we don't need a reload
            if (missingAmmo == 0) return;

            int reloadAmmo;

            if (TotalAmmo.Value >= missingAmmo)
                reloadAmmo = missingAmmo;
            else
                reloadAmmo = TotalAmmo.Value;

            CurrentAmmoInClip.Value += reloadAmmo;
            TotalAmmo.Value -= reloadAmmo;
            SoundManager.Instance?.PlaySound(reloadSound);
        }

        public void AddAmmo(int amountToAdd)
        {
            if (TotalAmmo.Value == maxAmmo)
            {
                return;
            }
            
            TotalAmmo.Value += amountToAdd;

            if (TotalAmmo.Value >= maxAmmo)
            {
                TotalAmmo.Value = maxAmmo;
            }
        }

        #region Input
        private void OnShoot()
        {
            Shoot();
        }
        private void OnReload()
        {
            Reload();
        }
        #endregion
    }
}
