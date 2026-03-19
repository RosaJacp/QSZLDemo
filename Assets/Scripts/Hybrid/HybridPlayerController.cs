using UnityEngine;

namespace Game.ECS.Hybrid
{
    // 混合方案：使用MonoBehaviour但采用ECS思想设计
    public class HybridPlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;
        public float sprintMultiplier = 1.5f;
        public float rotationSpeed = 10f;
        public bool rotateTowardsCamera = true; // 新增：是否朝向相机方向
        
        [Header("Player Stats")]
        public float maxHealth = 100f;
        public float currentHealth = 100f;
        
        [Header("Camera Settings")]
        public Transform cameraTransform;
        public float cameraDistance = 5f;
        public float cameraHeight = 2f;
        public float mouseSensitivity = 8f; // 增加默认灵敏度
        public float verticalSensitivity = 8f; // 垂直灵敏度
        public bool separateVerticalSensitivity = false; // 是否分离垂直灵敏度
        
        [Header("Flashlight Settings")]
        public GameObject flashlightPrefab;
        public bool flashlightEnabled = false;
        private Light flashlight;
        private Transform flashlightTransform;
        
        // ECS风格的组件数据
        private PlayerMovementData movement;
        private PlayerInputData input;
        private PlayerStateData state;
        private PlayerCameraData cameraData;
        
        // 物理相关
        private CharacterController characterController;
        private Vector3 velocity;
        private bool isGrounded;
        
        void Start()
        {
            // 获取组件
            characterController = GetComponent<CharacterController>();
            if (characterController == null)
                characterController = gameObject.AddComponent<CharacterController>();
                
            // 如果没有指定相机，创建默认相机
            if (cameraTransform == null)
            {
                GameObject cameraObj = new GameObject("PlayerCamera");
                cameraObj.transform.SetParent(transform);
                cameraObj.transform.localPosition = new Vector3(0, cameraHeight, -cameraDistance);
                cameraObj.transform.LookAt(transform.position + Vector3.up * cameraHeight);
                
                Camera camera = cameraObj.AddComponent<Camera>();
                cameraTransform = cameraObj.transform;
            }
            
            // 初始化移动数据
            movement = new PlayerMovementData
            {
                velocity = Vector3.zero,
                moveSpeed = this.moveSpeed,
                rotationSpeed = this.rotationSpeed,
                isGrounded = true
            };
            
            // 初始化输入数据
            input = new PlayerInputData
            {
                moveInput = Vector2.zero,
                lookInput = Vector2.zero,
                fireInput = false,
                sprintInput = false,
                reloadInput = false
            };
            
            state = new PlayerStateData
            {
                health = this.currentHealth,
                maxHealth = this.maxHealth,
                isAlive = true,
                respawnTime = 0f
            };
            
            // 初始化手电筒
            InitializeFlashlight();
            
            cameraData = new PlayerCameraData
            {
                offset = new Vector3(0, cameraHeight, -cameraDistance),
                distance = cameraDistance,
                height = cameraHeight,
                sensitivity = mouseSensitivity,
                verticalSensitivity = separateVerticalSensitivity ? verticalSensitivity : mouseSensitivity,
                currentRotation = Vector2.zero
            };
            
            // Debug.Log("Hybrid Player Controller initialized!");
        }
        
        void Update()
        {
            if (!state.isAlive) return;
            
            // 输入系统
            CollectInput();
            
            // 更新系统
            UpdateMovement();
            UpdateCamera();
            UpdateState();
            
            // 让手电筒跟随相机方向
            if (flashlightTransform != null && cameraTransform != null)
            {
                flashlightTransform.rotation = cameraTransform.rotation;
            }
            
            // 调试信息
            // if (Time.time % 1f < Time.deltaTime) // 每秒更新一次
            // {
            //     Debug.Log($"Hybrid Player - Position: {transform.position}, Health: {state.health}/{state.maxHealth}, Velocity: {movement.velocity}");
            // }
        }
        
        private void CollectInput()
        {
            input.moveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            input.lookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            input.fireInput = Input.GetMouseButton(0);
            input.sprintInput = Input.GetKey(KeyCode.LeftShift);
            input.reloadInput = Input.GetKey(KeyCode.R);
            
            // 手电筒开关
            if (Input.GetKeyDown(KeyCode.F))
            {
                ToggleFlashlight();
            }
        }
        
        private void UpdateMovement()
        {
            // 检查地面
            isGrounded = characterController.isGrounded;
            if (isGrounded && velocity.y < 0)
                velocity.y = -2f;
            
            // 计算移动方向（基于相机朝向）
            Vector3 moveDirection = new Vector3(input.moveInput.x, 0f, input.moveInput.y);
            
            // 将输入方向转换为世界坐标
            if (cameraTransform != null)
            {
                Quaternion cameraRotation = Quaternion.Euler(0, cameraTransform.eulerAngles.y, 0);
                moveDirection = cameraRotation * moveDirection;
            }
            moveDirection = moveDirection.normalized;
            
            // 应用速度
            float currentSpeed = input.sprintInput ? movement.moveSpeed * sprintMultiplier : movement.moveSpeed;
            Vector3 moveVector = moveDirection * currentSpeed;
            
            // 移动角色
            characterController.Move(moveVector * Time.deltaTime);
            
            // 更新玩家朝向（跟随相机）
            UpdatePlayerRotation();
            
            // 更新移动数据
            movement.velocity = moveVector;
            movement.isGrounded = characterController.isGrounded;
        }
        
