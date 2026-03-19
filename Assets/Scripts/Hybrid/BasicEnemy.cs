using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.ECS.Hybrid
{
    // 简化的基础敌人 - 重新设计的AI系统
    public class BasicEnemy : MonoBehaviour
    {
        [Header("敌人设置")]
        public float maxHealth = 100f;
        public float moveSpeed = 3f;
        public float chaseSpeed = 5f; // 追逐速度
        public float detectionRange = 8f; // 检测范围
        public float attackRange = 2f;
        public float attackDamage = 25f;
        public float attackCooldown = 2f;
        public float chaseDuration = 10f; // 追逐持续时间
        
        [Header("动画设置")]
        public Animator animator;
        public string moveAnimParam = "IsMoving";
        public string attackAnimParam = "Attack";
        
        // 内部状态
        private EnemyState currentState = EnemyState.Idle;
        private GameObject player;
        private LevelManager levelManager;
        private float currentHealth;
        private float nextAttackTime;
        private bool isDead = false;
        private float chaseTimer; // 追逐计时器
        private Vector3 originalPosition; // 原始位置（用于返回）
        
        // 敌人状态
        public enum EnemyState
        {
            Idle,     // 站立警戒
            Chase,    // 追逐
            Attack,   // 攻击
            Dead      // 死亡
        }
        
        void Start()
        {
            InitializeEnemy();
        }
        
        void Update()
        {
            if (isDead) return;
            
            // 获取玩家引用（如果还没有获取到）
            if (player == null)
            {
                FindPlayer();
            }
            
            // 更新状态机 - 敌人AI的核心逻辑
            UpdateStateMachine();
            
            // 更新动画 - 根据当前状态播放对应动画
            UpdateAnimations();
        }
        
        private void InitializeEnemy()
        {
            // 查找玩家（尝试多种方法）
            FindPlayer();
            levelManager = Object.FindObjectOfType<LevelManager>();
            
            // 初始化状态
            currentHealth = maxHealth;
            nextAttackTime = 0f;
            chaseTimer = 0f;
            originalPosition = transform.position; // 记录原始位置
            currentState = EnemyState.Idle; // 初始状态为站立警戒
            
            Debug.Log($"{gameObject.name} initialized with {currentHealth} health, Player: {(player != null ? player.name : "null")}");
        }
        
        private void FindPlayer()
        {
            // 方法1：通过标签查找
            player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Debug.Log($"{gameObject.name} found player by tag: {player.name}");
                return;
            }
            
            // 方法2：查找带有HybridPlayerController的对象
            var playerControllers = FindObjectsOfType<HybridPlayerController>();
            if (playerControllers.Length > 0)
            {
                player = playerControllers[0].gameObject;
                Debug.Log($"{gameObject.name} found player by controller: {player.name}");
                return;
            }
            
            // 方法3：查找名称包含"Player"的对象
            var playerObjects = GameObject.FindGameObjectsWithTag("Player");
            if (playerObjects.Length > 0)
            {
                player = playerObjects[0];
                Debug.Log($"{gameObject.name} found player by name: {player.name}");
                return;
            }
            
            Debug.LogWarning($"{gameObject.name} could not find player!");
        }
        
        private void UpdateStateMachine()
        {
            switch (currentState)
            {
                case EnemyState.Idle:
                    UpdateIdleState();
                    break;
                case EnemyState.Chase:
                    UpdateChaseState();
                    break;
                case EnemyState.Attack:
                    UpdateAttackState();
                    break;
                case EnemyState.Dead:
                    // 死亡状态不执行任何逻辑
                    break;
            }
            
            // 检测玩家
            CheckForPlayer();
        }
        
        private void UpdateIdleState()
        {
            // 站立警戒状态，不移动
            // 可以添加一些警戒动画或行为
            // 例如：左右观察、警戒姿态等
        }
        
        private void UpdateChaseState()
        {
            if (player == null) return;
            
            // 更新追逐计时器
            chaseTimer += Time.deltaTime;
            
            // 检查追逐时间是否结束
            if (chaseTimer >= chaseDuration)
            {
                // 返回站立警戒状态
                currentState = EnemyState.Idle;
                chaseTimer = 0f;
                return;
            }
            
            // 检查是否与玩家碰撞
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            if (distanceToPlayer <= 1.5f) // 碰撞距离阈值
            {
                // 与玩家碰撞，停止移动
                return;
            }
            
            // 面朝玩家方向
            FacePlayer();
            
            // 使用追逐速度追逐玩家
            MoveTowards(player.transform.position, chaseSpeed);
        }
        
        private void UpdateAttackState()
        {
            if (player == null) return;
            
            // 面朝玩家方向
            FacePlayer();
            
            // 检查攻击距离
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            if (distanceToPlayer > attackRange)
            {
                // 超出攻击范围，切换到追逐
                currentState = EnemyState.Chase;
            }
        }
        
        private void CheckForPlayer()
        {
            if (player == null)
            {
                return;
            }
            
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            
            // 检测玩家
            if (distanceToPlayer <= detectionRange)
            {
                // 如果从站立状态切换到追逐，重置计时器
                if (currentState == EnemyState.Idle)
                {
                    chaseTimer = 0f;
                }
                
                // 检查是否在攻击范围
                if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
                {
                    currentState = EnemyState.Attack;
                    AttackPlayer();
                }
                else
                {
                    currentState = EnemyState.Chase;
                }
            }
            else
            {
                // 玩家超出检测范围，返回到站立状态
                if (currentState == EnemyState.Chase || currentState == EnemyState.Attack)
                {
                    currentState = EnemyState.Idle;
                }
            }
        }
        
        private void MoveTowards(Vector3 target, float speed)
        {
            Vector3 moveDirection = (target - transform.position).normalized;
            moveDirection.y = 0; // 保持在地面上
            
            // 移动敌人
            transform.position += moveDirection * speed * Time.deltaTime;
        }
        
        private void FacePlayer()
        {
            if (player == null) return;
            
            // 计算朝向玩家的方向
            Vector3 directionToPlayer = (player.transform.position - transform.position).normalized;
            directionToPlayer.y = 0; // 保持在地面上
            
            // 旋转敌人朝向玩家
            if (directionToPlayer != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
            }
        }
        
        private void AttackPlayer()
        {
            if (player == null) return;
            
            nextAttackTime = Time.time + attackCooldown;
            
            // 对玩家造成伤害
            var playerController = player.GetComponent<HybridPlayerController>();
            if (playerController != null)
            {
                playerController.TakeDamage(attackDamage);
                Debug.Log($"Enemy attacked player for {attackDamage} damage");
            }
            
            // 播放攻击动画
            if (animator != null && animator.HasParameter(attackAnimParam))
            {
                animator.SetTrigger(attackAnimParam);
            }
            
            // 攻击结束后重置状态
            StartCoroutine(ResetAttackState());
        }
        
        private System.Collections.IEnumerator ResetAttackState()
        {
            yield return new WaitForSeconds(0.5f);
            
            // 如果玩家还在范围内，继续追逐
            if (player != null)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
                if (distanceToPlayer <= detectionRange && distanceToPlayer > attackRange)
                {
                    currentState = EnemyState.Chase;
                }
            }
        }
        
        private void UpdateAnimations()
        {
            if (animator == null) return;
            
            // 检查动画参数是否存在
            if (animator.HasParameter(moveAnimParam))
            {
                // 根据状态更新动画参数
                bool isMoving = (currentState == EnemyState.Chase);
                animator.SetBool(moveAnimParam, isMoving);
            }
        }
        
        public void TakeDamage(float damage)
        {
            if (isDead) return;
            
            currentHealth -= damage;
            
            Debug.Log($"Enemy took {damage} damage, health: {currentHealth}/{maxHealth}");
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        
        private void Die()
        {
            if (isDead) return;
            
            isDead = true;
            currentState = EnemyState.Dead;
            
            // 播放死亡动画
            if (animator != null && animator.HasParameter("Die"))
            {
                animator.SetTrigger("Die");
            }
            
            // 延迟回收敌人到对象池
            StartCoroutine(ReturnToPool());
            
            Debug.Log($"{gameObject.name} died!");
        }
        
        private System.Collections.IEnumerator ReturnToPool()
        {
            // 等待死亡动画播放完成
            yield return new WaitForSeconds(3f);
            
            // 查找对象池管理器
            EnemyPoolManager poolManager = FindObjectOfType<EnemyPoolManager>();
            if (poolManager != null)
            {
                poolManager.ReturnEnemy(gameObject);
            }
            else
            {
                // 如果没有对象池管理器，就销毁敌人
                Destroy(gameObject);
            }
        }
        
        // 重置敌人状态
        public void ResetEnemy()
        {
            // 重置生命值
            currentHealth = maxHealth;
            
            // 重置状态
            isDead = false;
            currentState = EnemyState.Idle;
            nextAttackTime = 0f;
            chaseTimer = 0f;
            
            // 重置动画
            if (animator != null)
            {
                animator.Rebind();
            }
            
            // 重新查找玩家
            FindPlayer();
            
            Debug.Log($"{gameObject.name} reset");
        }
        
        // 公共方法
        public float GetHealthPercentage()
        {
            return currentHealth / maxHealth;
        }
        
        // 显示调试信息
        void OnGUI()
        {
            if (!Application.isPlaying || isDead) return;
            
            // 显示敌人状态
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
            if (screenPos.z > 0)
            {
                GUILayout.BeginArea(new Rect(screenPos.x - 50, screenPos.y - 50, 100, 60));
                GUILayout.Label("Enemy", GUI.skin.box);
                GUILayout.Label($"State: {currentState}");
                GUILayout.Label($"HP: {GetHealthPercentage() * 100:F0}%");
                GUILayout.EndArea();
            }
        }
        
        void OnDrawGizmos()
        {
            // 绘制检测范围
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            
            // 绘制攻击范围
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            
            // 绘制当前状态
            Gizmos.color = GetStateColor();
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.5f);
        }
        
        private Color GetStateColor()
        {
            switch (currentState)
            {
                case EnemyState.Idle: return Color.green;
                case EnemyState.Chase: return Color.yellow;
                case EnemyState.Attack: return Color.red;
                case EnemyState.Dead: return Color.black;
                default: return Color.white;
            }
        }
    }
    

}
