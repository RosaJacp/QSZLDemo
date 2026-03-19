using UnityEngine;

namespace Game.ECS.Hybrid
{
    // 高级瞄准系统
    public class AdvancedAimingSystem : MonoBehaviour
    {
        [Header("Aiming States")]
        public bool isAiming = false;
        public KeyCode aimKey = KeyCode.Mouse1; // 改为鼠标右键
        public KeyCode testAimKey = KeyCode.LeftAlt; // 临时测试按键
        public bool toggleAim = false; // true为切换式，false为按住式
        public bool useTestKey = false; // 改为false，使用鼠标右键
        public bool useDirectMouseCheck = true; // 直接检测鼠标按键
        
        [Header("Normal State Settings")]
        public float normalRotationSpeed = 5f; // 降低旋转速度
        public bool rotateToMovementInNormal = true;
        public bool rotateToCameraInNormal = false;
        
        [Header("Aiming State Settings")]
        public float aimingRotationSpeed = 8f; // 降低旋转速度
        public bool alwaysRotateToCameraWhenAiming = true;
        public float aimingFOV = 40f;
        public float normalFOV = 60f;
        public float fovTransitionSpeed = 8f; // 加快过渡速度
        
        [Header("Camera Settings")]
        public Camera playerCamera;
        public float normalCameraDistance = 5f;
        public float normalCameraHeight = 2.0f; // 相机高度
        public float normalCameraAngle = 30f; // 相机俯视角
        public float aimingCameraDistance = 2.0f;
        public float aimingCameraHeight = 1.5f;
        public float cameraTransitionSpeed = 10f; // 加快相机过渡速度
        public float shoulderOffset = 0.5f; // 越肩偏移量
        
        [Header("Mouse Sensitivity")]
        public float normalMouseSensitivity = 4f; // 降低鼠标灵敏度
        public float aimingMouseSensitivity = 2f; // 降低鼠标灵敏度
        public float normalVerticalSensitivity = 4f; // 降低垂直灵敏度
        public float aimingVerticalSensitivity = 1.5f;
        public bool separateVerticalSensitivity = true;
        
        [Header("Visual Settings")]
        public bool showAimUI = true;
        public Color normalCrosshairColor = Color.white;
        public Color aimingCrosshairColor = Color.red;
        
        // 内部组件
        private HybridPlayerController playerController;
        private HybridWeaponController weaponController;
        private UnityChanAnimationController animationController;
        private SimpleCrosshair crosshair;
        private UGUICrosshair uguiCrosshair;
        
        // 内部状态
        private float currentFOV;
        private float currentCameraDistance;
        private float currentHorizontalSensitivity;
        private float currentVerticalSensitivity;
        private bool wasAimingLastFrame;
        
        // 相机相关
        private Vector3 normalCameraOffset;
        private Vector3 aimingCameraOffset;
        
        void Start()
        {
            try
            {
                // 获取组件
                playerController = GetComponent<HybridPlayerController>();
                weaponController = GetComponentInChildren<HybridWeaponController>();
                animationController = GetComponent<UnityChanAnimationController>();
                
                // 获取相机
                if (playerCamera == null)
                    playerCamera = Camera.main;
                    
                // 初始化相机偏移
                normalCameraOffset = new Vector3(0, 1.2f, -normalCameraDistance);
                aimingCameraOffset = new Vector3(0.2f, 1.0f, -aimingCameraDistance);
                
                // 初始化状态
                currentFOV = normalFOV;
                currentCameraDistance = normalCameraDistance;
                currentHorizontalSensitivity = normalMouseSensitivity;
                currentVerticalSensitivity = separateVerticalSensitivity ? normalVerticalSensitivity : normalMouseSensitivity;
                
                // 禁用HybridPlayerController的旋转控制，避免冲突
                if (playerController != null)
                {
                    playerController.rotateTowardsCamera = false;
                }
                
                // 获取准星组件
                crosshair = GetComponent<SimpleCrosshair>();
                if (crosshair == null)
                {
                    crosshair = playerCamera.GetComponent<SimpleCrosshair>();
                }
                
                // 尝试获取UGUI准星组件
                uguiCrosshair = GetComponent<UGUICrosshair>();
                if (uguiCrosshair == null)
                {
                    uguiCrosshair = playerCamera.GetComponent<UGUICrosshair>();
                    if (uguiCrosshair == null)
                    {
                        // 尝试在Canvas中查找
                        Canvas canvas = FindObjectOfType<Canvas>();
                        if (canvas != null)
                        {
                            uguiCrosshair = canvas.GetComponentInChildren<UGUICrosshair>();
                        }
                    }
                }
                
                Debug.Log($"Advanced Aiming System - SimpleCrosshair found: {(crosshair != null ? "YES" : "NO")}");
                Debug.Log($"Advanced Aiming System - UGUICrosshair found: {(uguiCrosshair != null ? "YES" : "NO")}");
                
                // 初始化准星状态
                UpdateCrosshairState();
                
                Debug.Log("Advanced Aiming System initialized!");
                Debug.Log($"Initial aim state: {isAiming}");
                Debug.Log($"Player camera: {(playerCamera != null ? playerCamera.name : "NOT FOUND")}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error in AdvancedAimingSystem Start: {e.Message}");
                Debug.LogError(e.StackTrace);
                this.enabled = false;
            }
        }
        
