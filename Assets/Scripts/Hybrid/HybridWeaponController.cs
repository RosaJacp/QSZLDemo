using UnityEngine;

namespace Game.ECS.Hybrid
{
    // 混合方案武器控制器
    public class HybridWeaponController : MonoBehaviour
    {
        [Header("Weapon Settings")]
        public float fireRate = 600f; // 每分钟发射子弹数
        public float bulletSpeed = 50f;
        public float damage = 25f;
        public int magazineSize = 30;
        public float reloadTime = 2.5f;
        public float range = 100f;
        public bool requireAiming = true; // 是否需要瞄准才能射击
        
        [Header("Visual Settings")]
        public GameObject bulletPrefab;
        public Transform firePoint;
        public ParticleSystem muzzleFlash;
        public AudioClip fireSound;
        public AudioClip reloadSound;
        
        [Header("Camera Settings")]
        public Camera playerCamera;
        public LayerMask hitLayers;
        
        // ECS风格的武器数据
        private WeaponData weapon;
        private WeaponState weaponState;
        
        // 内部状态
        private float nextFireTime;
        private bool isReloading;
        private float reloadStartTime;
        private AudioSource audioSource;
        
        void Start()
        {
            // 获取组件
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
            
            if (firePoint == null)
                firePoint = transform;
            
            if (playerCamera == null)
                playerCamera = Camera.main;
            
            // 初始化武器数据
            weapon = new WeaponData
            {
                fireRate = this.fireRate,
                bulletSpeed = this.bulletSpeed,
                damage = this.damage,
                magazineSize = this.magazineSize,
                reloadTime = this.reloadTime,
                range = this.range,
                bulletPrefab = this.bulletPrefab
            };
            
            // 初始化武器状态
            weaponState = new WeaponState
            {
                currentAmmo = weapon.magazineSize,
                totalAmmo = weapon.magazineSize * 5, // 5个弹匣
                isFiring = false,
                isReloading = false,
                lastFireTime = 0f,
                reloadStartTime = 0f
            };
            
            Debug.Log("Hybrid Weapon Controller initialized!");
        }
        
        void Update()
        {
            // 获取玩家输入
            var playerController = GetComponentInParent<HybridPlayerController>();
            if (playerController == null) return;
            
            var inputData = playerController.GetInputData();
            
            // 获取瞄准系统状态
            var aimingSystem = GetComponentInParent<AdvancedAimingSystem>();
            bool isAiming = aimingSystem != null ? aimingSystem.IsAiming() : false;
            
            // 处理射击 - 只有在瞄准状态下才能射击
            if (inputData.fireInput && !isReloading && weaponState.currentAmmo > 0)
            {
                // 检查是否需要瞄准
                if (!requireAiming || isAiming)
                {
                    TryFire();
                }
                else
                {
                    // 显示提示信息
                    Debug.Log("需要瞄准才能射击！按住鼠标右键瞄准。");
                }
            }
            
            // 处理换弹
            if (inputData.reloadInput && !isReloading && weaponState.currentAmmo < weapon.magazineSize)
            {
                StartReload();
            }
            
            // 更新换弹
            UpdateReload();
            
            // 自动换弹
            if (weaponState.currentAmmo <= 0 && !isReloading && weaponState.totalAmmo > 0)
            {
                StartReload();
            }
        }
        
        private void TryFire()
        {
            if (Time.time < nextFireTime) return;
            
            // 计算射速间隔
            float fireInterval = 60f / weapon.fireRate;
            nextFireTime = Time.time + fireInterval;
            
            // 执行射击
            Fire();
        }
        
        private void Fire()
        {
            // 更新状态
            weaponState.currentAmmo--;
            weaponState.lastFireTime = Time.time;
            weaponState.isFiring = true;
            
            // 播放音效
            if (fireSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(fireSound);
            }
            
            // 播放特效
            if (muzzleFlash != null)
            {
                muzzleFlash.Play();
            }
            
            // 执行弹道计算
            PerformRaycast();
            
            // 不再单独创建视觉效果子弹，因为 FireBulletFromPoint 已经创建了带有 BulletController 的子弹
            
            // Debug.Log($"Weapon fired! Ammo: {weaponState.currentAmmo}/{weapon.magazineSize}");
        }
        
        private void PerformRaycast()
        {
            if (playerCamera == null) return;
            
            // 获取屏幕中心点
            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0);
            
            // 创建射线
            Ray ray = playerCamera.ScreenPointToRay(screenCenter);
            
            // 射线检测
            if (Physics.Raycast(ray, out RaycastHit hit, weapon.range, hitLayers))
            {
                // 处理命中
                ProcessHit(hit);
                
                // 创建命中特效
                CreateHitEffect(hit.point, hit.normal);
            }
            
            // 从FirePoint发射子弹
            FireBulletFromPoint(ray.direction);
        }
        
