using UnityEngine;

namespace Game.ECS.Hybrid
{
    // 子弹控制器 - 处理子弹飞行和伤害检测
    public class BulletController : MonoBehaviour
    {
        [Header("子弹设置")]
        public float bulletSpeed = 50f;
        public float bulletDamage = 25f;
        public float bulletLifetime = 3f;
        public LayerMask enemyLayer;
        public LayerMask environmentLayer;
        
        [Header("视觉效果")]
        public GameObject hitEffectPrefab;
        public GameObject trailEffectPrefab;
        public TrailRenderer trailRenderer;
        
        [Header("音效设置")]
        public AudioClip hitSound;
        public AudioClip ricochetSound;
        
        // 内部状态
        private Vector3 bulletDirection;
        private float timer;
        private bool hasHit;
        private DamageSystem damageSystem;
        private GameObject owner;
        private BulletPool bulletPool;
        
        void Start()
        {
            InitializeBullet();
        }
        
        void Update()
        {
            UpdateBulletMovement();
            UpdateLifetime();
        }
        
        private void InitializeBullet()
        {
            // 获取子弹方向
            bulletDirection = transform.forward;
            
            // 查找伤害系统
            damageSystem = Object.FindObjectOfType<DamageSystem>();
            
            // 创建轨迹效果
            if (trailEffectPrefab != null)
            {
                GameObject trail = Instantiate(trailEffectPrefab, transform.position, transform.rotation);
                trail.transform.SetParent(transform);
                
                trailRenderer = trail.GetComponent<TrailRenderer>();
                if (trailRenderer != null)
                {
                    trailRenderer.material = new Material(trailRenderer.material);
                }
            }
            
            // 设置子弹大小
            transform.localScale = Vector3.one * 0.1f;
            
            Debug.Log($"Bullet initialized with damage: {bulletDamage}");
        }
        
        private void UpdateBulletMovement()
        {
            if (hasHit) return;
            
            // 移动子弹
            transform.position += bulletDirection * bulletSpeed * Time.deltaTime;
            
            // 射线检测碰撞
            CheckBulletCollision();
        }
        
        private void UpdateLifetime()
        {
            timer += Time.deltaTime;
            
            if (timer >= bulletLifetime)
            {
                DestroyBullet();
            }
        }
        
        private void CheckBulletCollision()
        {
            // 射线检测
            RaycastHit hit;
            float rayDistance = bulletSpeed * Time.deltaTime;
            
            if (Physics.Raycast(transform.position, bulletDirection, out hit, rayDistance))
            {
                // 检测击中的对象
                HandleBulletHit(hit);
            }
        }
        
        private void HandleBulletHit(RaycastHit hit)
        {
            hasHit = true;
            
            // 检测击中的对象类型
            GameObject hitObject = hit.collider.gameObject;
            
            // 检测敌人
            if (IsEnemy(hitObject))
            {
                HandleEnemyHit(hitObject, hit.point, hit.normal);
            }
            // 检测环境
            else if (IsEnvironment(hitObject))
            {
                HandleEnvironmentHit(hit.point, hit.normal);
            }
            // 检测玩家（防止友军伤害）
            else if (IsPlayer(hitObject))
            {
                // 忽略玩家击中
                return;
            }
            
            // 创建击中效果
            CreateHitEffect(hit.point, hit.normal);
            
            // 播放音效
            PlayHitSound(hitObject);
            
            // 销毁子弹
            DestroyBullet();
        }
        
        private bool IsEnemy(GameObject obj)
        {
            return obj.CompareTag("Enemy");
        }
        
        private bool IsEnvironment(GameObject obj)
        {
            return ((1 << obj.layer) & environmentLayer) != 0;
        }
        
        private bool IsPlayer(GameObject obj)
        {
            return obj.CompareTag("Player");
        }
        
