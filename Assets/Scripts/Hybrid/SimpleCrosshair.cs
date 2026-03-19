using UnityEngine;

namespace Game.ECS.Hybrid
{
    // 简单的十字准星控制器
    public class SimpleCrosshair : MonoBehaviour
    {
        [Header("Crosshair Settings")]
        public Color crosshairColor = Color.red;
        public float crosshairSize = 20f;
        public float crosshairThickness = 3f;
        public bool showCrosshair = true;
        public bool showDot = true;
        public float dotSize = 4f;
        
        [Header("Dynamic Settings")]
        public bool dynamicSize = false;
        public float movementSpeed = 5f;
        public float maxSize = 30f;
        public float minSize = 15f;
        
        private Camera playerCamera;
        private float currentSize;
        private Vector3 lastPosition;
        private float currentSpeed;
        
        void Start()
        {
            // 获取相机
            playerCamera = GetComponent<Camera>();
            if (playerCamera == null)
                playerCamera = Camera.main;
                
            currentSize = crosshairSize;
            
            Debug.Log($"Simple Crosshair initialized! Camera: {(playerCamera != null ? playerCamera.name : "NOT FOUND")}, ShowCrosshair: {showCrosshair}, ShowDot: {showDot}");
        }
        
        void Update()
        {
            if (!showCrosshair) return;
            
            // 计算移动速度
            if (dynamicSize)
            {
                CalculateMovementSpeed();
                UpdateCrosshairSize();
            }
        }
        
        void CalculateMovementSpeed()
        {
            Vector3 currentPosition = playerCamera != null ? playerCamera.transform.position : Vector3.zero;
            currentSpeed = Vector3.Distance(currentPosition, lastPosition) / Time.deltaTime;
            lastPosition = currentPosition;
        }
        
        void UpdateCrosshairSize()
        {
            // 根据移动速度调整准星大小
            float targetSize = minSize;
            if (currentSpeed > movementSpeed)
            {
                targetSize = Mathf.Lerp(minSize, maxSize, currentSpeed / movementSpeed);
            }
            
            currentSize = Mathf.Lerp(currentSize, targetSize, Time.deltaTime * 10f);
        }
        
        void OnGUI()
        {
            if (playerCamera == null) return;
            
            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0);
            
            // 使用动态大小
            float size = dynamicSize ? currentSize : crosshairSize;
            float thickness = crosshairThickness;
            
            // 绘制十字准星
            GUI.color = crosshairColor;
            
            // 绘制十字线
            if (showCrosshair)
            {
                // 水平线
                GUI.DrawTexture(new Rect(
                    screenCenter.x - size / 2f, 
                    screenCenter.y - thickness / 2f, 
                    size, 
                    thickness
                ), Texture2D.whiteTexture);
                
                // 垂直线
                GUI.DrawTexture(new Rect(
                    screenCenter.x - thickness / 2f, 
                    screenCenter.y - size / 2f, 
                    thickness, 
                    size
                ), Texture2D.whiteTexture);
            }
            
            // 中心点
            if (showDot)
            {
                GUI.DrawTexture(new Rect(
                    screenCenter.x - dotSize / 2f, 
                    screenCenter.y - dotSize / 2f, 
                    dotSize, 
                    dotSize
                ), Texture2D.whiteTexture);
            }
            
            GUI.color = Color.white;
        }
        
        // 公共方法
        public void SetCrosshairColor(Color color)
        {
            crosshairColor = color;
        }
        
        public void SetCrosshairSize(float size)
        {
            crosshairSize = size;
            currentSize = size;
        }
        
        public void ShowCrosshair(bool show)
        {
            showCrosshair = show;
        }
        
        public void SetDynamic(bool dynamic)
        {
            dynamicSize = dynamic;
        }
        
        public void SetShowCrosshairLines(bool show)
        {
            showCrosshair = show;
        }
        
        public void SetShowDot(bool show)
        {
            showDot = show;
        }
    }
}
