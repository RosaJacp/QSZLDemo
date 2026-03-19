using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Game.ECS.Hybrid
{
    // 敌人生成辅助工具 - 帮助用户设置和调试
    public class EnemySpawnHelper
    {
        [MenuItem("Tools/Enemy System/Setup Spawn Points")]
        public static void SetupSpawnPoints()
        {
            GameObject spawnPointsParent = GameObject.Find("SpawnPoints");
            if (spawnPointsParent == null)
            {
                spawnPointsParent = new GameObject("SpawnPoints");
            }
            
            // 创建示例刷新点
            Vector3[] samplePositions = {
                new Vector3(20, 1, 0),
                new Vector3(-20, 1, 0),
                new Vector3(0, 1, 20),
                new Vector3(0, 1, -20),
                new Vector3(15, 1, 15),
                new Vector3(-15, 1, 15),
                new Vector3(15, 1, -15),
                new Vector3(-15, 1, -15)
            };
            
            for (int i = 0; i < samplePositions.Length; i++)
            {
                GameObject spawnPoint = new GameObject($"SpawnPoint_{i + 1}");
                spawnPoint.transform.position = samplePositions[i];
                spawnPoint.transform.SetParent(spawnPointsParent.transform);
                
                // 添加标记组件
                spawnPoint.AddComponent<SpawnPointMarker>();
            }
            
            Debug.Log("Created 8 sample spawn points. Adjust their positions as needed.");
        }
        
        [MenuItem("Tools/Enemy System/Setup Checkpoint")]
        public static void SetupCheckpoint()
        {
            GameObject checkpoint = GameObject.Find("CheckpointTrigger");
            if (checkpoint == null)
            {
                checkpoint = new GameObject("CheckpointTrigger");
                checkpoint.transform.position = new Vector3(10, 1, 0);
                
                // 添加标记组件
                checkpoint.AddComponent<CheckpointMarker>();
            }
            
            Debug.Log("Created checkpoint trigger at (10, 1, 0). Adjust position as needed.");
        }
        
        [MenuItem("Tools/Enemy System/Test Spawn Logic")]
        public static void TestSpawnLogic()
        {
            LevelManager levelManager = Object.FindObjectOfType<LevelManager>();
            if (levelManager == null)
            {
                Debug.LogError("LevelManager not found in scene!");
                return;
            }
            
            Debug.Log("=== Enemy Spawn Test ===");
            Debug.Log($"Checkpoint Passed: {levelManager.IsCheckpointPassed()}");
            Debug.Log($"Active Enemies: {levelManager.GetActiveEnemyCount()}");
            Debug.Log($"Enemy Chase Enabled: {levelManager.enemyChaseEnabled}");
            Debug.Log($"Player Detection Range: {levelManager.playerDetectionRange}m");
            Debug.Log($"Spawn Interval: {levelManager.spawnInterval}s");
            
            // 测试手动刷新
            levelManager.ManualSpawn();
            
            Debug.Log("=== Test Complete ===");
        }
        
        [MenuItem("Tools/Enemy System/Toggle Enemy Chase")]
        public static void ToggleEnemyChase()
        {
            LevelManager levelManager = Object.FindObjectOfType<LevelManager>();
            if (levelManager == null)
            {
                Debug.LogError("LevelManager not found in scene!");
                return;
            }
            
            bool newState = !levelManager.enemyChaseEnabled;
            levelManager.SetEnemyChaseEnabled(newState);
            
            Debug.Log($"Enemy chase {(newState ? "ENABLED" : "DISABLED")}");
        }
        
        [MenuItem("Tools/Enemy System/Force Checkpoint Pass")]
        public static void ForceCheckpointPass()
        {
            LevelManager levelManager = Object.FindObjectOfType<LevelManager>();
            if (levelManager == null)
            {
                Debug.LogError("LevelManager not found in scene!");
                return;
            }
            
            // 通过反射强制设置检查点通过
            var checkpointField = typeof(LevelManager).GetField("checkpointPassed", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (checkpointField != null)
            {
                checkpointField.SetValue(levelManager, true);
                
                // 设置第一次刷新时间
                var nextSpawnTimeField = typeof(LevelManager).GetField("nextSpawnTime", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
                if (nextSpawnTimeField != null)
                {
                    nextSpawnTimeField.SetValue(levelManager, Time.time + 2f);
                }
                
                Debug.Log("Checkpoint PASSED (forced). First spawn in 2 seconds.");
            }
        }
    }
    
    // 刷新点标记组件
    public class SpawnPointMarker : MonoBehaviour
    {
        void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, 2f);
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.5f);
        }
    }
    
    // 检查点标记组件
    public class CheckpointMarker : MonoBehaviour
    {
        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 5f);
            Gizmos.DrawWireCube(transform.position, Vector3.one * 2f);
        }
    }
}
