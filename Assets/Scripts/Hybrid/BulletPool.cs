using UnityEngine;
using System.Collections.Generic;

namespace Game.ECS.Hybrid
{
    // 子弹对象池 - 管理子弹的创建和回收
    public class BulletPool : MonoBehaviour
    {
        [Header("对象池设置")]
        public GameObject bulletPrefab;
        public int initialPoolSize = 20;
        public int maxPoolSize = 50;
        public bool autoExpand = true;
        
        [Header("调试信息")]
        public bool showDebugInfo = false;
        
        // 对象池
        private Queue<GameObject> bulletPool;
        private List<GameObject> activeBullets;
        
        // 单例
        private static BulletPool instance;
        public static BulletPool Instance
        {
            get { return instance; }
        }
        
        void Awake()
        {
            // 单例模式
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            // 初始化对象池
            InitializePool();
        }
        
        void InitializePool()
        {
            bulletPool = new Queue<GameObject>();
            activeBullets = new List<GameObject>();
            
            // 预创建子弹
            for (int i = 0; i < initialPoolSize; i++)
            {
                CreateBullet();
            }
            
            if (showDebugInfo)
            {
                Debug.Log($"BulletPool initialized with {initialPoolSize} bullets");
            }
        }
        
        GameObject CreateBullet()
        {
            if (bulletPrefab == null)
            {
                Debug.LogError("Bullet prefab is not assigned!");
                return null;
            }
            
            GameObject bullet = Instantiate(bulletPrefab, transform);
            bullet.SetActive(false);
            
            BulletController controller = bullet.GetComponent<BulletController>();
            if (controller != null)
            {
                controller.SetPool(this);
            }
            
            return bullet;
        }
        
        public GameObject GetBullet()
        {
            GameObject bullet;
            
            // 尝试从池中获取
            if (bulletPool.Count > 0)
            {
                bullet = bulletPool.Dequeue();
            }
            // 如果池为空，创建新子弹
            else if (autoExpand && activeBullets.Count < maxPoolSize)
            {
                bullet = CreateBullet();
                if (showDebugInfo)
                {
                    Debug.Log("BulletPool expanded");
                }
            }
            else
            {
                Debug.LogWarning("BulletPool is full! Cannot spawn more bullets.");
                return null;
            }
            
            // 激活子弹
            bullet.SetActive(true);
            activeBullets.Add(bullet);
            
            return bullet;
        }
        
        public void ReturnBullet(GameObject bullet)
        {
            if (bullet == null) return;
            
            // 从活动列表中移除
            activeBullets.Remove(bullet);
            
            // 重置子弹状态
            ResetBullet(bullet);
            
            // 返回到池中
            bullet.SetActive(false);
            bulletPool.Enqueue(bullet);
            
            if (showDebugInfo)
            {
                Debug.Log($"Bullet returned to pool. Active: {activeBullets.Count}, Pool: {bulletPool.Count}");
            }
        }
        
        void ResetBullet(GameObject bullet)
        {
            // 重置位置和旋转
            bullet.transform.position = Vector3.zero;
            bullet.transform.rotation = Quaternion.identity;
            
            // 重置子弹控制器
            BulletController controller = bullet.GetComponent<BulletController>();
            if (controller != null)
            {
                controller.ResetBullet();
            }
        }
        
        void Update()
        {
            if (showDebugInfo && Time.time % 1f < Time.deltaTime)
            {
                Debug.Log($"BulletPool - Active: {activeBullets.Count}, Pool: {bulletPool.Count}");
            }
        }
        
        // 清理对象池
        public void ClearPool()
        {
            foreach (GameObject bullet in activeBullets)
            {
                if (bullet != null)
                {
                    Destroy(bullet);
                }
            }
            
            while (bulletPool.Count > 0)
            {
                GameObject bullet = bulletPool.Dequeue();
                if (bullet != null)
                {
                    Destroy(bullet);
                }
            }
            
            activeBullets.Clear();
        }
    }
}