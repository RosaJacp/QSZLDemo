using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.ECS.Hybrid
{
    // 简化检查点 - 只控制敌人刷新，无视觉效果
    public class SimpleCheckpoint : MonoBehaviour
    {
        [Header("检查点设置")]
        public float triggerRadius = 3f;
        public bool isActivated = false;
        
        // 内部状态
        private LevelManager levelManager;
        
        void Start()
        {
            InitializeCheckpoint();
        }
        
        void Update()
        {
            CheckPlayerPresence();
        }
        
        private void InitializeCheckpoint()
        {
            // 查找LevelManager
            levelManager = Object.FindObjectOfType<LevelManager>();
            
            // 初始状态下禁用敌人刷新
            if (levelManager != null)
            {
                // 新的LevelManager不需要这个方法，检查点通过后自动启用
                Debug.Log("Simple checkpoint initialized - Enemy spawning will be enabled after checkpoint pass");
            }
            
            // 设置为触发器
            SphereCollider trigger = GetComponent<SphereCollider>();
            if (trigger == null)
            {
                trigger = gameObject.AddComponent<SphereCollider>();
            }
            trigger.isTrigger = true;
            trigger.radius = triggerRadius;
            
            // 确保没有视觉效果
            RemoveVisualComponents();
            
            Debug.Log("Simple checkpoint initialized - Enemy spawning disabled");
        }
        
        private void RemoveVisualComponents()
        {
            // 移除所有渲染器
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                Object.DestroyImmediate(renderer.gameObject);
            }
            
            // 移除刚体
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                Object.DestroyImmediate(rb);
            }
        }
        
        private void CheckPlayerPresence()
        {
            if (isActivated) return;
            
            // 查找玩家
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
            
            // 检查玩家是否在触发范围内
            float distance = Vector3.Distance(transform.position, player.transform.position);
            
            if (distance <= triggerRadius)
            {
                ActivateCheckpoint();
            }
        }
        
        private void ActivateCheckpoint()
        {
            if (isActivated) return;
            
            isActivated = true;
            
            // 启用敌人刷新
            if (levelManager != null)
            {
                // 新的LevelManager通过检查点自动启用，不需要手动调用
                Debug.Log("Simple checkpoint activated - Enemy spawning will be handled by LevelManager");
            }
            
            // 销毁检查点对象（一次性使用）
            Object.DestroyImmediate(gameObject);
        }
        
        void OnTriggerEnter(Collider other)
        {
            if (isActivated) return;
            
            // 检查是否是玩家
            if (other.CompareTag("Player"))
            {
                ActivateCheckpoint();
            }
        }
        
        void OnDrawGizmos()
        {
            // 绘制触发范围（仅在编辑器中可见）
            Gizmos.color = isActivated ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(transform.position, triggerRadius);
            
            // 绘制检查点位置（仅在编辑器中可见）
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.5f);
        }
        
        void OnDrawGizmosSelected()
        {
            // 选中时绘制更详细的信息
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, triggerRadius);
            
            // 绘制方向指示
            Gizmos.color = Color.white;
            Gizmos.DrawRay(transform.position, transform.forward * 2f);
        }
    }
}