        private void FireBulletFromPoint(Vector3 direction)
        {
            if (firePoint == null) return;
            
            GameObject bullet;
            
            // 使用对象池获取子弹
            if (BulletPool.Instance != null)
            {
                bullet = BulletPool.Instance.GetBullet();
                if (bullet == null)
                {
                    Debug.LogWarning("Failed to get bullet from pool");
                    return;
                }
                
                // 设置子弹位置和旋转
                bullet.transform.position = firePoint.position;
                bullet.transform.rotation = firePoint.rotation;
            }
            else
            {
                // 如果没有对象池，使用传统方式创建子弹
                if (weapon.bulletPrefab == null) return;
                bullet = Instantiate(weapon.bulletPrefab, firePoint.position, firePoint.rotation);
            }
            
            // 获取子弹控制器
            var bulletController = bullet.GetComponent<BulletController>();
            if (bulletController != null)
            {
                // 设置子弹方向为瞄准方向
                bulletController.SetDirection(direction);
                bulletController.SetBulletProperties(weapon.damage, weapon.bulletSpeed, 3f);
            }
            else
            {
                // 如果没有BulletController，使用简单的Rigidbody
                Rigidbody rb = bullet.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.velocity = direction * weapon.bulletSpeed;
                    Destroy(bullet, 3f);
                }
            }
        }
        
        // 更新武器朝向，使其指向准星方向
        public void UpdateWeaponAim(Vector3 aimDirection)
        {
            if (firePoint != null)
            {
                // 计算武器应该朝向的方向
                // 让武器指向准星方向，确保子弹落在准星上
                if (aimDirection != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(aimDirection);
                    // 直接设置旋转，确保武器完全对齐准星方向
                    firePoint.rotation = targetRotation;
                }
            }
        }
        
        private void ProcessHit(RaycastHit hit)
        {
            // Debug.Log($"Hit {hit.collider.name} for {weapon.damage} damage!");
            
            // 尝试对目标造成伤害
            var damageable = hit.collider.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(weapon.damage);
            }
            
            // 如果击中敌人
            var enemy = hit.collider.GetComponent<BasicEnemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(weapon.damage);
            }
        }
        
        private void CreateBulletVisual()
        {
            if (weapon.bulletPrefab == null || firePoint == null) return;
            
            GameObject bullet = Instantiate(weapon.bulletPrefab, firePoint.position, firePoint.rotation);
            
            // 设置子弹速度
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = firePoint.forward * weapon.bulletSpeed;
            }
            
            // 销毁子弹（延迟）
            Destroy(bullet, 3f);
        }
        
        private void CreateHitEffect(Vector3 position, Vector3 normal)
        {
            // 创建简单的命中特效
            GameObject hitEffect = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hitEffect.transform.position = position;
            hitEffect.transform.localScale = Vector3.one * 0.1f;
            
            Renderer renderer = hitEffect.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.red;
            }
            
            // 销毁特效
            Destroy(hitEffect, 0.5f);
        }
        
        private void StartReload()
        {
            if (isReloading || weaponState.totalAmmo <= 0) return;
            
            isReloading = true;
            reloadStartTime = Time.time;
            weaponState.isReloading = true;
            
            // 播放换弹音效
            if (reloadSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(reloadSound);
            }
            
            // Debug.Log("Started reloading...");
        }
        
        private void UpdateReload()
        {
            if (!isReloading) return;
            
            if (Time.time >= reloadStartTime + weapon.reloadTime)
            {
                // 完成换弹
                int ammoNeeded = weapon.magazineSize - weaponState.currentAmmo;
                int ammoToReload = Mathf.Min(ammoNeeded, weaponState.totalAmmo);
                
                weaponState.currentAmmo += ammoToReload;
                weaponState.totalAmmo -= ammoToReload;
                
                isReloading = false;
                weaponState.isReloading = false;
                
                // Debug.Log($"Reload complete! Current ammo: {weaponState.currentAmmo}/{weapon.magazineSize}");
            }
        }
        
        // 公共方法
        public void AddAmmo(int amount)
        {
            weaponState.totalAmmo += amount;
            // Debug.Log($"Added {amount} ammo, total ammo: {weaponState.totalAmmo}");
        }
        
        public WeaponData GetWeaponData() => weapon;
        public WeaponState GetWeaponState() => weaponState;
        
        // 显示调试信息 - 暂时注释以清理UI
        /*
        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(Screen.width - 250, 10, 240, 120));
            GUILayout.Label("Weapon Status", GUI.skin.box);
            GUILayout.Label($"Ammo: {weaponState.currentAmmo}/{weapon.magazineSize}");
            GUILayout.Label($"Total: {weaponState.totalAmmo}");
            GUILayout.Label($"Fire Rate: {weapon.fireRate} RPM");
            GUILayout.Label($"Damage: {weapon.damage}");
            GUILayout.Label($"Status: {(isReloading ? "Reloading..." : "Ready")}");
            
            // 显示瞄准要求
            var aimingSystem = GetComponentInParent<AdvancedAimingSystem>();
            bool isAiming = aimingSystem != null ? aimingSystem.IsAiming() : false;
            GUILayout.Label($"Can Fire: {(!requireAiming || isAiming)}");
            
            GUILayout.EndArea();
        }
        */
    }
    
    // ECS风格的武器数据结构
    [System.Serializable]
    public struct WeaponData
    {
        public float fireRate;
        public float bulletSpeed;
        public float damage;
        public int magazineSize;
        public float reloadTime;
        public float range;
        public GameObject bulletPrefab;
    }
    
    [System.Serializable]
    public struct WeaponState
    {
        public int currentAmmo;
        public int totalAmmo;
        public bool isFiring;
        public bool isReloading;
        public float lastFireTime;
        public float reloadStartTime;
    }
    
    // 伤害接口
    public interface IDamageable
    {
        void TakeDamage(float damage);
    }
}