        void Update()
        {
            if (!this.enabled) return;
            
            try
            {
                HandleAimingInput();
                UpdateAimingState();
                UpdateCrosshairState();
                UpdateCameraSettings();
                UpdatePlayerRotation();
                UpdateSensitivity();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error in AdvancedAimingSystem Update: {e.Message}");
                // 不禁用组件，只记录错误
            }
        }
        
        private void HandleAimingInput()
        {
            bool newAimState = false;
            
            if (useTestKey)
            {
                // 使用测试按键（LeftAlt）
                newAimState = Input.GetKey(testAimKey);
                if (newAimState != isAiming)
                {
                    isAiming = newAimState;
                    Debug.Log($"Test aim state changed: {isAiming} (Key: {testAimKey})");
                }
            }
            else
            {
                // 使用多种方法检测鼠标右键
                bool mouseButtonCheck = Input.GetMouseButton(1); // 鼠标右键按下
                bool keyCodeCheck = Input.GetKey(KeyCode.Mouse1); // KeyCode鼠标右键
                bool inputManagerCheck = Input.GetButton("Fire2"); // Input Manager的Fire2按钮
                
                // 使用任一方法检测右键
                newAimState = mouseButtonCheck || keyCodeCheck || inputManagerCheck;
                
                if (newAimState != isAiming)
                {
                    isAiming = newAimState;
                    Debug.Log($"Aim state changed: {isAiming}");
                    Debug.Log($"Mouse methods - Button: {mouseButtonCheck}, KeyCode: {keyCodeCheck}, InputManager: {inputManagerCheck}");
                }
            }
        }
        
        private void UpdateAimingState()
        {
            // 检测瞄准状态变化
            if (isAiming != wasAimingLastFrame)
            {
                OnAimingStateChanged();
                wasAimingLastFrame = isAiming;
            }
        }
        
        private void OnAimingStateChanged()
        {
            if (isAiming)
            {
                OnStartAiming();
            }
            else
            {
                OnStopAiming();
            }
        }
        
        private void OnStartAiming()
        {
            Debug.Log("Started aiming");
            
            // 通知动画控制器
            if (animationController != null)
            {
                // 可以添加瞄准动画
            }
            
            // 通知武器控制器
            if (weaponController != null)
            {
                // 可以添加瞄准精度提升等效果
            }
        }
        
        private void OnStopAiming()
        {
            Debug.Log("Stopped aiming");
        }
        
        private void UpdateCameraSettings()
        {
            if (playerCamera == null) return;
            
            try
            {
                // 平滑过渡FOV
                float targetFOV = isAiming ? aimingFOV : normalFOV;
                currentFOV = Mathf.Lerp(currentFOV, targetFOV, fovTransitionSpeed * Time.deltaTime);
                playerCamera.fieldOfView = currentFOV;
                
                // 平滑过渡相机距离
                float targetDistance = isAiming ? aimingCameraDistance : normalCameraDistance;
                currentCameraDistance = Mathf.Lerp(currentCameraDistance, targetDistance, cameraTransitionSpeed * Time.deltaTime);
                
                // 更新相机位置
                UpdateCameraPosition();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error in UpdateCameraSettings: {e.Message}");
            }
        }
        
