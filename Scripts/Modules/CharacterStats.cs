using UnityEngine;

[System.Serializable] // 确保打包时可序列化
public class CharacterStats : MonoBehaviour
{
    [Header("基础属性")]
    public int maxHealth = 100; // 最大生命值
    public int currentHealth;   // 当前生命值
    public int attackDamage = 20; // 攻击力

    void Start()
    {
        currentHealth = maxHealth; // 初始化生命值
        Debug.Log($"[角色初始化] {gameObject.name} 生命值设置为: {currentHealth}/{maxHealth}");
    }

    // 受伤害方法
    public void TakeDamage(int damage)
    {
        currentHealth = Mathf.Max(0, currentHealth - damage); // 生命值不低于0
        Debug.Log($"{gameObject.name} 受到 {damage} 点伤害，剩余生命值: {currentHealth}");

        if (currentHealth <= 0)
        {
            Debug.Log($"{gameObject.name} 已被击败！");
            // 可添加死亡逻辑（如隐藏角色、播放动画等）
        }
    }
}