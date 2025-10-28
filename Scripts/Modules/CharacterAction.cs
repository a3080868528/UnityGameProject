using UnityEngine;
using System.Collections;

[System.Serializable] // 确保打包时可序列化
public class CharacterAction : MonoBehaviour
{
    private CharacterStats _stats; // 引用属性组件
    private Vector3 _originalPosition; // 初始位置

    [Header("移动与攻击设置")]
    public float moveSpeed = 5f; // 移动速度
    public float attackDistance = 1f; // 攻击时与目标的距离

    void Awake()
    {
        // 获取自身的属性组件（必须挂载，否则报错）
        _stats = GetComponent<CharacterStats>();
        if (_stats == null)
        {
            Debug.LogError($"{gameObject.name} 未挂载 CharacterStats 组件！", this);
        }

        _originalPosition = transform.position; // 记录初始位置
        Debug.Log($"{gameObject.name} 初始位置已记录: {_originalPosition}");
    }

    // 执行攻击流程（协程：分步执行移动→攻击→返回）
    public IEnumerator PerformAttack(GameObject target)
    {
        // 检查目标有效性
        if (target == null)
        {
            Debug.LogError("攻击目标为空！", this);
            yield break;
        }

        CharacterStats targetStats = target.GetComponent<CharacterStats>();
        if (targetStats == null)
        {
            Debug.LogError($"目标 {target.name} 未挂载 CharacterStats 组件！", this);
            yield break;
        }

        // 1. 移动到攻击位置（目标附近，保持attackDistance距离）
        Vector3 attackPosition = GetAttackPosition(target.transform.position);
        while (Vector3.Distance(transform.position, attackPosition) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, attackPosition, moveSpeed * Time.deltaTime);
            yield return null; // 等待下一帧
        }

        // 2. 执行攻击
        Debug.Log($"{gameObject.name} 攻击 {target.name}，造成 {_stats.attackDamage} 点伤害！");
        targetStats.TakeDamage(_stats.attackDamage);
        yield return new WaitForSeconds(0.2f); // 攻击后停顿0.2秒

        // 3. 返回初始位置
        while (Vector3.Distance(transform.position, _originalPosition) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, _originalPosition, moveSpeed * Time.deltaTime);
            yield return null; // 等待下一帧
        }

        Debug.Log($"{gameObject.name} 攻击流程结束，返回初始位置");
    }

    // 计算攻击位置（目标位置 - 方向向量 * 攻击距离）
    private Vector3 GetAttackPosition(Vector3 targetPos)
    {
        Vector3 direction = (transform.position - targetPos).normalized; // 从目标指向自身的方向
        return targetPos + direction * attackDistance; // 目标附近的安全位置
    }
}