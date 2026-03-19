using UnityEngine;
using UnityEngine.UI;

namespace Game.ECS.Hybrid
{
    // UGUI准星控制器
    public class UGUICrosshair : MonoBehaviour
    {
        [Header("Crosshair Elements")]
        public RectTransform crosshairLines;
        public RectTransform dot;
        
        [Header("Crosshair Settings")]
        public Color normalColor = Color.white;
        public Color aimingColor = Color.red;
        public float normalDotSize = 8f;
        public float aimingDotSize = 6f;
        public float crosshairLineLength = 20f;
        public float crosshairLineThickness = 2f;
        
        private Image dotImage;
        private Image[] lineImages;
        
        void Start()
        {
            // 获取组件
            dotImage = dot.GetComponent<Image>();
            
            // 获取十字线的Image组件
            lineImages = crosshairLines.GetComponentsInChildren<Image>();
            
            // 初始化准星状态
            SetNormalState();
            
            Debug.Log("UGUI Crosshair initialized!");
        }
        
        public void SetNormalState()
        {
            // 非瞄准模式：只显示点
            if (crosshairLines != null)
                crosshairLines.gameObject.SetActive(false);
            
            if (dot != null)
            {
                dot.gameObject.SetActive(true);
                // 设置点的大小
                dot.sizeDelta = new Vector2(normalDotSize, normalDotSize);
                // 设置颜色
                if (dotImage != null)
                    dotImage.color = normalColor;
            }
        }
        
        public void SetAimingState()
        {
            // 瞄准模式：显示十字
            if (crosshairLines != null)
                crosshairLines.gameObject.SetActive(true);
            
            if (dot != null)
            {
                dot.gameObject.SetActive(true);
                // 设置点的大小
                dot.sizeDelta = new Vector2(aimingDotSize, aimingDotSize);
                // 设置颜色
                if (dotImage != null)
                    dotImage.color = aimingColor;
            }
            
            // 设置十字线颜色
            if (lineImages != null)
            {
                foreach (var image in lineImages)
                {
                    if (image != null)
                        image.color = aimingColor;
                }
            }
        }
        
        public void SetVisible(bool visible)
        {
            if (dot != null)
                dot.gameObject.SetActive(visible);
            
            if (crosshairLines != null)
                crosshairLines.gameObject.SetActive(visible);
        }
    }
}
