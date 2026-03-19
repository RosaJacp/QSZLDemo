using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Object = UnityEngine.Object;

namespace Game.ECS.Hybrid
{
    // 伤害系统 - 处理玩家和敌人的伤害交互
    public class DamageSystem : MonoBehaviour
    {
        [Header("伤害设置")]
        public float playerDamage = 25f;
        public float enemyDamage = 10f;
        public float headshotMultiplier = 2f;
        
        [Header("视觉效果")]
        public GameObject damageIndicatorPrefab;
        public Color playerDamageColor = Color.red;
        public Color enemyDamageColor = Color.yellow;
        public float indicatorDuration = 2f;
        
        [Header("音效设置")]
        public AudioClip playerHitSound;
        public AudioClip enemyHitSound;
        public AudioClip headshotSound;
        
        // 内部状态
        private AudioSource audioSource;
        private Camera playerCamera;
        
        void Start()
        {
            InitializeDamageSystem();
        }
        
        private void InitializeDamageSystem()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            
            playerCamera = Camera.main;
            if (playerCamera == null)
            {
                playerCamera = Object.FindObjectOfType<Camera>();
            }
            
            Debug.Log("Damage system initialized");
        }
        
        // 玩家受到伤害
        public void ApplyPlayerDamage(float damage, Vector3 hitPosition, bool isHeadshot = false)
        {
            float finalDamage = damage;
            if (isHeadshot)
            {
                finalDamage *= headshotMultiplier;
            }
            
            // 显示伤害指示器
            ShowDamageIndicator(finalDamage, hitPosition, playerDamageColor, "PLAYER");
            
            // 播放音效
            PlayDamageSound(playerHitSound);
            
            // 屏幕效果（可以添加屏幕震动、红色闪烁等）
            ScreenDamageEffect();
            
            Debug.Log($"Player took {finalDamage:F1} damage at {hitPosition}");
        }
        
        // 敌人受到伤害
        public void ApplyEnemyDamage(GameObject enemy, float damage, Vector3 hitPosition, bool isHeadshot = false)
        {
            float finalDamage = damage;
            if (isHeadshot)
            {
                finalDamage *= headshotMultiplier;
            }
            
            // 显示伤害指示器
            ShowDamageIndicator(finalDamage, hitPosition, enemyDamageColor, "ENEMY");
            
            // 播放音效
            if (isHeadshot)
            {
                PlayDamageSound(headshotSound);
            }
            else
            {
                PlayDamageSound(enemyHitSound);
            }
            
            // 对敌人造成伤害
            var enemyController = enemy.GetComponent<BasicEnemy>();
            if (enemyController != null)
            {
                enemyController.TakeDamage(finalDamage);
            }
            
            Debug.Log($"Enemy took {finalDamage:F1} damage at {hitPosition}");
        }
        
        // 显示伤害指示器
        private void ShowDamageIndicator(float damage, Vector3 position, Color color, string target)
        {
            if (damageIndicatorPrefab == null) return;
            
            // 创建伤害指示器
            GameObject indicator = Instantiate(damageIndicatorPrefab, position, Quaternion.identity);
            
            // 设置伤害文本
            var damageText = indicator.GetComponent<TextMeshPro>();
            if (damageText != null)
            {
                damageText.text = $"-{damage:F0}";
                damageText.color = color;
            }
            
            // 添加向上飘动效果
            var floatingDamage = indicator.AddComponent<FloatingDamage>();
            floatingDamage.Initialize(color, indicatorDuration);
            
            // 如果是敌人伤害，让指示器面向玩家
            if (target == "ENEMY" && playerCamera != null)
            {
                indicator.transform.rotation = Quaternion.LookRotation(indicator.transform.position - playerCamera.transform.position);
            }
        }
        
        // 播放伤害音效
        private void PlayDamageSound(AudioClip sound)
        {
            if (audioSource != null && sound != null)
            {
                audioSource.PlayOneShot(sound);
            }
        }
        
        // 屏幕伤害效果
        private void ScreenDamageEffect()
        {
            // 这里可以添加屏幕震动、红色闪烁等效果
            // 暂时只打印日志
            Debug.Log("Screen damage effect triggered");
        }
        
        // 检测头部射击
        public bool IsHeadshot(GameObject enemy, Vector3 hitPosition)
        {
            // 简单的头部检测 - 基于高度
            var enemyController = enemy.GetComponent<BasicEnemy>();
            if (enemyController != null)
            {
                Vector3 enemyTop = enemy.transform.position + Vector3.up * 2f; // 假设敌人高度2米
                float distanceToTop = Vector3.Distance(hitPosition, enemyTop);
                
                return distanceToTop < 0.5f; // 头部区域0.5米范围内
            }
            
            return false;
        }
        
        // 创建伤害指示器预制体（如果不存在）
        [ContextMenu("Create Damage Indicator Prefab")]
        public void CreateDamageIndicatorPrefab()
        {
            if (damageIndicatorPrefab != null) return;
            
            // 创建伤害指示器
            GameObject indicator = new GameObject("DamageIndicator");
            
            // 添加TextMeshPro组件
            var textMesh = indicator.AddComponent<TextMeshPro>();
            textMesh.text = "-25";
            textMesh.fontSize = 24;
            textMesh.color = Color.red;
            textMesh.alignment = TextAlignmentOptions.Center;
            textMesh.fontStyle = FontStyles.Bold;
            
            // 设置材质
            textMesh.fontMaterial = new Material(textMesh.font.material);
            
            // 保存为预制体
            string path = "Assets/Prefabs/UI/DamageIndicator.prefab";
            string directory = System.IO.Path.GetDirectoryName(path);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }
            
            #if UNITY_EDITOR
            UnityEditor.PrefabUtility.SaveAsPrefabAsset(indicator, path);
            DestroyImmediate(indicator);
            damageIndicatorPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
#endif
            
            Debug.Log("Damage indicator prefab created");
        }
    }
    
    // 飘动伤害效果组件
    public class FloatingDamage : MonoBehaviour
    {
        private Color color;
        private float duration;
        private float timer;
        private Vector3 startPosition;
        private TextMeshPro textMesh;
        
        public void Initialize(Color color, float duration)
        {
            this.color = color;
            this.duration = duration;
            this.timer = 0f;
            this.startPosition = transform.position;
            
            textMesh = GetComponent<TextMeshPro>();
            if (textMesh != null)
            {
                textMesh.color = color;
            }
        }
        
        void Update()
        {
            timer += Time.deltaTime;
            
            // 向上飘动
            float yOffset = timer * 2f; // 每秒向上2米
            transform.position = startPosition + Vector3.up * yOffset;
            
            // 淡出效果
            if (textMesh != null)
            {
                float alpha = Mathf.Lerp(1f, 0f, timer / duration);
                textMesh.color = new Color(color.r, color.g, color.b, alpha);
            }
            
            // 销毁
            if (timer >= duration)
            {
                Destroy(gameObject);
            }
        }
    }
}
