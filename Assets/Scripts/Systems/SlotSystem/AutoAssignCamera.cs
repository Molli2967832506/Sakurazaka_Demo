using UnityEngine;

public class AutoAssignCamera : MonoBehaviour
{
    void Awake()
    {
        // 获取自己身上的 Canvas 组件
        Canvas myCanvas = GetComponent<Canvas>();
        
        // 如果 Canvas 需要渲染摄像机，就自动把场景里的主摄像机抓过来填上！
        if (myCanvas != null)
        {
            myCanvas.worldCamera = Camera.main;
        }
    }
}