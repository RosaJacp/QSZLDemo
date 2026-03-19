using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace Game.ECS.Hybrid
{
    // UI管理器 - 处理菜单和场景切换
    public class UIManager : MonoBehaviour
    {
        [Header("主菜单")]
        public GameObject mainMenuPanel;
        public Button startGameButton;
        public TextMeshProUGUI gameTitleText;
        
        [Header("战斗准备")]
        public GameObject readyPanel;
        public Button readyStartButton;
        public TextMeshProUGUI readyTitleText;
        
        [Header("暂停菜单")]
        public GameObject pausePanel;
        public Button resumeButton;
        public Button restartButton;
        public Button quitButton;
        
        [Header("游戏HUD")]
        public GameObject gameHUDPanel;
        
        [Header("场景设置")]
        public string gameSceneName = "BattlefieldScene";
        public string mainMenuSceneName = "MainMenuScene";
        
        [Header("调试设置")]
        public bool lockCursor = true; // 控制是否锁定鼠标
        
        // 单例模式
        public static UIManager Instance { get; private set; }
        
        // 游戏状态
        private bool isPaused = false;
        private bool isInMainMenu = true;
        
        void Awake()
        {
            // 单例模式
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        void Start()
        {
            InitializeUI();
            BindButtonEvents();
        }
        
        void Update()
        {
            // 处理ESC键
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }
        
        // 初始化UI
        private void InitializeUI()
        {
            // 默认显示主菜单
            ShowMainMenu();
        }
        
        // 绑定按钮事件
        private void BindButtonEvents()
        {
            // 主菜单按钮
            if (startGameButton != null)
            {
                startGameButton.onClick.RemoveAllListeners();
                startGameButton.onClick.AddListener(OnStartGameClick);
            }
            
            // 准备界面按钮
            if (readyStartButton != null)
            {
                readyStartButton.onClick.RemoveAllListeners();
                readyStartButton.onClick.AddListener(OnReadyStartClick);
            }
            
            // 暂停菜单按钮
            if (resumeButton != null)
            {
                resumeButton.onClick.RemoveAllListeners();
                resumeButton.onClick.AddListener(OnResumeClick);
            }
            
            if (restartButton != null)
            {
                restartButton.onClick.RemoveAllListeners();
                restartButton.onClick.AddListener(OnRestartClick);
            }
            
            if (quitButton != null)
            {
                quitButton.onClick.RemoveAllListeners();
                quitButton.onClick.AddListener(OnQuitClick);
            }
        }
        
        // 显示主菜单
        public void ShowMainMenu()
        {
            isInMainMenu = true;
            
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            if (readyPanel != null) readyPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameHUDPanel != null) gameHUDPanel.SetActive(false);
            
            // 解锁鼠标并显示
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            Time.timeScale = 1f;
        }
        
        // 显示准备界面
        public void ShowReadyPanel()
        {
            isInMainMenu = false;
            
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (readyPanel != null) readyPanel.SetActive(true);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameHUDPanel != null) gameHUDPanel.SetActive(false);
            
            // 解锁鼠标并显示
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        // 显示游戏HUD
        public void ShowGameHUD()
        {
            isInMainMenu = false;
            
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (readyPanel != null) readyPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameHUDPanel != null) gameHUDPanel.SetActive(true);
            
            // 锁定鼠标到屏幕中央并隐藏（如果启用）
            if (lockCursor)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
        
        // 切换暂停状态
        public void TogglePause()
        {
            if (isInMainMenu) return;
            
            isPaused = !isPaused;
            
            if (isPaused)
            {
                ShowPauseMenu();
            }
            else
            {
                HidePauseMenu();
            }
        }
        
        // 显示暂停菜单
        public void ShowPauseMenu()
        {
            isPaused = true;
            
            if (pausePanel != null) pausePanel.SetActive(true);
            if (gameHUDPanel != null) gameHUDPanel.SetActive(false);
            
            // 解锁鼠标并显示
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            Time.timeScale = 0f;
        }
        
        // 隐藏暂停菜单
        public void HidePauseMenu()
        {
            isPaused = false;
            
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameHUDPanel != null) gameHUDPanel.SetActive(true);
            
            // 锁定鼠标到屏幕中央并隐藏（如果启用）
            if (lockCursor)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            
            Time.timeScale = 1f;
        }
        
        // 按钮事件处理
        private void OnStartGameClick()
        {
            Debug.Log("Start Game clicked");
            ShowReadyPanel();
        }
        
        private void OnReadyStartClick()
        {
            Debug.Log("Ready Start clicked");
            LoadGameScene();
        }
        
        private void OnResumeClick()
        {
            Debug.Log("Resume clicked");
            HidePauseMenu();
        }
        
        private void OnRestartClick()
        {
            Debug.Log("Restart clicked");
            RestartGame();
        }
        
        private void OnQuitClick()
        {
            Debug.Log("Quit clicked");
            QuitGame();
        }
        
        // 加载游戏场景
        public void LoadGameScene()
        {
            Debug.Log($"Loading scene: {gameSceneName}");
            
            // 显示游戏HUD
            ShowGameHUD();
            
            // 加载场景
            if (SceneManager.GetSceneByName(gameSceneName).isLoaded)
            {
                Debug.Log($"Scene {gameSceneName} is already loaded");
            }
            else
            {
                SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
            }
        }
        
        // 重启游戏
        public void RestartGame()
        {
            Time.timeScale = 1f;
            string currentScene = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentScene);
        }
        
        // 退出游戏
        public void QuitGame()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
        
        // 公共方法：手动设置UI引用
        public void SetMainMenuReferences(GameObject panel, Button startButton, TextMeshProUGUI titleText)
        {
            mainMenuPanel = panel;
            startGameButton = startButton;
            gameTitleText = titleText;
            BindButtonEvents();
        }
        
        public void SetReadyPanelReferences(GameObject panel, Button startButton, TextMeshProUGUI titleText)
        {
            readyPanel = panel;
            readyStartButton = startButton;
            readyTitleText = titleText;
            BindButtonEvents();
        }
        
        public void SetPausePanelReferences(GameObject panel, Button resume, Button restart, Button quit)
        {
            pausePanel = panel;
            resumeButton = resume;
            restartButton = restart;
            quitButton = quit;
            BindButtonEvents();
        }
    }
}
