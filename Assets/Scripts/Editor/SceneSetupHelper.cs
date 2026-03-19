using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;
using System.IO;

namespace Game.ECS.Hybrid
{
    // 场景设置助手 - 帮助创建和设置新场景
    public class SceneSetupHelper : MonoBehaviour
    {
        // 创建新的游戏场景
        [ContextMenu("Create New Game Scene")]
        public void CreateNewGameScene()
        {
            string scenePath = "Assets/Scenes/GameScene.unity";
            
            // 检查场景文件是否存在
            if (!File.Exists(scenePath))
            {
                // 创建新场景
                Scene newScene = SceneManager.CreateScene("GameScene");
                
                // 保存场景
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(newScene, scenePath);
                
                Debug.Log($"New scene created at: {scenePath}");
            }
            else
            {
                Debug.Log("Scene already exists. Loading existing scene.");
                SceneManager.LoadScene("GameScene");
            }
        }
        
        // 设置场景UI
        [ContextMenu("Setup Scene UI")]
        public void SetupSceneUI()
        {
            // 创建Canvas
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                canvas = new GameObject("Canvas");
                Canvas canvasComponent = canvas.AddComponent<Canvas>();
                canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.AddComponent<CanvasScaler>();
                canvas.AddComponent<GraphicRaycaster>();
            }
            
            // 创建主菜单面板
            CreateMainMenuPanel(canvas);
            
            // 创建战斗准备面板
            CreateReadyPanel(canvas);
            
            // 创建暂停面板
            CreatePausePanel(canvas);
            
            // 创建GameUI管理器
            CreateGameUIManager();
            
            // 创建LevelManager
            CreateLevelManager();
            
            Debug.Log("Scene UI setup completed.");
        }
        
        private void CreateMainMenuPanel(GameObject canvas)
        {
            // 创建主菜单面板
            GameObject mainMenuPanel = GameObject.Find("MainMenuPanel");
            if (mainMenuPanel == null)
            {
                mainMenuPanel = new GameObject("MainMenuPanel");
                mainMenuPanel.transform.SetParent(canvas.transform);
                
                // 设置RectTransform
                RectTransform rectTransform = mainMenuPanel.AddComponent<RectTransform>();
                rectTransform.anchorMin = new Vector2(0, 0);
                rectTransform.anchorMax = new Vector2(1, 1);
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.sizeDelta = Vector2.zero;
                
                // 添加Image组件
                Image image = mainMenuPanel.AddComponent<Image>();
                image.color = new Color(0, 0, 0, 0.7f);
                
                // 创建游戏标题
                GameObject gameTitle = new GameObject("GameTitleText");
                gameTitle.transform.SetParent(mainMenuPanel.transform);
                TextMeshProUGUI titleText = gameTitle.AddComponent<TextMeshProUGUI>();
                titleText.text = "游戏标题";
                titleText.fontSize = 60;
                titleText.alignment = TextAlignmentOptions.Center;
                titleText.color = Color.white;
                
                RectTransform titleRect = titleText.GetComponent<RectTransform>();
                titleRect.anchorMin = new Vector2(0.5f, 0.7f);
                titleRect.anchorMax = new Vector2(0.5f, 0.7f);
                titleRect.pivot = new Vector2(0.5f, 0.5f);
                titleRect.anchoredPosition = Vector2.zero;
                
                // 创建开始游戏按钮
                GameObject startButton = new GameObject("StartGameButton");
                startButton.transform.SetParent(mainMenuPanel.transform);
                Button button = startButton.AddComponent<Button>();
                
                // 创建按钮文本
                GameObject buttonText = new GameObject("Text");
                buttonText.transform.SetParent(startButton.transform);
                TextMeshProUGUI buttonTextComponent = buttonText.AddComponent<TextMeshProUGUI>();
                buttonTextComponent.text = "开始游戏";
                buttonTextComponent.fontSize = 30;
                buttonTextComponent.alignment = TextAlignmentOptions.Center;
                buttonTextComponent.color = Color.white;
                
                RectTransform buttonRect = startButton.GetComponent<RectTransform>();
                buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
                buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
                buttonRect.pivot = new Vector2(0.5f, 0.5f);
                buttonRect.anchoredPosition = Vector2.zero;
                buttonRect.sizeDelta = new Vector2(200, 60);
            }
        }
        
