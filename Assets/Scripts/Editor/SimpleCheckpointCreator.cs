using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Game.ECS.Hybrid
{
    // 简化检查点创建工具 - 只创建功能性的检查点
    public class SimpleCheckpointCreator
    {
        [MenuItem("Tools/Create Simple Checkpoint")]
        public static void CreateSimpleCheckpoint()
        {
            // 创建检查点对象
            GameObject checkpoint = new GameObject("SimpleCheckpoint");
            checkpoint.transform.position = new Vector3(0, 0, 5); // 默认在玩家前方5米
            
            // 添加简化检查点脚本
            var checkpointScript = checkpoint.AddComponent<SimpleCheckpoint>();
            
            // 设置参数
            checkpointScript.triggerRadius = 3f;
            
            // 保存为预制体
            SaveSimpleCheckpointPrefab(checkpoint);
            
            // 销毁场景中的临时对象
            Object.DestroyImmediate(checkpoint);
            
            Debug.Log("Simple checkpoint created and saved as prefab");
        }
        
        private static void SaveSimpleCheckpointPrefab(GameObject checkpoint)
        {
            // 确保目录存在
            string prefabPath = "Assets/Prefabs/SimpleCheckpoint.prefab";
            string directory = System.IO.Path.GetDirectoryName(prefabPath);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }
            
            // 保存为预制体
            #if UNITY_EDITOR
            UnityEditor.PrefabUtility.SaveAsPrefabAsset(checkpoint, prefabPath);
            #endif
            
            Debug.Log($"Simple checkpoint prefab saved: {prefabPath}");
        }
        
        [MenuItem("Tools/Place Simple Checkpoint in Scene")]
        public static void PlaceSimpleCheckpointInScene()
        {
            // 加载简化检查点预制体
            GameObject checkpointPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SimpleCheckpoint.prefab");
            
            if (checkpointPrefab != null)
            {
                // 在玩家前方放置检查点
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                Vector3 position;
                
                if (player != null)
                {
                    // 在玩家前方5米处
                    position = player.transform.position + player.transform.forward * 5f;
                }
                else
                {
                    // 默认位置
                    position = new Vector3(0, 0, 5);
                }
                
                // 实例化检查点
                GameObject checkpoint = Object.Instantiate(checkpointPrefab, position, Quaternion.identity);
                checkpoint.name = "SimpleCheckpoint";
                
                Debug.Log($"Simple checkpoint placed at {position}");
            }
            else
            {
                Debug.LogError("Simple checkpoint prefab not found! Please run 'Tools/Create Simple Checkpoint' first.");
            }
        }
        
        [MenuItem("Tools/Test Simple Checkpoint System")]
        public static void TestSimpleCheckpointSystem()
        {
            // 查找LevelManager
            LevelManager levelManager = Object.FindObjectOfType<LevelManager>();
            if (levelManager == null)
            {
                Debug.LogError("LevelManager not found in scene!");
                return;
            }
            
            // 查找简化检查点
            SimpleCheckpoint checkpoint = Object.FindObjectOfType<SimpleCheckpoint>();
            if (checkpoint == null)
            {
                Debug.LogError("Simple checkpoint not found in scene!");
                return;
            }
            
            Debug.Log("=== Simple Checkpoint System Test ===");
            Debug.Log($"LevelManager found: {levelManager.name}");
            Debug.Log($"Simple checkpoint found: {checkpoint.name}");
            Debug.Log($"Enemy spawning enabled: {levelManager.IsCheckpointPassed()}");
            Debug.Log($"Checkpoint activated: {checkpoint.isActivated}");
            Debug.Log("=== Test Complete ===");
        }
        
        [MenuItem("Tools/Clear All Simple Checkpoints")]
        public static void ClearAllSimpleCheckpoints()
        {
            // 查找并销毁所有简化检查点
            SimpleCheckpoint[] checkpoints = Object.FindObjectsOfType<SimpleCheckpoint>();
            
            foreach (SimpleCheckpoint checkpoint in checkpoints)
            {
                Object.DestroyImmediate(checkpoint.gameObject);
            }
            
            Debug.Log($"Cleared {checkpoints.Length} simple checkpoints");
        }
        
        [MenuItem("Tools/Activate Simple Checkpoint Manually")]
        public static void ActivateSimpleCheckpointManually()
        {
            // 查找简化检查点
            SimpleCheckpoint checkpoint = Object.FindObjectOfType<SimpleCheckpoint>();
            if (checkpoint != null)
            {
                // 手动激活检查点 - 通过反射调用私有方法
                var activateMethod = typeof(SimpleCheckpoint).GetMethod("ActivateCheckpoint", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
                if (activateMethod != null)
                {
                    activateMethod.Invoke(checkpoint, null);
                    Debug.Log("Simple checkpoint activated manually");
                }
                else
                {
                    Debug.LogError("Could not find ActivateCheckpoint method");
                }
            }
            else
            {
                Debug.LogError("No simple checkpoint found in scene!");
            }
        }
    }
}
