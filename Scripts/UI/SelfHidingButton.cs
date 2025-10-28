using UnityEngine;

public class SelfHidingButton : MonoBehaviour
{
    public TurnManager turnManager; // 只需要关联战斗管理器

    // 按钮点击后：自己隐藏 + 启动战斗
    public void OnClick()
    {
        gameObject.SetActive(false); // 隐藏自己（因为脚本挂在按钮上，gameObject就是按钮）
        turnManager.StartBattle();   // 启动战斗
    }
}