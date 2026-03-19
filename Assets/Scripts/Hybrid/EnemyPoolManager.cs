using UnityEngine;
using System.Collections.Generic;

namespace Game.ECS.Hybrid
{
    // 敌人对象池管理器
    public class EnemyPoolManager : MonoBehaviour
    {
        [Header("对象池设置")]
        public GameObject enemyPrefab;
        public int initialPoolSize = 10;
        public int maxPoolSize = 50;
        public bool autoExpand = true;
        
        private List<GameObject> enemyPool;
        private List<GameObject> activeEnemies;
        
        void Start()
        {
            InitializePool();
        }
        
        private void InitializePool()
        {
            enemyPool = new List<GameObject>();
            activeEnemies = new List<GameObject>();
            
            // 预创建敌人实例
            for (int i = 0; i < initialPoolSize; i++)
            {
                CreateEnemyInstance();
            }
            
            Debug.Log($"Enemy pool initialized with {initialPoolSize} enemies");
        }
        
        private GameObject CreateEnemyInstance()
        {
            if (enemyPrefab == null) return null;
            
            GameObject enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            enemy.SetActive(false);
            enemyPool.Add(enemy);
            
            // 添加敌人死亡事件监听
            BasicEnemy basicEnemy = enemy.GetComponent<BasicEnemy>();
            if (basicEnemy != null)
            {
                // 注意：这里需要在 BasicEnemy 中添加事件
            }
            
            return enemy;
        }
        
        // 从对象池获取敌人
        public GameObject GetEnemy(Vector3 position, Quaternion rotation)
        {
            // 查找 inactive 的敌人
            for (int i = 0; i < enemyPool.Count; i++)
            {
                if (!enemyPool[i].activeInHierarchy)
                {
                    GameObject enemy = enemyPool[i];
                    enemy.transform.position = position;
                    enemy.transform.rotation = rotation;
                    enemy.SetActive(true);
                    
                    activeEnemies.Add(enemy);
                    return enemy;
                }
            }
            
            // 如果没有可用敌人且允许自动扩展
            if (autoExpand && enemyPool.Count < maxPoolSize)
            {
                GameObject enemy = CreateEnemyInstance();
                if (enemy != null)
                {
                    enemy.transform.position = position;
                    enemy.transform.rotation = rotation;
                    enemy.SetActive(true);
                    
                    activeEnemies.Add(enemy);
                    return enemy;
                }
            }
            
            Debug.LogWarning("Enemy pool is full and cannot expand further");
            return null;
        }
        
        // 回收敌人到对象池
        public void ReturnEnemy(GameObject enemy)
        {
            if (enemy == null) return;
            
            // 从活跃列表中移除
            activeEnemies.Remove(enemy);
            
            // 禁用敌人
            enemy.SetActive(false);
            
            // 重置敌人状态
            BasicEnemy basicEnemy = enemy.GetComponent<BasicEnemy>();
            if (basicEnemy != null)
            {
                basicEnemy.ResetEnemy();
            }
            
            // 将敌人移动到池管理器位置
            enemy.transform.position = transform.position;
        }
        
        // 获取活跃敌人数量
        public int GetActiveEnemyCount()
        {
            return activeEnemies.Count;
        }
        
        // 获取对象池大小
        public int GetPoolSize()
        {
            return enemyPool.Count;
        }
        
        // 清空对象池
        public void ClearPool()
        {
            foreach (GameObject enemy in enemyPool)
            {
                if (enemy != null)
                {
                    Destroy(enemy);
                }
            }
            
            enemyPool.Clear();
            activeEnemies.Clear();
            
            Debug.Log("Enemy pool cleared");
        }
    }
}
