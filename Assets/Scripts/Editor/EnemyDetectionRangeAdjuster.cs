using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Game.ECS.Hybrid
{
    // 敌人检测范围调整器 - 快速调整所有敌人的检测范围
    public class EnemyDetectionRangeAdjuster
    {
        [MenuItem("Tools/Adjust Enemy Detection Range")]
        public static void AdjustEnemyDetectionRange()
        {
            // 查找场景中的所有敌人
            BasicEnemy[] enemies = Object.FindObjectsOfType<BasicEnemy>();
            
            if (enemies.Length == 0)
            {
                Debug.LogWarning("No enemies found in scene!");
                return;
            }
            
            Debug.Log($"Found {enemies.Length} enemies in scene");
            
            foreach (BasicEnemy enemy in enemies)
            {
                // 调整检测范围
                float oldRange = enemy.detectionRange;
                enemy.detectionRange = 8f; // 设置为8米
                
                Debug.Log($"{enemy.name}: Detection range changed from {oldRange}m to {enemy.detectionRange}m");
            }
            
            Debug.Log("Enemy detection ranges adjusted!");
        }
        
        [MenuItem("Tools/Set Detection Range to 5m")]
        public static void SetDetectionRangeTo5m()
        {
            SetDetectionRange(5f);
        }
        
        [MenuItem("Tools/Set Detection Range to 8m")]
        public static void SetDetectionRangeTo8m()
        {
            SetDetectionRange(8f);
        }
        
        [MenuItem("Tools/Set Detection Range to 10m")]
        public static void SetDetectionRangeTo10m()
        {
            SetDetectionRange(10f);
        }
        
        [MenuItem("Tools/Set Detection Range to 12m")]
        public static void SetDetectionRangeTo12m()
        {
            SetDetectionRange(12f);
        }
        
        private static void SetDetectionRange(float range)
        {
            // 查找场景中的所有敌人
            BasicEnemy[] enemies = Object.FindObjectsOfType<BasicEnemy>();
            
            if (enemies.Length == 0)
            {
                Debug.LogWarning("No enemies found in scene!");
                return;
            }
            
            Debug.Log($"Setting detection range to {range}m for {enemies.Length} enemies");
            
            foreach (BasicEnemy enemy in enemies)
            {
                float oldRange = enemy.detectionRange;
                enemy.detectionRange = range;
                
                Debug.Log($"{enemy.name}: {oldRange}m → {range}m");
            }
            
            Debug.Log($"All enemy detection ranges set to {range}m");
        }
        
        [MenuItem("Tools/Show Enemy Detection Ranges")]
        public static void ShowEnemyDetectionRanges()
        {
            BasicEnemy[] enemies = Object.FindObjectsOfType<BasicEnemy>();
            
            if (enemies.Length == 0)
            {
                Debug.LogWarning("No enemies found in scene!");
                return;
            }
            
            Debug.Log("=== Enemy Detection Ranges ===");
            
            GameObject player = Object.FindObjectOfType<GameObject>();
            if (player != null && player.CompareTag("Player"))
            {
                foreach (BasicEnemy enemy in enemies)
                {
                    float distance = Vector3.Distance(enemy.transform.position, player.transform.position);
                    bool inRange = distance <= enemy.detectionRange;
                    
                    Debug.Log($"{enemy.name}: Range={enemy.detectionRange}m, Distance={distance:F1}m, InRange={inRange}");
                }
            }
            else
            {
                foreach (BasicEnemy enemy in enemies)
                {
                    Debug.Log($"{enemy.name}: Detection Range = {enemy.detectionRange}m");
                }
            }
            
            Debug.Log("=== End ===");
        }
        
        [MenuItem("Tools/Adjust Prefab Detection Ranges")]
        public static void AdjustPrefabDetectionRanges()
        {
            string[] prefabPaths = {
                "Assets/Prefabs/Enemies/Zombie1Enemy.prefab",
                "Assets/Prefabs/Enemies/Zombie2Enemy.prefab",
                "Assets/Prefabs/Enemies/Zombie3Enemy.prefab"
            };
            
            foreach (string prefabPath in prefabPaths)
            {
                AdjustSinglePrefabDetectionRange(prefabPath);
            }
            
            Debug.Log("All prefab detection ranges adjusted!");
        }
        
        private static void AdjustSinglePrefabDetectionRange(string prefabPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"Prefab not found: {prefabPath}");
                return;
            }
            
            // 创建临时实例来修改
            GameObject tempInstance = Object.Instantiate(prefab);
            tempInstance.name = $"Temp_{prefab.name}";
            
            var enemyAI = tempInstance.GetComponent<BasicEnemy>();
            if (enemyAI != null)
            {
                float oldRange = enemyAI.detectionRange;
                enemyAI.detectionRange = 8f; // 设置为8米
                
                Debug.Log($"{prefab.name}: Prefab detection range changed from {oldRange}m to {enemyAI.detectionRange}m");
                
                // 保存预制体
                PrefabUtility.SaveAsPrefabAsset(tempInstance, prefabPath);
            }
            else
            {
                Debug.LogWarning($"No BasicEnemy component found on {prefab.name}");
            }
            
            // 清理临时实例
            Object.DestroyImmediate(tempInstance);
        }
        
        [MenuItem("Tools/Test Detection Range")]
        public static void TestDetectionRange()
        {
            BasicEnemy[] enemies = Object.FindObjectsOfType<BasicEnemy>();
            GameObject player = Object.FindObjectOfType<GameObject>();
            
            if (enemies.Length == 0 || player == null || !player.CompareTag("Player"))
            {
                Debug.LogError("Need enemies and player to test detection range!");
                return;
            }
            
            Debug.Log("=== Detection Range Test ===");
            
            foreach (BasicEnemy enemy in enemies)
            {
                float distance = Vector3.Distance(enemy.transform.position, player.transform.position);
                bool shouldDetect = distance <= enemy.detectionRange;
                
                Debug.Log($"{enemy.name}: Distance={distance:F1}m, Range={enemy.detectionRange}m, ShouldDetect={shouldDetect}");
                
                if (shouldDetect)
                {
                    Debug.Log($"  → {enemy.name} SHOULD be chasing player");
                }
                else
                {
                    Debug.Log($"  → {enemy.name} should be IDLE");
                }
            }
            
            Debug.Log("=== Test Complete ===");
        }
    }
}