        private void UpdateCameraPosition()
        {
            if (playerCamera == null || playerController == null) return;
            
            // 获取鼠标输入
            Vector2 mouseInput = playerController.GetInputData().lookInput;
            
            // 更新相机旋转（基于鼠标输入）
            var cameraData = playerController.GetCameraData();
            
            // 限制水平旋转，确保相机大致在玩家后方
            // 计算新的水平旋转
            float newHorizontalRotation = cameraData.currentRotation.x + mouseInput.x * currentHorizontalSensitivity * Time.deltaTime;
            
            // 确保相机始终在玩家后方（180度范围内）
            // 将旋转角度限制在90-270度之间，确保相机在玩家后方半球
            newHorizontalRotation = WrapAngle(newHorizontalRotation);
            if (newHorizontalRotation < 90f || newHorizontalRotation > 270f)
            {
                // 如果旋转到了前方，限制旋转速度
                cameraData.currentRotation.x += mouseInput.x * currentHorizontalSensitivity * 0.2f * Time.deltaTime;
            }
            else
            {
                // 在后方区域，正常旋转
                cameraData.currentRotation.x = newHorizontalRotation;
            }
            
            // 限制垂直旋转，确保相机在玩家上方
            // 垂直旋转限制在0到60度之间（玩家上方）
            cameraData.currentRotation.y -= mouseInput.y * currentVerticalSensitivity * Time.deltaTime;
            cameraData.currentRotation.y = Mathf.Clamp(cameraData.currentRotation.y, 0f, 60f);
            
            // 计算相机旋转
            Quaternion horizontalRotation = Quaternion.Euler(0, cameraData.currentRotation.x, 0);
            Quaternion verticalRotation = Quaternion.Euler(cameraData.currentRotation.y, 0, 0);
            Quaternion totalRotation = horizontalRotation * verticalRotation;
            
            // 计算目标位置
            Vector3 cameraPosition;
            
            if (isAiming)
            {
                // 越肩视角
                cameraPosition = CalculateShoulderViewPosition(horizontalRotation);
            }
            else
            {
                // 正常俯视视角
                cameraPosition = CalculateNormalViewPosition(horizontalRotation);
            }
            
            // 平滑过渡相机位置
            playerCamera.transform.position = Vector3.Lerp(
                playerCamera.transform.position,
                cameraPosition,
                cameraTransitionSpeed * Time.deltaTime
            );
            
            // 平滑过渡相机旋转
            playerCamera.transform.rotation = Quaternion.Slerp(
                playerCamera.transform.rotation,
                totalRotation,
                cameraTransitionSpeed * Time.deltaTime
            );
            
            // 更新武器朝向，使其指向准星方向
            UpdateWeaponAim(totalRotation * Vector3.forward);
        }
        
        private void UpdateWeaponAim(Vector3 aimDirection)
        {
            if (weaponController != null)
            {
                weaponController.UpdateWeaponAim(aimDirection);
            }
        }
        
        private Vector3 CalculateNormalViewPosition(Quaternion horizontalRotation)
        {
            // 计算正常状态的相机位置
            // 相机在xz平面上的圆形运动
            Vector3 offset = new Vector3(0, 0, -normalCameraDistance);
            Vector3 rotatedOffset = horizontalRotation * offset;
            
            // 计算最终位置
            Vector3 finalPosition = transform.position + rotatedOffset;
            
            // 固定y轴位置，只在xz平面做圆形运动
            finalPosition.y = transform.position.y + normalCameraHeight;
            
            return finalPosition;
        }
        
        private Vector3 CalculateShoulderViewPosition(Quaternion horizontalRotation)
        {
            // 计算越肩视角的相机位置
            // 固定在右肩上
            
            // 始终使用右肩偏移
            float shoulderSide = shoulderOffset;
            
            // 计算相机偏移
            Vector3 offset = new Vector3(shoulderSide, aimingCameraHeight, -aimingCameraDistance);
            Vector3 rotatedOffset = horizontalRotation * offset;
            
            // 计算最终位置
            Vector3 finalPosition = transform.position + rotatedOffset;
            
            // 固定y轴位置，只在xz平面移动
            finalPosition.y = transform.position.y + aimingCameraHeight;
            
            return finalPosition;
        }
        