        private void UpdatePlayerRotation()
        {
            if (!rotateTowardsCamera || cameraTransform == null) return;
            
            // 获取相机的水平朝向
            Vector3 cameraForward = cameraTransform.forward;
            cameraForward.y = 0; // 只保留水平方向
            cameraForward = cameraForward.normalized;
            
            // 如果玩家在移动，使用移动方向；否则使用相机方向
            Vector3 targetDirection;
            if (input.moveInput.magnitude > 0.1f)
            {
                // 使用移动方向
                Vector3 moveDirection = new Vector3(input.moveInput.x, 0f, input.moveInput.y);
                Quaternion cameraRotation = Quaternion.Euler(0, cameraTransform.eulerAngles.y, 0);
                targetDirection = cameraRotation * moveDirection;
                targetDirection = targetDirection.normalized;
            }
            else
            {
                // 使用相机朝向
                targetDirection = cameraForward;
            }
            
            // 平滑旋转到目标方向
            if (targetDirection.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        
        private void UpdateCamera()
        {
            // 如果有AdvancedAimingSystem，让它在控制相机
            var aimingSystem = GetComponent<AdvancedAimingSystem>();
            if (aimingSystem != null)
            {
                // 只更新相机旋转，位置由AdvancedAimingSystem控制
                UpdateCameraRotationOnly();
                return;
            }
            
            // 调试信息
            if (cameraTransform == null)
            {
                Debug.LogError("Camera Transform is null! Please assign it in the inspector.");
                return;
            }
            
            // 原有的完整相机控制逻辑
            UpdateCameraFull();
        }
        
        private void UpdateCameraRotationOnly()
        {
            // 只更新相机旋转，不更新位置
            if (cameraTransform == null) return;
            
            // 鼠标控制相机旋转 - 使用分离的灵敏度
            float horizontalSensitivity = cameraData.sensitivity;
            float verticalSensitivity = cameraData.verticalSensitivity;
            
            cameraData.currentRotation.x += input.lookInput.x * horizontalSensitivity * Time.deltaTime;
            cameraData.currentRotation.y -= input.lookInput.y * verticalSensitivity * Time.deltaTime;
            cameraData.currentRotation.y = Mathf.Clamp(cameraData.currentRotation.y, -80f, 80f);
            
            // 计算相机旋转
            Quaternion horizontalRotation = Quaternion.Euler(0, cameraData.currentRotation.x, 0);
            Quaternion verticalRotation = Quaternion.Euler(cameraData.currentRotation.y, 0, 0);
            Quaternion totalRotation = horizontalRotation * verticalRotation;
            
            // 只设置相机旋转，不设置位置
            cameraTransform.rotation = totalRotation;
        }
        
        private void UpdateCameraFull()
        {
            // 鼠标控制相机旋转 - 使用分离的灵敏度
            float horizontalSensitivity = cameraData.sensitivity;
            float verticalSensitivity = cameraData.verticalSensitivity;
            
            cameraData.currentRotation.x += input.lookInput.x * horizontalSensitivity * Time.deltaTime;
            cameraData.currentRotation.y -= input.lookInput.y * verticalSensitivity * Time.deltaTime;
            cameraData.currentRotation.y = Mathf.Clamp(cameraData.currentRotation.y, -80f, 80f);
            
            // 计算相机目标位置（玩家头顶）
            Vector3 targetPosition = transform.position + Vector3.up * cameraData.height;
            
            // 计算相机旋转
            Quaternion horizontalRotation = Quaternion.Euler(0, cameraData.currentRotation.x, 0);
            Quaternion verticalRotation = Quaternion.Euler(cameraData.currentRotation.y, 0, 0);
            Quaternion totalRotation = horizontalRotation * verticalRotation;
            
            // 计算相机偏移并应用旋转
            Vector3 offset = new Vector3(0, 0, -cameraData.distance);
            Vector3 rotatedOffset = totalRotation * offset;
            
            // 设置相机位置和朝向
            Vector3 finalPosition = targetPosition + rotatedOffset;
            cameraTransform.position = finalPosition;
            cameraTransform.rotation = totalRotation;
        }
        
        private void UpdateState()
        {
            // 简单的状态更新
            if (state.health <= 0)
            {
                state.isAlive = false;
                // Debug.Log("Player died!");
            }
        }
        
        private void InitializeFlashlight()
        {
            if (flashlightPrefab != null)
            {
                GameObject flashlightObj = Instantiate(flashlightPrefab, transform);
                flashlightObj.transform.localPosition = new Vector3(0.3f, 1.5f, 0.5f);
                flashlightObj.transform.localRotation = Quaternion.identity;
                flashlight = flashlightObj.GetComponent<Light>();
                flashlightTransform = flashlightObj.transform;
                flashlight.enabled = flashlightEnabled;
            }
            else
            {
                // 如果没有预制体，创建默认手电筒
                CreateDefaultFlashlight();
            }
        }
        
        private void CreateDefaultFlashlight()
        {
            GameObject flashlightObj = new GameObject("Flashlight");
            flashlightObj.transform.SetParent(transform);
            flashlightObj.transform.localPosition = new Vector3(0.3f, 1.5f, 0.5f);
            flashlightObj.transform.localRotation = Quaternion.identity;
            
            // 添加光源
            flashlight = flashlightObj.AddComponent<Light>();
            flashlight.type = LightType.Spot;
            flashlight.intensity = 1f;
            flashlight.range = 10f;
            flashlight.spotAngle = 45f;
            flashlight.color = Color.white;
            flashlight.enabled = flashlightEnabled;
            
            // 添加简单的手电筒模型
            GameObject lightModel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lightModel.transform.SetParent(flashlightObj.transform);
            lightModel.transform.localScale = new Vector3(0.1f, 0.1f, 0.3f);
            lightModel.transform.localPosition = new Vector3(0, 0, 0.15f);
            lightModel.transform.localRotation = Quaternion.Euler(90, 0, 0);
            
            flashlightTransform = flashlightObj.transform;
        }
        
        private void ToggleFlashlight()
        {
            if (flashlight != null)
            {
                flashlightEnabled = !flashlightEnabled;
                flashlight.enabled = flashlightEnabled;
            }
        }
        

        
        // 显示调试信息 - 暂时注释以清理UI
        /*
        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 10, 320, 350));
            GUILayout.Label("Hybrid Player Controller", GUI.skin.box);
            GUILayout.Label("WASD - Move");
            GUILayout.Label("Shift - Sprint");
            GUILayout.Label("Mouse - Look Around");
            GUILayout.Label("Left Click - Fire");
            GUILayout.Label("R - Reload");
            GUILayout.Label("F - Toggle Flashlight");
            GUILayout.Label($"Health: {state.health}/{state.maxHealth}");
            GUILayout.Label($"Position: {transform.position:F1}");
            GUILayout.Label($"Velocity: {movement.velocity:F1}");
            GUILayout.Label($"Grounded: {movement.isGrounded}");
            GUILayout.Label($"Sprinting: {input.sprintInput}");
            GUILayout.Label($"Mouse Input: {input.lookInput:F2}");
            GUILayout.Label($"Camera Rotation: {cameraData.currentRotation:F1}");
            GUILayout.Label($"Camera Connected: {(cameraTransform != null ? "Yes" : "NO!")}");
            GUILayout.EndArea();
        }
        */
        
        // 公共方法供外部系统调用
        public void TakeDamage(float damage)
        {
            state.health = Mathf.Max(0, state.health - damage);
            // Debug.Log($"Player took {damage} damage, remaining health: {state.health}");
        }
        
        public void Heal(float amount)
        {
            state.health = Mathf.Min(state.maxHealth, state.health + amount);
        }
        
        // 设置灵敏度的方法
        public void SetSensitivity(float horizontal, float vertical)
        {
            cameraData.sensitivity = horizontal; // 使用sensitivity而不是horizontalSensitivity
            cameraData.verticalSensitivity = vertical;
        }
        
        // 获取组件数据（供其他系统使用）
        public PlayerMovementData GetMovementData() => movement;
        public PlayerInputData GetInputData() => input;
        public PlayerStateData GetStateData() => state;
        public PlayerCameraData GetCameraData() => cameraData;
        
        // 获取生命值（供UI使用）
        public float GetHealth() => state.health;
        public float GetMaxHealth() => state.maxHealth;
    }
    
    // ECS风格的数据结构（作为普通类）
    [System.Serializable]
    public struct PlayerMovementData
    {
        public Vector3 velocity;
        public float moveSpeed;
        public float rotationSpeed;
        public bool isGrounded;
    }
    
    [System.Serializable]
    public struct PlayerInputData
    {
        public Vector2 moveInput;
        public Vector2 lookInput;
        public bool fireInput;
        public bool sprintInput;
        public bool reloadInput;
    }
    
    [System.Serializable]
    public struct PlayerStateData
    {
        public float health;
        public float maxHealth;
        public bool isAlive;
        public bool isAttacking;
        public bool isReloading;
        public float respawnTime;
    }
    
    [System.Serializable]
    public struct PlayerCameraData
    {
        public Vector3 offset;
        public float distance;
        public float height;
        public float sensitivity;
        public float verticalSensitivity; // 新增垂直灵敏度
        public Vector2 currentRotation;
    }
}
