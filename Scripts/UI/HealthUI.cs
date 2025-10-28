using UnityEngine;
using TMPro; // 用于TextMeshPro

public class HealthUI : MonoBehaviour
{
    // 玩家和敌人的生命值文本（在Inspector中关联）
    public TextMeshProUGUI playerHealthText;
    public TextMeshProUGUI enemyHealthText;

    // 玩家和敌人的属性组件（关联CharacterStats）
    public CharacterStats playerStats;
    public CharacterStats enemyStats;

    // 每帧更新生命值显示
    void Update()
    {
        // 更新玩家生命值
        if (playerHealthText != null && playerStats != null)
        {
            playerHealthText.text = $"Player: {playerStats.currentHealth}/{playerStats.maxHealth}";
        }

        // 更新敌人生命值
        if (enemyHealthText != null && enemyStats != null)
        {
            enemyHealthText.text = $"Enemy: {enemyStats.currentHealth}/{enemyStats.maxHealth}";
        }
    }
}