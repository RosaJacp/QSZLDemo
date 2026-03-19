using UnityEngine;
using System.Collections.Generic;

namespace Game.ECS.Hybrid
{
    // 关卡管理器 - 由用户控制敌人生成位置
    public class LevelManager : MonoBehaviour
    {
        [Header("玩家设置")]
        public GameObject playerPrefab;
        public Transform playerSpawnPoint;
        
        [Header("敌人生成设置")]
        public Transform[] spawnPoints;              // 用户设置的刷新点
        public float spawnInterval = 120f;          // 刷新间隔（秒）
        public float playerDetectionRange = 50f;     // 玩家检测范围（用户调试）
        public LayerMask obstacleLayer;              // 障碍物层（用于视野检测）
        
        [Header("检查点系统")]
        public Transform checkpointTrigger;          // 检查点触发器
        public bool checkpointPassed = false;         // 是否经过检查点
        
        [Header("敌人AI设置")]
        public bool enemyChaseEnabled = true;        // 敌人追逐开关（默认开启）
        
        [Header("游戏状态")]
        public bool gameStarted = false;
        public int enemiesKilled = 0;
        public int totalEnemiesSpawned = 0;
        
        [Header("调试设置")]
        public bool lockCursor = true; // 控制是否锁定鼠标
        
        // 内部状态
        private GameObject currentPlayer;
        private List<GameObject> activeEnemies = new List<GameObject>();
        private float nextSpawnTime;
        private bool firstSpawnAfterCheckpoint = true;
        
        void Start()
        {
            InitializeLevel();
        }
        
        void Update()
        {
            if (!gameStarted) return;
            
            // 检查是否经过检查点
            CheckCheckpoint();
            
            // 更新敌人刷新
            UpdateEnemySpawning();
            
            // 更新敌人AI状态
            UpdateEnemyAIStates();
        }
        
        private void InitializeLevel()
        {
            Debug.Log("Level initialized - User Controlled Enemy System");
            
            // 生成玩家
            SpawnPlayer();
            
            // 初始化刷新时间
            nextSpawnTime = float.MaxValue; // 检查点通过前不刷新
        }
        
        private void SpawnPlayer()
        {
            if (playerPrefab != null && playerSpawnPoint != null)
            {
                currentPlayer = Instantiate(playerPrefab, playerSpawnPoint.position, playerSpawnPoint.rotation);
                currentPlayer.name = "Player";
                
                Debug.Log($"Player spawned at {playerSpawnPoint.position}");
                
                // 自动开始游戏
                gameStarted = true;
                Debug.Log("Game started automatically");
                
                // 锁定鼠标到屏幕中央并隐藏鼠标（如果启用）
                if (lockCursor)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }
        }
        
        // 检查是否经过检查点
        private void CheckCheckpoint()
        {
            if (checkpointTrigger == null || currentPlayer == null || checkpointPassed)
            {
                return;
            }
            
            float distanceToCheckpoint = Vector3.Distance(currentPlayer.transform.position, checkpointTrigger.position);
            
            if (distanceToCheckpoint <= 5f) // 检查点触发范围5米
            {
                checkpointPassed = true;
                firstSpawnAfterCheckpoint = true;
                nextSpawnTime = Time.time + 2f; // 2秒后开始第一次刷新
                
                Debug.Log("CHECKPOINT PASSED - Enemy spawning enabled");
            }
        }
        
        // 更新敌人刷新
        private void UpdateEnemySpawning()
        {
            // 检查点通过前不刷新
            if (!checkpointPassed) return;
            
            // 清理已死亡的敌人
            CleanupDeadEnemies();
            
            // 检查是否需要生成新敌人
            if (Time.time >= nextSpawnTime)
            {
                SpawnEnemiesAtValidPoints();
                
                if (firstSpawnAfterCheckpoint)
                {
                    firstSpawnAfterCheckpoint = false;
                }
                
                nextSpawnTime = Time.time + spawnInterval;
            }
        }
        
        // 在有效的刷新点生成敌人
        private void SpawnEnemiesAtValidPoints()
        {
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                return;
            }
            
            // 查找对象池管理器
            EnemyPoolManager poolManager = FindObjectOfType<EnemyPoolManager>();
            if (poolManager == null)
            {
                Debug.LogError("EnemyPoolManager not found!");
                return;
            }
            
            int spawnedCount = 0;
            
            foreach (Transform spawnPoint in spawnPoints)
            {
                if (spawnPoint == null)
                {
                    continue;
                }
                
                // 检查刷新点是否有效
                if (IsValidSpawnPoint(spawnPoint.position))
                {
                    GameObject enemy = poolManager.GetEnemy(spawnPoint.position, Quaternion.identity);
                    if (enemy != null)
                    {
                        enemy.name = $"Spawned_Enemy_{totalEnemiesSpawned + 1}";
                        
                        // 设置敌人AI状态 - 追逐功能已默认启用
                        var enemyAI = enemy.GetComponent<BasicEnemy>();
                        if (enemyAI != null)
                        {
                            // 追逐功能已默认启用，无需设置
                        }
                        
                        activeEnemies.Add(enemy);
                        totalEnemiesSpawned++;
                        spawnedCount++;
                    }
                }
            }
            