        private void CreateReadyPanel(GameObject canvas)
        {
            // 创建战斗准备面板
            GameObject readyPanel = GameObject.Find("ReadyPanel");
            if (readyPanel == null)
            {
                readyPanel = new GameObject("ReadyPanel");
                readyPanel.transform.SetParent(canvas.transform);
                readyPanel.SetActive(false);
                
                // 设置RectTransform
                RectTransform rectTransform = readyPanel.AddComponent<RectTransform>();
                rectTransform.anchorMin = new Vector2(0, 0);
                rectTransform.anchorMax = new Vector2(1, 1);
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.sizeDelta = Vector2.zero;
                
                // 添加Image组件
                Image image = readyPanel.AddComponent<Image>();
                image.color = new Color(0, 0, 0, 0.7f);
                
                // 创建标题文本
                GameObject titleText = new GameObject("ReadyTitleText");
                titleText.transform.SetParent(readyPanel.transform);
                TextMeshProUGUI titleComponent = titleText.AddComponent<TextMeshProUGUI>();
                titleComponent.text = "战斗准备";
                titleComponent.fontSize = 60;
                titleComponent.alignment = TextAlignmentOptions.Center;
                titleComponent.color = Color.white;
                
                RectTransform titleRect = titleComponent.GetComponent<RectTransform>();
                titleRect.anchorMin = new Vector2(0.5f, 0.7f);
                titleRect.anchorMax = new Vector2(0.5f, 0.7f);
                titleRect.pivot = new Vector2(0.5f, 0.5f);
                titleRect.anchoredPosition = Vector2.zero;
                
                // 创建开始按钮
                GameObject startButton = new GameObject("ReadyStartButton");
                startButton.transform.SetParent(readyPanel.transform);
                Button button = startButton.AddComponent<Button>();
                
                // 创建按钮文本
                GameObject buttonText = new GameObject("Text");
                buttonText.transform.SetParent(startButton.transform);
                TextMeshProUGUI buttonTextComponent = buttonText.AddComponent<TextMeshProUGUI>();
                buttonTextComponent.text = "开始游戏";
                buttonTextComponent.fontSize = 30;
                buttonTextComponent.alignment = TextAlignmentOptions.Center;
                buttonTextComponent.color = Color.white;
                
                RectTransform buttonRect = startButton.GetComponent<RectTransform>();
                buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
                buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
                buttonRect.pivot = new Vector2(0.5f, 0.5f);
                buttonRect.anchoredPosition = Vector2.zero;
                buttonRect.sizeDelta = new Vector2(200, 60);
            }
        }
        
        private void CreatePausePanel(GameObject canvas)
        {
            // 创建暂停面板
            GameObject pausePanel = GameObject.Find("PausePanel");
            if (pausePanel == null)
            {
                pausePanel = new GameObject("PausePanel");
                pausePanel.transform.SetParent(canvas.transform);
                pausePanel.SetActive(false);
                
                // 设置RectTransform
                RectTransform rectTransform = pausePanel.AddComponent<RectTransform>();
                rectTransform.anchorMin = new Vector2(0, 0);
                rectTransform.anchorMax = new Vector2(1, 1);
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.sizeDelta = Vector2.zero;
                
                // 添加Image组件
                Image image = pausePanel.AddComponent<Image>();
                image.color = new Color(0, 0, 0, 0.7f);
                
                // 创建按钮容器
                GameObject buttonContainer = new GameObject("ButtonContainer");
                buttonContainer.transform.SetParent(pausePanel.transform);
                
                RectTransform containerRect = buttonContainer.AddComponent<RectTransform>();
                containerRect.anchorMin = new Vector2(0.5f, 0.5f);
                containerRect.anchorMax = new Vector2(0.5f, 0.5f);
                containerRect.pivot = new Vector2(0.5f, 0.5f);
                containerRect.anchoredPosition = Vector2.zero;
                containerRect.sizeDelta = new Vector2(200, 200);
                
                // 创建继续按钮
                CreateButton(buttonContainer, "ResumeButton", "继续", new Vector2(0, 60));
                
                // 创建重启按钮
                CreateButton(buttonContainer, "RestartButton", "重启", new Vector2(0, 0));
                
                // 创建退出按钮
                CreateButton(buttonContainer, "QuitButton", "退出", new Vector2(0, -60));
            }
        }
        