        private void UpdatePlayerRotation()
        {
            if (playerController == null) return;
            
            Vector2 mouseInput = playerController.GetInputData().lookInput;
            Vector2 moveInput = playerController.GetInputData().moveInput;
            
            // 根据瞄准状态选择旋转策略
            if (isAiming)
            {
                // 瞄准状态：始终朝向相机方向
                RotateTowardsCameraDirection(aimingRotationSpeed);
            }
            else
            {
                // 正常状态：根据设置选择旋转策略
                if (rotateToMovementInNormal && moveInput.magnitude > 0.1f)
                {
                    RotateTowardsMovementDirection(normalRotationSpeed);
                }
                else if (rotateToCameraInNormal)
                {
                    RotateTowardsCameraDirection(normalRotationSpeed);
                }
            }
        }
        
        private void RotateTowardsCameraDirection(float rotationSpeed)
        {
            if (playerCamera == null) return;
            
            // 获取相机水平朝向
            Vector3 cameraForward = playerCamera.transform.forward;
            cameraForward.y = 0;
            cameraForward = cameraForward.normalized;
            
            // 旋转到相机方向
            if (cameraForward.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(cameraForward);
                
                // 计算当前旋转与目标旋转之间的角度差
                float angleDiff = Quaternion.Angle(transform.rotation, targetRotation);
                
                // 如果角度差过大，限制旋转速度
                float adjustedRotationSpeed = rotationSpeed;
                if (angleDiff > 90f)
                {
                    // 角度差过大，降低旋转速度
                    adjustedRotationSpeed = rotationSpeed * 0.5f;
                }
                else if (angleDiff > 135f)
                {
                    // 角度差非常大，进一步降低旋转速度
                    adjustedRotationSpeed = rotationSpeed * 0.25f;
                }
                
                // 平滑旋转到目标方向
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, adjustedRotationSpeed * Time.deltaTime);
            }
        }
        
