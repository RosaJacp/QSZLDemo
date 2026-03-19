using UnityEngine;

namespace Game.ECS.Hybrid
{
    // Unity-chan!脚本清理器 - 禁用冲突的自带脚本
    public class UnityChanScriptCleaner : MonoBehaviour
    {
        [Header("Unity-chan! Script Settings")]
        public bool disableUnityChanScripts = true;
        public bool disableCameraScript = true;
        public bool disableControlScript = true;
        public bool disableIdleChanger = true;
        public bool disableFaceUpdate = true;
        public bool disableIKScripts = true;
        
        void Start()
        {
            if (disableUnityChanScripts)
            {
                DisableUnityChanScripts();
            }
        }
        
        private void DisableUnityChanScripts()
        {
            // 禁用Unity-chan!自带的脚本
            DisableScript<UnityChan.ThirdPersonCamera>("ThirdPersonCamera", disableCameraScript);
            DisableScript<UnityChan.UnityChanControlScriptWithRgidBody>("UnityChanControlScriptWithRgidBody", disableControlScript);
            DisableScript<UnityChan.IdleChanger>("IdleChanger", disableIdleChanger);
            DisableScript<UnityChan.FaceUpdate>("FaceUpdate", disableFaceUpdate);
            DisableScript<UnityChan.IKCtrlRightHand>("IKCtrlRightHand", disableIKScripts);
            DisableScript<UnityChan.AutoBlink>("AutoBlink", true); // 总是禁用
            DisableScript<UnityChan.RandomWind>("RandomWind", true);
            
            // 特殊处理SpringBone相关脚本 - 先禁用再删除组件
            if (disableIKScripts)
            {
                DisableSpringBoneScripts();
            }
            
            Debug.Log("Unity-chan! scripts disabled to prevent conflicts with hybrid system");
        }
        
        private void DisableSpringBoneScripts()
        {
            // 查找所有SpringBone组件并禁用
            var springBones = GetComponentsInChildren<UnityChan.SpringBone>();
            var springColliders = GetComponentsInChildren<UnityChan.SpringCollider>();
            var springManagers = GetComponentsInChildren<UnityChan.SpringManager>();
            
            int disabledCount = 0;
            
            // 禁用SpringBone
            foreach (var bone in springBones)
            {
                if (bone != null)
                {
                    bone.enabled = false;
                    disabledCount++;
                }
            }
            
            // 禁用SpringCollider
            foreach (var collider in springColliders)
            {
                if (collider != null)
                {
                    collider.enabled = false;
                    disabledCount++;
                }
            }
            
            // 禁用SpringManager
            foreach (var manager in springManagers)
            {
                if (manager != null)
                {
                    manager.enabled = false;
                    disabledCount++;
                }
            }
            
            Debug.Log($"Disabled {disabledCount} SpringBone system components");
        }
        
        private void DisableScript<T>(bool disable) where T : MonoBehaviour
        {
            T scriptComponent = GetComponent<T>();
            if (scriptComponent != null)
            {
                scriptComponent.enabled = !disable;
                Debug.Log($"{typeof(T).Name} script {(disable ? "disabled" : "enabled")}");
            }
        }
        
        private void DisableScript<T>(string scriptName, bool disable) where T : MonoBehaviour
        {
            T scriptComponent = GetComponent<T>();
            if (scriptComponent != null)
            {
                scriptComponent.enabled = !disable;
                Debug.Log($"{scriptName} script {(disable ? "disabled" : "enabled")}");
            }
            else
            {
                // 尝试通过名称查找
                MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
                foreach (var script in scripts)
                {
                    if (script != null && script.GetType().Name == scriptName)
                    {
                        script.enabled = !disable;
                        Debug.Log($"{scriptName} script {(disable ? "disabled" : "enabled")}");
                        break;
                    }
                }
            }
        }
    }
}
