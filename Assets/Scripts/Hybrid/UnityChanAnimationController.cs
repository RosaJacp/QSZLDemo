using UnityEngine;

namespace Game.ECS.Hybrid
{
    // Animator扩展方法
    public static class AnimatorExtensions
    {
        public static bool HasParameter(this Animator animator, string paramName)
        {
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == paramName)
                    return true;
            }
            return false;
        }
    }

    // Unity-chan! 动画控制器
    public class UnityChanAnimationController : MonoBehaviour
    {
        [Header("Animation Settings")]
        public float animationSpeed = 1f;
        public bool useRootMotion = false;
        
        [Header("Animation Parameters")]
        public string speedParam = "Speed";
        public string directionParam = "Direction";
        public string jumpParam = "Jump";
        public string restParam = "Rest";
        
        // 内部组件
        private Animator animator;
        private HybridPlayerController playerController;
        private HybridWeaponController weaponController;
        
        // 动画状态
        private float currentSpeed;
        private bool isAttacking;
        private bool isReloading;
        private bool isDead;
        
        void Start()
        {
            // 获取组件
            animator = GetComponent<Animator>();
            playerController = GetComponent<HybridPlayerController>();
            weaponController = GetComponentInChildren<HybridWeaponController>();
            
            // 检查并切换Animator控制器
            CheckAndSwitchAnimatorController();
            
            // 配置Animator
            if (animator != null)
            {
                animator.applyRootMotion = useRootMotion;
                animator.updateMode = AnimatorUpdateMode.Normal;
            }
            
            Debug.Log("Unity-chan Animation Controller initialized!");
        }
        
        private void CheckAndSwitchAnimatorController()
        {
            if (animator == null) return;
            
            // 检查当前Controller是否有必要的参数
            bool hasSpeed = animator.HasParameter("Speed");
            bool hasDirection = animator.HasParameter("Direction");
            
            if (!hasSpeed || !hasDirection)
            {
                Debug.LogWarning("Unity-chan! is using ARPose controller which doesn't have movement parameters.");
                Debug.LogWarning("Please manually switch to UnityChanLocomotions controller for movement animations.");
                Debug.LogWarning("Steps to fix:");
                Debug.LogWarning("1. Select the Player object");
                Debug.LogWarning("2. In the Animator component, click the Controller field");
                Debug.LogWarning("3. Select: UnityChanLocomotions");
                Debug.LogWarning("4. Path: Assets/unity-chan!/Unity-chan! Model/Art/Animations/Animators/UnityChanLocomotions.controller");
                
                // 临时禁用动画控制以避免错误
                this.enabled = false;
            }
            else
            {
                Debug.Log("Unity-chan! is using correct Locomotions controller!");
                
                // 禁用IdleChanger脚本，因为它不兼容Locomotions控制器
                DisableIdleChangerScript();
            }
        }
        
        private void DisableIdleChangerScript()
        {
            // 查找并禁用IdleChanger脚本
            var idleChanger = GetComponent<UnityChan.IdleChanger>();
            if (idleChanger != null)
            {
                idleChanger.enabled = false;
                Debug.Log("Disabled UnityChan.IdleChanger script (not compatible with Locomotions controller)");
            }
        }
        
        void Update()
        {
            if (animator == null) return;
            
            // 获取玩家状态
            if (playerController != null)
            {
                var movementData = playerController.GetMovementData();
                var inputData = playerController.GetInputData();
                var stateData = playerController.GetStateData();
                
                // 更新动画参数
                UpdateAnimationParameters(movementData, inputData, stateData);
            }
            
            // 获取武器状态
            if (weaponController != null)
            {
                var weaponState = weaponController.GetWeaponState();
                UpdateWeaponAnimations(weaponState);
            }
        }
        
        private void UpdateAnimationParameters(PlayerMovementData movement, PlayerInputData input, PlayerStateData state)
        {
            // 更新内部状态
            currentSpeed = input.moveInput.magnitude * movement.moveSpeed;
            isAttacking = state.isAttacking;
            isReloading = state.isReloading;
            isDead = !state.isAlive;
            
            // 设置Unity-chan!的动画参数（只设置存在的参数）
            SetFloat(speedParam, currentSpeed);
            SetFloat(directionParam, input.moveInput.x); // Unity-chan!使用Direction参数
            
            // 注意：Unity-chan!没有Grounded、Dead等参数，所以不设置
        }
        
        private void UpdateWeaponAnimations(WeaponState weaponState)
        {
            isAttacking = weaponState.isFiring;
            isReloading = weaponState.isReloading;
            
            // Unity-chan!没有Attack和Reload参数
            // 使用Rest参数作为换弹动画的临时解决方案
            SetBool(restParam, isReloading);
        }
        
        private void SetFloat(string paramName, float value)
        {
            if (animator != null && !string.IsNullOrEmpty(paramName))
            {
                // 检查参数是否存在
                if (animator.HasParameter(paramName))
                {
                    animator.SetFloat(paramName, value * animationSpeed);
                }
                else
                {
                    // 只有在调试模式下才显示警告
                    Debug.LogWarning($"Animator parameter '{paramName}' does not exist in Unity-chan! controller");
                }
            }
        }
        
        private void SetBool(string paramName, bool value)
        {
            if (animator != null && !string.IsNullOrEmpty(paramName))
            {
                // 检查参数是否存在，避免错误
                if (animator.HasParameter(paramName))
                {
                    animator.SetBool(paramName, value);
                }
                else
                {
                    // 只有在调试模式下才显示警告
                    Debug.LogWarning($"Animator parameter '{paramName}' does not exist in Unity-chan! controller");
                }
            }
        }
        
        // 公共方法供外部调用
        public void PlayAttackAnimation()
        {
            // Unity-chan!没有Attack参数，暂时不实现
        }
        
        public void PlayReloadAnimation()
        {
            // Unity-chan!没有Reload参数，使用Rest作为临时解决方案
            SetBool(restParam, true);
        }
        
        public void PlayDamageAnimation()
        {
            // Unity-chan!没有Damage参数，暂时不实现
        }
        
        public void PlayDeathAnimation()
        {
            // Unity-chan!没有Death参数，暂时不实现
        }
        
        public void StopReloadAnimation()
        {
            SetBool(restParam, false);
        }
        
        // 获取当前动画状态
        public float GetCurrentSpeed() => currentSpeed;
        public bool IsAttacking() => isAttacking;
        public bool IsReloading() => isReloading;
        public bool IsDead() => isDead;
        
        // 调试信息 - 暂时注释以清理UI
        /*
        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 320, 300, 220));
            GUILayout.Label("Unity-chan Animation Status", GUI.skin.box);
            GUILayout.Label($"Speed: {currentSpeed:F2}");
            GUILayout.Label($"Attacking: {isAttacking}");
            GUILayout.Label($"Reloading: {isReloading}");
            GUILayout.Label($"Dead: {isDead}");
            
            // 显示Unity-chan!实际参数值
            if (animator != null)
            {
                GUILayout.Space(10);
                GUILayout.Label("Unity-chan Parameters", GUI.skin.box);
                
                if (animator.HasParameter("Speed"))
                    GUILayout.Label($"Speed: {animator.GetFloat("Speed"):F2}");
                else
                    GUILayout.Label("Speed: NOT FOUND");
                    
                if (animator.HasParameter("Direction"))
                    GUILayout.Label($"Direction: {animator.GetFloat("Direction"):F2}");
                else
                    GUILayout.Label("Direction: NOT FOUND");
                    
                if (animator.HasParameter("Jump"))
                    GUILayout.Label($"Jump: {animator.GetBool("Jump")}");
                else
                    GUILayout.Label("Jump: NOT FOUND");
                    
                if (animator.HasParameter("Rest"))
                    GUILayout.Label($"Rest: {animator.GetBool("Rest")}");
                else
                    GUILayout.Label("Rest: NOT FOUND");
            }
            
            GUILayout.EndArea();
        }
        */
    }
}
