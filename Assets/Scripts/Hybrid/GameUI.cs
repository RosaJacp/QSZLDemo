using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.ECS.Hybrid
{
    // 游戏UI系统 - 显示游戏状态和信息
    public class GameUI : MonoBehaviour
    {
        [Header("生命值显示")]
        public Slider healthSlider;
        public TextMeshProUGUI healthText;
        public Image healthFillImage;
        public Color healthHighColor = Color.green;
        public Color healthMediumColor = Color.yellow;
        public Color healthLowColor = Color.red;
        
        [Header("弹药显示")]
        public TextMeshProUGUI ammoText;
        public TextMeshProUGUI totalAmmoText;
        public Image ammoFillImage;
        
        [Header("游戏状态")]
        public TextMeshProUGUI killsText;
        public TextMeshProUGUI timeText;
        public TextMeshProUGUI gameStateText;
        
        [Header("准星")]
        public GameObject crosshairUI;
        public SimpleCrosshair crosshairScript;
        
        [Header("伤害指示器")]
        public Canvas damageCanvas;
        public Image damageIndicator;
        public float damageFadeSpeed = 2f;
        
        // 内部状态
        private LevelManager levelManager;
        private GameObject player;
        private HybridPlayerController playerController;
        private HybridWeaponController weaponController;
        private float damageAlpha = 0f;
        private int currentKills = 0;
        private float gameTime = 0f;
        
        void Start()
        {
            InitializeUI();
        }
        
        void Update()
        {
            UpdateUI();
            UpdateDamageIndicator();
        }
        
        private void InitializeUI()
        {
            // 查找游戏管理器
            levelManager = Object.FindObjectOfType<LevelManager>();
            
            // 查找玩家
            player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerController = player.GetComponent<HybridPlayerController>();
                weaponController = player.GetComponentInChildren<HybridWeaponController>();
            }
            
            // 初始化UI元素
            InitializeHealthUI();
            InitializeAmmoUI();
            InitializeGameUI();
            
            Debug.Log("Game UI initialized");
        }
        
        private void InitializeHealthUI()
        {
            if (healthSlider != null)
            {
                healthSlider.minValue = 0f;
                healthSlider.maxValue = 100f;
                healthSlider.value = 100f;
            }
            
            if (healthText != null)
            {
                healthText.text = "100/100";
            }
            
            if (healthFillImage != null)
            {
                healthFillImage.color = healthHighColor;
            }
        }
        
        private void InitializeAmmoUI()
        {
            if (ammoText != null)
            {
                ammoText.text = "30";
            }
            
            if (totalAmmoText != null)
            {
                totalAmmoText.text = "90";
            }
            
            if (ammoFillImage != null)
            {
                ammoFillImage.fillAmount = 1f;
            }
        }
        
        private void InitializeGameUI()
        {
            if (killsText != null)
            {
                killsText.text = "Kills: 0";
            }
            
            if (timeText != null)
            {
                timeText.text = "00:00";
            }
            
            if (gameStateText != null)
            {
                gameStateText.text = "Press Start Game";
            }
            
            if (crosshairUI != null)
            {
                crosshairUI.SetActive(true);
            }
        }
        
        private void UpdateUI()
        {
            UpdateHealthUI();
            UpdateAmmoUI();
            UpdateGameUI();
        }
        
        private void UpdateHealthUI()
        {
            if (playerController != null)
            {
                float currentHealth = playerController.GetHealth();
                float maxHealth = playerController.GetMaxHealth();
                
                // 更新滑块
                if (healthSlider != null)
                {
                    healthSlider.value = currentHealth;
                }
                
                // 更新文本
                if (healthText != null)
                {
                    healthText.text = $"{Mathf.Round(currentHealth)}/{maxHealth}";
                }
                
                // 更新颜色
                if (healthFillImage != null)
                {
                    float healthPercentage = currentHealth / maxHealth;
                    if (healthPercentage > 0.6f)
                    {
                        healthFillImage.color = healthHighColor;
                    }
                    else if (healthPercentage > 0.3f)
                    {
                        healthFillImage.color = healthMediumColor;
                    }
                    else
                    {
                        healthFillImage.color = healthLowColor;
                    }
                }
            }
        }
        
        private void UpdateAmmoUI()
        {
            if (weaponController != null)
            {
                var weaponState = weaponController.GetWeaponState();
                var weaponData = weaponController.GetWeaponData();
                
                // 更新弹药文本
                if (ammoText != null)
                {
                    ammoText.text = weaponState.currentAmmo.ToString();
                }
                
                if (totalAmmoText != null)
                {
                    totalAmmoText.text = weaponState.totalAmmo.ToString();
                }
                
                // 更新弹药填充
                if (ammoFillImage != null)
                {
                    ammoFillImage.fillAmount = (float)weaponState.currentAmmo / weaponData.magazineSize;
                }
            }
        }
        
        private void UpdateGameUI()
        {
            // 更新击杀数
            if (levelManager != null)
            {
                int kills = levelManager.enemiesKilled;
                if (killsText != null && kills != currentKills)
                {
                    currentKills = kills;
                    killsText.text = $"Kills: {kills}";
                }
            }
            
            // 更新游戏时间
            if (levelManager != null && levelManager.gameStarted)
            {
                gameTime += Time.deltaTime;
                if (timeText != null)
                {
                    int minutes = Mathf.FloorToInt(gameTime / 60f);
                    int seconds = Mathf.FloorToInt(gameTime % 60f);
                    timeText.text = $"{minutes:00}:{seconds:00}";
                }
            }
            
            // 更新游戏状态
            if (levelManager != null)
            {
                if (gameStateText != null)
                {
                    if (!levelManager.gameStarted)
                    {
                        gameStateText.text = "Press Start Game";
                    }
                    else
                    {
                        gameStateText.text = "In Progress";
                    }
                }
            }
        }
        
        private void UpdateDamageIndicator()
        {
            if (damageIndicator != null)
            {
                // 淡出伤害指示器
                if (damageAlpha > 0f)
                {
                    damageAlpha -= Time.deltaTime * damageFadeSpeed;
                    damageAlpha = Mathf.Max(0f, damageAlpha);
                    
                    Color color = damageIndicator.color;
                    color.a = damageAlpha;
                    damageIndicator.color = color;
                }
            }
        }
        
        // 显示伤害效果
        public void ShowDamageEffect()
        {
            if (damageIndicator != null)
            {
                damageAlpha = 0.5f;
                Color color = damageIndicator.color;
                color.a = damageAlpha;
                damageIndicator.color = color;
            }
        }
        
        // 显示击杀提示
        public void ShowKillNotification(string enemyType)
        {
            // 这里可以添加击杀提示UI
            Debug.Log($"Killed {enemyType}!");
        }
        
        // 显示拾取提示
        public void ShowPickupNotification(string pickupType, int amount)
        {
            // 这里可以添加拾取提示UI
            Debug.Log($"Picked up {amount} {pickupType}");
        }
        
        // 更新准星状态
        public void UpdateCrosshair(bool isAiming)
        {
            if (crosshairScript != null)
            {
                // 准星会根据瞄准状态自动更新
            }
        }
        
        // 显示游戏开始UI
        public void ShowGameStartUI()
        {
            if (gameStateText != null)
            {
                gameStateText.text = "Game Started!";
            }
        }
        
        // 显示游戏结束UI
        public void ShowGameOverUI(bool victory)
        {
            if (gameStateText != null)
            {
                gameStateText.text = victory ? "Victory!" : "Game Over";
            }
        }
        
        // 重置UI
        public void ResetUI()
        {
            currentKills = 0;
            gameTime = 0f;
            damageAlpha = 0f;
            
            InitializeHealthUI();
            InitializeAmmoUI();
            InitializeGameUI();
        }
        
        // 创建UI预制体工具
        [ContextMenu("Create UI Prefab")]
        public void CreateUIPrefab()
        {
            // 创建Canvas
            GameObject canvas = new GameObject("GameCanvas");
            Canvas canvasComponent = canvas.AddComponent<Canvas>();
            canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.AddComponent<CanvasScaler>();
            canvas.AddComponent<GraphicRaycaster>();
            
            // 创建健康条
            CreateHealthBar(canvas);
            
            // 创建弹药显示
            CreateAmmoDisplay(canvas);
            
            // 创建游戏状态
            CreateGameStatus(canvas);
            
            Debug.Log("UI Prefab created");
        }
        
        private void CreateHealthBar(GameObject parent)
        {
            GameObject healthPanel = new GameObject("HealthPanel");
            healthPanel.transform.SetParent(parent.transform);
            
            // 创建背景
            GameObject background = new GameObject("Background");
            background.transform.SetParent(healthPanel.transform);
            var bgImage = background.AddComponent<Image>();
            bgImage.color = new Color(0, 0, 0, 0.5f);
            
            // 创建填充条
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(healthPanel.transform);
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = Color.green;
            
            // 设置RectTransform
            var bgRect = background.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0, 1);
            bgRect.anchorMax = new Vector2(0, 1);
            bgRect.pivot = new Vector2(0, 1);
            bgRect.anchoredPosition = new Vector2(20, -20);
            bgRect.sizeDelta = new Vector2(200, 20);
            
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0, 0);
            fillRect.anchorMax = new Vector2(1, 1);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
        }
        
        private void CreateAmmoDisplay(GameObject parent)
        {
            GameObject ammoPanel = new GameObject("AmmoPanel");
            ammoPanel.transform.SetParent(parent.transform);
            
            // 创建弹药文本
            GameObject ammoTextObj = new GameObject("AmmoText");
            ammoTextObj.transform.SetParent(ammoPanel.transform);
            var ammoText = ammoTextObj.AddComponent<TextMeshProUGUI>();
            ammoText.text = "30/90";
            ammoText.fontSize = 18;
            ammoText.color = Color.white;
            
            // 设置位置
            var ammoRect = ammoTextObj.GetComponent<RectTransform>();
            ammoRect.anchorMin = new Vector2(1, 0);
            ammoRect.anchorMax = new Vector2(1, 0);
            ammoRect.pivot = new Vector2(1, 0);
            ammoRect.anchoredPosition = new Vector2(-20, 20);
        }
        
        private void CreateGameStatus(GameObject parent)
        {
            GameObject statusPanel = new GameObject("StatusPanel");
            statusPanel.transform.SetParent(parent.transform);
            
            // 创建状态文本
            GameObject statusTextObj = new GameObject("StatusText");
            statusTextObj.transform.SetParent(statusPanel.transform);
            var statusText = statusTextObj.AddComponent<TextMeshProUGUI>();
            statusText.text = "Press Start Game";
            statusText.fontSize = 24;
            statusText.color = Color.white;
            statusText.alignment = TextAlignmentOptions.Center;
            
            // 设置位置
            var statusRect = statusTextObj.GetComponent<RectTransform>();
            statusRect.anchorMin = new Vector2(0.5f, 0.5f);
            statusRect.anchorMax = new Vector2(0.5f, 0.5f);
            statusRect.pivot = new Vector2(0.5f, 0.5f);
            statusRect.anchoredPosition = Vector2.zero;
        }
    }
}