        private void CreateButton(GameObject parent, string name, string text, Vector2 position)
        {
            GameObject buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent.transform);
            Button button = buttonObj.AddComponent<Button>();
            
            // 创建按钮文本
            GameObject buttonText = new GameObject("Text");
            buttonText.transform.SetParent(buttonObj.transform);
            TextMeshProUGUI buttonTextComponent = buttonText.AddComponent<TextMeshProUGUI>();
            buttonTextComponent.text = text;
            buttonTextComponent.fontSize = 24;
            buttonTextComponent.alignment = TextAlignmentOptions.Center;
            buttonTextComponent.color = Color.white;
            
            RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0, 0);
            buttonRect.anchorMax = new Vector2(1, 0);
            buttonRect.pivot = new Vector2(0.5f, 0.5f);
            buttonRect.anchoredPosition = position;
            buttonRect.sizeDelta = new Vector2(0, 50);
        }
        
        private void CreateGameUIManager()
        {
            // 创建GameUI管理器
            GameObject gameUI = GameObject.Find("GameUI");
            if (gameUI == null)
            {
                gameUI = new GameObject("GameUI");
                gameUI.AddComponent<GameUI>();
                
                Debug.Log("GameUI created. Please manually assign UI references in the inspector.");
            }
            
            // 创建UIManager
            GameObject uiManager = GameObject.Find("UIManager");
            if (uiManager == null)
            {
                uiManager = new GameObject("UIManager");
                UIManager uiManagerScript = uiManager.AddComponent<UIManager>();
                
                // 设置UI引用
                uiManagerScript.mainMenuPanel = GameObject.Find("Canvas/MainMenuPanel");
                uiManagerScript.startGameButton = GameObject.Find("Canvas/MainMenuPanel/StartGameButton")?.GetComponent<Button>();
                uiManagerScript.gameTitleText = GameObject.Find("Canvas/MainMenuPanel/GameTitleText")?.GetComponent<TextMeshProUGUI>();
                
                uiManagerScript.readyPanel = GameObject.Find("Canvas/ReadyPanel");
                uiManagerScript.readyStartButton = GameObject.Find("Canvas/ReadyPanel/ReadyStartButton")?.GetComponent<Button>();
                uiManagerScript.readyTitleText = GameObject.Find("Canvas/ReadyPanel/ReadyTitleText")?.GetComponent<TextMeshProUGUI>();
                
                uiManagerScript.pausePanel = GameObject.Find("Canvas/PausePanel");
                uiManagerScript.resumeButton = GameObject.Find("Canvas/PausePanel/ButtonContainer/ResumeButton")?.GetComponent<Button>();
                uiManagerScript.restartButton = GameObject.Find("Canvas/PausePanel/ButtonContainer/RestartButton")?.GetComponent<Button>();
                uiManagerScript.quitButton = GameObject.Find("Canvas/PausePanel/ButtonContainer/QuitButton")?.GetComponent<Button>();
                
                Debug.Log("UIManager created and configured.");
            }
        }
        
        private void CreateLevelManager()
        {
            // 创建LevelManager
            GameObject levelManager = GameObject.Find("LevelManager");
            if (levelManager == null)
            {
                levelManager = new GameObject("LevelManager");
                levelManager.AddComponent<LevelManager>();
            }
        }
        
        // 加载游戏场景
        public static void LoadGameScene()
        {
            EditorSceneManager.LoadScene("GameScene");
        }
        
        // 退出游戏
        public static void QuitGame()
        {
            Application.Quit();
        }
    }
}
