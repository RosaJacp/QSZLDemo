using UnityEngine;
using UnityEditor;

namespace Game.ECS.Hybrid
{
    // 标签管理器 - 自动创建必要的标签
    public class TagManagerSetup
    {
        [MenuItem("Tools/Setup Game Tags")]
        public static void SetupGameTags()
        {
            // 定义需要的标签
            string[] requiredTags = {
                "Enemy",
                "Player",
                "Bullet",
                "Pickup",
                "SpawnPoint"
            };
            
            // 获取TagManager
            UnityEngine.Object tagManager = AssetDatabase.LoadAssetAtPath("ProjectSettings/TagManager.asset", typeof(UnityEngine.Object));
            
            if (tagManager == null)
            {
                Debug.LogError("Could not load TagManager asset");
                return;
            }
            
            // 使用反射访问TagManager
            var tagManagerType = tagManager.GetType();
            var tagsProperty = tagManagerType.GetProperty("tags");
            
            if (tagsProperty != null)
            {
                // 获取现有标签
                var existingTags = (string[])tagsProperty.GetValue(tagManager);
                var tagList = new System.Collections.Generic.List<string>(existingTags);
                
                // 添加缺失的标签
                foreach (string tag in requiredTags)
                {
                    if (!tagList.Contains(tag))
                    {
                        tagList.Add(tag);
                        Debug.Log($"Added tag: {tag}");
                    }
                }
                
                // 更新标签
                tagsProperty.SetValue(tagManager, tagList.ToArray());
                EditorUtility.SetDirty(tagManager);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                
                Debug.Log("Game tags setup completed!");
            }
            else
            {
                Debug.LogError("Could not access tags property in TagManager");
            }
        }
        
        [MenuItem("Tools/Check Enemy Tag")]
        public static void CheckEnemyTag()
        {
            // 检查Enemy标签是否存在
            bool enemyTagExists = false;
            
            // 获取所有标签
            UnityEngine.Object tagManager = AssetDatabase.LoadAssetAtPath("ProjectSettings/TagManager.asset", typeof(UnityEngine.Object));
            var tagManagerType = tagManager.GetType();
            var tagsProperty = tagManagerType.GetProperty("tags");
            
            if (tagsProperty != null)
            {
                var existingTags = (string[])tagsProperty.GetValue(tagManager);
                enemyTagExists = System.Array.Exists(existingTags, tag => tag == "Enemy");
            }
            
            if (enemyTagExists)
            {
                Debug.Log("✅ Enemy tag exists!");
            }
            else
            {
                Debug.LogWarning("❌ Enemy tag does not exist! Please run 'Tools/Setup Game Tags'");
            }
        }
        
        [MenuItem("Tools/Create Enemy Tag Manually")]
        public static void CreateEnemyTagManually()
        {
            // 手动创建Enemy标签的替代方法
            Debug.Log("To create the Enemy tag manually:");
            Debug.Log("1. Go to Unity Editor");
            Debug.Log("2. Click Edit → Project Settings");
            Debug.Log("3. Select Tags and Layers");
            Debug.Log("4. Under 'Tags', click the '+' button");
            Debug.Log("5. Type 'Enemy' and save");
            Debug.Log("6. Or run 'Tools/Setup Game Tags' to auto-create");
        }
    }
}
