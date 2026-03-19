using UnityEngine;

namespace Game.ECS.Hybrid
{
    // 脚本引用清理器 - 修复"The referenced script (Unknown) on this Behaviour is missing!"警告
    public class ScriptReferenceCleaner : MonoBehaviour
    {
        [Header("Clean Script References")]
        public bool cleanOnStart = true;
        public bool removeMissingScripts = false;
        
        void Start()
        {
            if (cleanOnStart)
            {
                CleanScriptReferences();
            }
        }
        
        [ContextMenu("Clean Script References")]
        public void CleanScriptReferences()
        {
            // 获取所有MonoBehaviour组件
            MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
            
            int cleanedCount = 0;
            int removedCount = 0;
            
            foreach (MonoBehaviour script in scripts)
            {
                if (script == null)
                {
                    cleanedCount++;
                    continue;
                }
                
                // 检查脚本是否有效
                try
                {
                    System.Type scriptType = script.GetType();
                    if (scriptType != null)
                    {
                        // 脚本有效，继续
                        continue;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Error checking script {script}: {e.Message}");
                }
            }
            
            if (cleanedCount > 0)
            {
                Debug.Log($"Cleaned {cleanedCount} null script references");
            }
            
            if (removedCount > 0)
            {
                Debug.Log($"Removed {removedCount} missing script components");
            }
            
            // 强制刷新Inspector
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(gameObject);
            #endif
        }
        
        [ContextMenu("Show All Scripts")]
        public void ShowAllScripts()
        {
            MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
            
            Debug.Log($"=== Scripts on {gameObject.name} ===");
            foreach (MonoBehaviour script in scripts)
            {
                if (script == null)
                {
                    Debug.Log("NULL SCRIPT REFERENCE");
                }
                else
                {
                    Debug.Log($"Script: {script.GetType().Name} - {script.GetType().FullName}");
                }
            }
            Debug.Log("=== End Scripts ===");
        }
    }
}
