using UnityEngine;
using UnityEditor;

namespace Game.ECS.Hybrid.Editor
{
    // BulletPool设置助手
    public class BulletPoolSetupHelper : EditorWindow
    {
        private GameObject bulletPrefab;
        private int initialPoolSize = 20;
        private int maxPoolSize = 50;
        
        [MenuItem("Tools/Setup Bullet Pool")]
        public static void ShowWindow()
        {
            GetWindow<BulletPoolSetupHelper>("Bullet Pool Setup");
        }
        
        void OnGUI()
        {
            GUILayout.Label("Bullet Pool Setup", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            // 子弹预制体
            GUILayout.Label("Bullet Prefab:");
            bulletPrefab = (GameObject)EditorGUILayout.ObjectField(bulletPrefab, typeof(GameObject), false);
            GUILayout.Space(10);
            
            // 对象池大小
            GUILayout.Label("Pool Settings:");
            initialPoolSize = EditorGUILayout.IntSlider("Initial Pool Size", initialPoolSize, 5, 50);
            maxPoolSize = EditorGUILayout.IntSlider("Max Pool Size", maxPoolSize, 20, 100);
            GUILayout.Space(10);
            
            // 创建按钮
            if (GUILayout.Button("Create Bullet Pool", GUILayout.Height(40)))
            {
                CreateBulletPool();
            }
            
            GUILayout.Space(10);
            
            // 说明
            EditorGUILayout.HelpBox(
                "This will create a BulletPool GameObject in your scene.\n" +
                "Make sure you have a bullet prefab assigned before creating the pool.",
                MessageType.Info
            );
        }
        
        void CreateBulletPool()
        {
            if (bulletPrefab == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign a bullet prefab first!", "OK");
                return;
            }
            
            // 检查是否已存在BulletPool
            BulletPool existingPool = FindObjectOfType<BulletPool>();
            if (existingPool != null)
            {
                bool replace = EditorUtility.DisplayDialog(
                    "Bullet Pool Exists",
                    "A BulletPool already exists in the scene. Do you want to replace it?",
                    "Replace",
                    "Cancel"
                );
                
                if (!replace) return;
                
                DestroyImmediate(existingPool.gameObject);
            }
            
            // 创建BulletPool对象
            GameObject poolObject = new GameObject("BulletPool");
            BulletPool pool = poolObject.AddComponent<BulletPool>();
            
            // 设置参数
            pool.bulletPrefab = bulletPrefab;
            pool.initialPoolSize = initialPoolSize;
            pool.maxPoolSize = maxPoolSize;
            
            // 标记场景为已修改
            EditorUtility.SetDirty(poolObject);
            
            Debug.Log($"BulletPool created with {initialPoolSize} bullets");
            
            EditorUtility.DisplayDialog("Success", "BulletPool created successfully!", "OK");
        }
    }
}