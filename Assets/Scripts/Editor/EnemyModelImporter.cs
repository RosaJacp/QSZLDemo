using UnityEngine;
using UnityEditor;
using System.IO;
using Object = UnityEngine.Object;

namespace Game.ECS.Hybrid
{
    // 敌人模型导入配置工具
    public class EnemyModelImporter
    {
        [MenuItem("Tools/Import Enemy Model")]
        public static void ImportEnemyModel()
        {
            string modelPath = EditorUtility.OpenFilePanel(
                "Select Enemy Model (FBX)",
                "",
                "fbx"
            );
            
            if (!string.IsNullOrEmpty(modelPath))
            {
                string fileName = Path.GetFileNameWithoutExtension(modelPath);
                string targetPath = $"Assets/Models/Enemies/{fileName}.fbx";
                
                // 确保目录存在
                string directory = Path.GetDirectoryName(targetPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                // 复制文件
                File.Copy(modelPath, targetPath, true);
                
                // 配置导入设置
                AssetDatabase.Refresh();
                
                ModelImporter importer = AssetImporter.GetAtPath(targetPath) as ModelImporter;
                if (importer != null)
                {
                    ConfigureModelImporter(importer);
                    importer.SaveAndReimport();
                }
                
                // 创建预制体
                CreateEnemyPrefab(fileName, targetPath);
                
                Debug.Log($"Enemy model imported: {fileName}");
            }
        }
        
        private static void ConfigureModelImporter(ModelImporter importer)
        {
            // 配置材质导入
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            
            // 配置切线导入
            importer.importTangents = ModelImporterTangents.Import;
            
            // 配置动画
            importer.importAnimation = true;
            importer.animationCompression = ModelImporterAnimationCompression.KeyframeReduction;
            
            // 配置网格
            importer.importBlendShapes = true;
            
            // 配置碰撞
            importer.addCollider = false;
            
            Debug.Log($"Model importer configured for {importer.assetPath}");
        }
        
        private static void CreateEnemyPrefab(string enemyName, string modelPath)
        {
            // 加载模型
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (model == null)
            {
                Debug.LogError($"Failed to load model: {modelPath}");
                return;
            }
            
            // 创建预制体实例
            GameObject enemyInstance = Object.Instantiate(model);
            enemyInstance.name = enemyName;
            
            // 配置敌人组件
            ConfigureEnemyComponents(enemyInstance);
            
            // 保存为预制体
            string prefabPath = $"Assets/Prefabs/Enemies/{enemyName}Enemy.prefab";
            string directory = Path.GetDirectoryName(prefabPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            #if UNITY_EDITOR
            UnityEditor.PrefabUtility.SaveAsPrefabAsset(enemyInstance, prefabPath);
            Object.DestroyImmediate(enemyInstance);
            #endif
            
            Debug.Log($"Enemy prefab created: {prefabPath}");
        }
        
        private static void ConfigureEnemyComponents(GameObject enemy)
        {
            // 添加基础组件
            if (enemy.GetComponent<Rigidbody>() == null)
            {
                var rigidbody = enemy.AddComponent<Rigidbody>();
                rigidbody.mass = 10f;
                rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
            }
            
            if (enemy.GetComponent<CapsuleCollider>() == null)
            {
                var collider = enemy.AddComponent<CapsuleCollider>();
                collider.height = 2f;
                collider.radius = 0.5f;
                collider.center = new Vector3(0, 1f, 0);
            }
            
            // 添加敌人AI
            if (enemy.GetComponent<BasicEnemy>() == null)
            {
                var enemyController = enemy.AddComponent<BasicEnemy>();
                enemyController.maxHealth = 100f;
                enemyController.moveSpeed = 3f;
                enemyController.chaseSpeed = 5f;
                enemyController.detectionRange = 15f;
                enemyController.attackRange = 2f;
                enemyController.attackDamage = 25f;
                enemyController.attackCooldown = 2f;
                enemyController.chaseDuration = 10f;
                
                // 移除巡逻点创建，因为现在敌人不需要巡逻
                Debug.Log($"Enemy {enemy.name} configured without patrol points (standing guard)");
            }
            
            // 添加动画控制器
            if (enemy.GetComponent<Animator>() == null)
            {
                var animator = enemy.AddComponent<Animator>();
                // 这里可以设置默认的动画控制器
                animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Zombie/Animations/Zombie.controller");
            }
            
            // 添加音效组件
            if (enemy.GetComponent<AudioSource>() == null)
            {
                var audioSource = enemy.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 1f; // 3D音效
            }
            
            Debug.Log($"Enemy instance configured: {enemy.name}");
        }
        
        [MenuItem("Tools/Batch Configure Enemy Models")]
        public static void BatchConfigureModels()
        {
            string modelFolder = EditorUtility.OpenFolderPanel(
                "Select Enemy Models Folder",
                "",
                ""
            );
            
            if (!string.IsNullOrEmpty(modelFolder))
            {
                ConfigureModelsInFolder(modelFolder);
            }
        }
        
        private static void ConfigureModelsInFolder(string folderPath)
        {
            string[] modelFiles = Directory.GetFiles(folderPath, "*.fbx");
            
            foreach (string filePath in modelFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string targetPath = $"Assets/Models/Enemies/{fileName}.fbx";
                
                // 复制文件
                File.Copy(filePath, targetPath, true);
                
                // 配置导入设置
                AssetDatabase.Refresh();
                
                ModelImporter importer = AssetImporter.GetAtPath(targetPath) as ModelImporter;
                if (importer != null)
                {
                    ConfigureModelImporter(importer);
                    importer.SaveAndReimport();
                }
            }
            
            AssetDatabase.Refresh();
            Debug.Log($"Batch configured {modelFiles.Length} enemy models");
        }
    }
}