        private void RotateTowardsMovementDirection(float rotationSpeed)
        {
            Vector2 moveInput = playerController.GetInputData().moveInput;
            
            if (moveInput.magnitude > 0.1f && playerCamera != null)
            {
                // 计算移动方向
                Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
                Quaternion cameraRotation = Quaternion.Euler(0, playerCamera.transform.eulerAngles.y, 0);
                Vector3 targetDirection = cameraRotation * moveDirection;
                targetDirection = targetDirection.normalized;
                
                // 旋转到移动方向
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        
        private void UpdateSensitivity()
        {
            if (playerController == null) return;
            
            // 根据瞄准状态更新灵敏度
            float targetHorizontalSensitivity = isAiming ? aimingMouseSensitivity : normalMouseSensitivity;
            float targetVerticalSensitivity = isAiming ? 
                (separateVerticalSensitivity ? aimingVerticalSensitivity : aimingMouseSensitivity) : 
                (separateVerticalSensitivity ? normalVerticalSensitivity : normalMouseSensitivity);
            
            // 平滑过渡灵敏度
            currentHorizontalSensitivity = Mathf.Lerp(currentHorizontalSensitivity, targetHorizontalSensitivity, 10f * Time.deltaTime);
            currentVerticalSensitivity = Mathf.Lerp(currentVerticalSensitivity, targetVerticalSensitivity, 10f * Time.deltaTime);
            
            // 更新玩家控制器的灵敏度
            playerController.SetSensitivity(currentHorizontalSensitivity, currentVerticalSensitivity);
        }
        
        // 公共方法
        public void SetAimingState(bool aiming)
        {
            isAiming = aiming;
        }
        
        // 辅助方法：将角度限制在0-360度范围内
        private float WrapAngle(float angle)
        {
            angle %= 360f;
            if (angle < 0f)
            {
                angle += 360f;
            }
            return angle;
        }
        
        public bool IsAiming() => isAiming;
        
        public float GetCurrentSensitivity() => currentHorizontalSensitivity;
        
        public float GetCurrentFOV() => currentFOV;
        
        private void UpdateCrosshairState()
        {
            // 处理UGUI准星
            if (uguiCrosshair != null)
            {
                if (isAiming)
                {
                    // 瞄准模式：显示十字
                    uguiCrosshair.SetAimingState();
                }
                else
                {
                    // 非瞄准模式：只显示点
                    uguiCrosshair.SetNormalState();
                }
            }
            // 处理传统准星（作为后备）
            else if (crosshair != null)
            {
                if (isAiming)
                {
                    // 瞄准模式：显示十字
                    crosshair.SetShowCrosshairLines(true);
                    crosshair.SetShowDot(true);
                    crosshair.SetCrosshairColor(aimingCrosshairColor);
                }
                else
                {
                    // 非瞄准模式：只显示点
                    crosshair.SetShowCrosshairLines(false);
                    crosshair.SetShowDot(true);
                    crosshair.SetCrosshairColor(normalCrosshairColor);
                }
            }
        }
        
        // 显示调试信息 - 暂时注释以清理UI
        /*
        void OnGUI()
        {
            if (!showAimUI) return;
            
            GUILayout.BeginArea(new Rect(Screen.width - 250, 10, 240, 150));
            GUILayout.Label("Aiming System", GUI.skin.box);
            GUILayout.Label($"State: {(isAiming ? "AIMING" : "NORMAL")}");
            GUILayout.Label($"FOV: {currentFOV:F1}°");
            GUILayout.Label($"Camera Distance: {currentCameraDistance:F1}");
            GUILayout.Label($"H Sensitivity: {currentHorizontalSensitivity:F1}");
            GUILayout.Label($"V Sensitivity: {currentVerticalSensitivity:F1}");
            GUILayout.Label($"Aim Key: {aimKey}");
            GUILayout.Label($"Mode: {(toggleAim ? "Toggle" : "Hold")}");
            GUILayout.EndArea();
            
            // 显示操作提示
            GUILayout.BeginArea(new Rect(Screen.width / 2f - 100, 10, 200, 80));
            if (useTestKey)
            {
                GUILayout.Label($"Hold {testAimKey} to Aim (TEST)", GUI.skin.box);
                GUILayout.Label("Test Mode Active");
            }
            else
            {
                GUILayout.Label("Hold Right Mouse to Aim", GUI.skin.box);
                GUILayout.Label("Mouse Right Button Test");
            }
            
            if (toggleAim)
            {
                GUILayout.Label("Toggle Mode");
            }
            else
            {
                GUILayout.Label("Hold Mode");
            }
            GUILayout.EndArea();
            
            // 添加鼠标状态调试
            if (!useTestKey && Time.frameCount % 60 == 0) // 每秒显示一次
            {
                GUILayout.BeginArea(new Rect(10, Screen.height - 200, 300, 120));
                GUILayout.Label("Mouse Debug Info", GUI.skin.box);
                GUILayout.Label($"GetMouseButton(0): {Input.GetMouseButton(0)}");
                GUILayout.Label($"GetMouseButton(1): {Input.GetMouseButton(1)}");
                GUILayout.Label($"GetMouseButton(2): {Input.GetMouseButton(2)}");
                GUILayout.Label($"GetKeyDown(Mouse1): {Input.GetKeyDown(KeyCode.Mouse1)}");
                GUILayout.Label($"GetKeyUp(Mouse1): {Input.GetKeyUp(KeyCode.Mouse1)}");
                GUILayout.Label($"GetKey(Mouse1): {Input.GetKey(KeyCode.Mouse1)}");
                GUILayout.Label($"GetButton(Fire1): {Input.GetButton("Fire1")}");
                GUILayout.Label($"GetButton(Fire2): {Input.GetButton("Fire2")}");
                GUILayout.Label($"GetButton(Fire3): {Input.GetButton("Fire3")}");
                GUILayout.Label($"Input.anyKey: {Input.anyKey}");
                GUILayout.Label($"Input.mousePresent: {Input.mousePresent}");
                GUILayout.Label($"isAiming: {isAiming}");
                GUILayout.EndArea();
            }
        }
        */
    }
}