            if (spawnedCount > 0)
            {
                Debug.Log($"Spawned {spawnedCount} enemies");
            }
        }
        
        // 检查刷新点是否有效
        private bool IsValidSpawnPoint(Vector3 spawnPoint)
        {
            if (currentPlayer == null) return false;
            
            Vector3 playerPos = currentPlayer.transform.position;
            float distanceToPlayer = Vector3.Distance(spawnPoint, playerPos);
            
            // 1. 检查是否在玩家周围（由用户手动调试的范围）
            if (distanceToPlayer > playerDetectionRange)
            {
                return false;
            }
            
            // 2. 检查是否离玩家太近（至少10米）
            if (distanceToPlayer < 10f)
            {
                return false;
            }
            
            return true;
        }
        
        // 检查刷新点是否在玩家视野内（被建筑挡住也算）
        private bool IsPlayerVisibleFromSpawnPoint(Vector3 spawnPoint, Vector3 playerPos)
        {
            // 只要刷新点在玩家检测范围内，就认为在视野内（不管是否有障碍物）
            // 因为用户要求被建筑挡住也算在视野内
            float distanceToPlayer = Vector3.Distance(spawnPoint, playerPos);
            return distanceToPlayer <= playerDetectionRange;
        }
        
        // 更新敌人AI状态
        private void UpdateEnemyAIStates()
        {
            // 追逐功能已默认启用，无需更新
        }
        
        // 清理已死亡的敌人
        private void CleanupDeadEnemies()
        {
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                GameObject enemy = activeEnemies[i];
                if (enemy == null)
                {
                    activeEnemies.RemoveAt(i);
                    enemiesKilled++;
                }
                else
                {
                    // 检查敌人是否已经死亡并被回收
                    BasicEnemy basicEnemy = enemy.GetComponent<BasicEnemy>();
                    if (basicEnemy != null && !enemy.activeInHierarchy)
                    {
                        activeEnemies.RemoveAt(i);
                        enemiesKilled++;
                    }
                }
            }
        }
        
        // 公共方法 - 设置敌人追逐开关
        // 注意：追逐功能已默认启用，此方法保留为向后兼容
        public void SetEnemyChaseEnabled(bool enabled)
        {
            // 追逐功能已默认启用，无需设置
            Debug.Log("Enemy chase is always enabled");
        }
        
        // 公共方法 - 手动触发刷新
        public void ManualSpawn()
        {
            if (checkpointPassed)
            {
                SpawnEnemiesAtValidPoints();
            }
            else
            {
                Debug.Log("Cannot spawn: Checkpoint not passed yet");
            }
        }
        
        // 公共方法 - 获取检查点状态
        public bool IsCheckpointPassed()
        {
            return checkpointPassed;
        }
        
        // 公共方法 - 获取当前敌人数量
        public int GetActiveEnemyCount()
        {
            return activeEnemies.Count;
        }
        
        void OnDrawGizmos()
        {
            if (currentPlayer == null) return;
            
            Vector3 playerPos = currentPlayer.transform.position;
            
            // 绘制玩家检测范围
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(playerPos, playerDetectionRange);
            
            // 绘制刷新点
            if (spawnPoints != null)
            {
                foreach (Transform spawnPoint in spawnPoints)
                {
                    if (spawnPoint == null) continue;
                    
                    // 检查刷新点状态
                    bool isValid = IsValidSpawnPoint(spawnPoint.position);
                    bool isVisible = IsPlayerVisibleFromSpawnPoint(spawnPoint.position, playerPos);
                    
                    // 刷新点颜色
                    if (isValid)
                    {
                        Gizmos.color = Color.green; // 有效刷新点
                    }
                    else if (isVisible)
                    {
                        Gizmos.color = Color.yellow; // 在视野内
                    }
                    else
                    {
                        Gizmos.color = Color.red; // 无效刷新点
                    }
                    
                    Gizmos.DrawWireSphere(spawnPoint.position, 2f);
                    
                    // 绘制到玩家的射线
                    Gizmos.color = isVisible ? Color.red : Color.green;
                    Gizmos.DrawLine(spawnPoint.position, playerPos);
                }
            }
            
            // 绘制检查点
            if (checkpointTrigger != null)
            {
                Gizmos.color = checkpointPassed ? Color.green : Color.red;
                Gizmos.DrawWireSphere(checkpointTrigger.position, 5f);
                Gizmos.DrawWireCube(checkpointTrigger.position, Vector3.one * 2f);
            }
        }
    }
}
