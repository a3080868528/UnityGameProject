using UnityEngine;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor; // 编辑器环境需要的命名空间
#endif

public class TurnManager : MonoBehaviour
{
    [Header("角色引用")]
    public GameObject Player;
    public GameObject Enemy;

    private CharacterAction playerAction;
    private CharacterStats playerStats;
    private CharacterAction enemyAction;
    private CharacterStats enemyStats;

    void Start()
    {
        // 初始化角色组件（保持不变）
        if (Player == null || Enemy == null)
        {
            Debug.LogError("Player或Enemy未赋值！");
            return;
        }

        playerAction = Player.GetComponent<CharacterAction>();
        playerStats = Player.GetComponent<CharacterStats>();
        enemyAction = Enemy.GetComponent<CharacterAction>();
        enemyStats = Enemy.GetComponent<CharacterStats>();
    }

    // 供按钮调用的“开始战斗”方法
    public void StartBattle()
    {
        StartCoroutine(BattleLoop());
    }

    // 战斗循环逻辑
    IEnumerator BattleLoop()
    {
        Debug.Log("\n===== 战斗开始 =====");
        
        while (playerStats.currentHealth > 0 && enemyStats.currentHealth > 0)
        {
            // 玩家攻击
            Debug.Log("\n--- 玩家回合 ---");
            yield return StartCoroutine(playerAction.PerformAttack(Enemy));
            yield return new WaitForSeconds(0.5f);
            if (enemyStats.currentHealth <= 0) break;

            // 敌人攻击
            Debug.Log("\n--- 敌人回合 ---");
            yield return StartCoroutine(enemyAction.PerformAttack(Player));
            yield return new WaitForSeconds(0.5f);
        }

        Debug.Log("\n===== 战斗结束 =====");

        // 【核心添加】战斗结束后延迟1秒退出游戏（给玩家看结果的时间）
        yield return new WaitForSeconds(1f); 

        // 退出游戏逻辑（编辑器和打包后通用）
#if UNITY_EDITOR
        EditorApplication.isPlaying = false; // 编辑器中停止运行
#else
        Application.Quit(); // 打包后退出游戏
#endif
    }
}