        private void HandleEnemyHit(GameObject enemy, Vector3 hitPosition, Vector3 hitNormal)
        {
            // 直接调用敌人的 TakeDamage 方法
            BasicEnemy basicEnemy = enemy.GetComponent<BasicEnemy>();
            if (basicEnemy != null)
            {
                basicEnemy.TakeDamage(bulletDamage);
                Debug.Log($"Bullet hit enemy {enemy.name} for {bulletDamage} damage");
            }
            
            // 同时使用 damageSystem（如果存在）
            if (damageSystem != null)
            {
                // 检测是否是头部射击
                bool isHeadshot = damageSystem.IsHeadshot(enemy, hitPosition);
                
                // 应用伤害
                damageSystem.ApplyEnemyDamage(enemy, bulletDamage, hitPosition, isHeadshot);
                
                Debug.Log($"Bullet hit enemy at {hitPosition}, headshot: {isHeadshot}");
            }
        }
        
        private void HandleEnvironmentHit(Vector3 hitPosition, Vector3 hitNormal)
        {
            // 环境击中效果
            Debug.Log($"Bullet hit environment at {hitPosition}");
            
            // 碰撞到环境物体时销毁子弹
            // 不再添加弹跳效果，直接销毁
            hasHit = true;
            CreateHitEffect(hitPosition, hitNormal);
            PlayHitSound(null);
            DestroyBullet();
        }
        
        private void CreateHitEffect(Vector3 position, Vector3 normal)
        {
            if (hitEffectPrefab != null)
            {
                GameObject effect = Instantiate(hitEffectPrefab, position, Quaternion.LookRotation(normal));
                
                // 自动销毁效果
                Destroy(effect, 2f);
            }
        }
        
        private void PlayHitSound(GameObject hitObject)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            
            AudioClip soundToPlay = null;
            
            if (IsEnemy(hitObject))
            {
                soundToPlay = hitSound;
            }
            else if (IsEnvironment(hitObject))
            {
                soundToPlay = ricochetSound;
            }
            
            if (soundToPlay != null)
            {
                audioSource.PlayOneShot(soundToPlay);
            }
        }
        
        private void DestroyBullet()
        {
            // 销毁轨迹效果
            if (trailRenderer != null)
            {
                trailRenderer.enabled = false;
            }
            
            // 返回到对象池而不是销毁
            if (bulletPool != null)
            {
                bulletPool.ReturnBullet(gameObject);
            }
            else
            {
                // 如果没有对象池，延迟销毁，让轨迹淡出
                Destroy(gameObject, 0.5f);
            }
        }
        
        // 设置对象池
        public void SetPool(BulletPool pool)
        {
            bulletPool = pool;
        }
        
        // 重置子弹状态
        public void ResetBullet()
        {
            // 重置状态
            bulletDirection = Vector3.forward;
            timer = 0f;
            hasHit = false;
            
            // 重置位置和旋转
            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
            
            // 重置轨迹效果
            if (trailRenderer != null)
            {
                trailRenderer.enabled = true;
                trailRenderer.Clear();
            }
        }
        
        // 设置子弹所有者（防止友军伤害）
        public void SetOwner(GameObject owner)
        {
            this.owner = owner;
        }
        
        // 设置子弹方向
        public void SetDirection(Vector3 direction)
        {
            bulletDirection = direction.normalized;
            transform.rotation = Quaternion.LookRotation(bulletDirection);
        }
        
        // 设置子弹属性
        public void SetBulletProperties(float damage, float speed, float lifetime)
        {
            bulletDamage = damage;
            bulletSpeed = speed;
            bulletLifetime = lifetime;
        }
        
        void OnDrawGizmos()
        {
            // 绘制子弹方向
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, bulletDirection * 2f);
            
            // 绘制子弹轨迹预测
            Gizmos.color = Color.yellow;
            Vector3 predictedPosition = transform.position + bulletDirection * (bulletSpeed * (bulletLifetime - timer));
            Gizmos.DrawLine(transform.position, predictedPosition);
        }
    }
}
