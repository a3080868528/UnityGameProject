using UnityEngine;

public class BattleStarter : MonoBehaviour
{
    public TurnManager turnManager;
    public GameObject startButton;

    public void OnStartButtonClick()
    {
        Debug.Log("===== 开始按钮点击事件已触发 ====="); // 新增日志，验证方法是否执行
        turnManager.StartBattle();
        startButton.SetActive(false);
    }
}