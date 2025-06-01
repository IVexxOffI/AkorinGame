using UnityEngine;
using UnityEngine.UI;

public class PlayerCombat : MonoBehaviour
{
    [Header("Обязательные ссылки")]
    [SerializeField] private AbilitySystem abilitySystem;
    [SerializeField] private Animator animator;

    [Header("Настройки")]
    public float attackCooldown = 1f;
    private float lastAttackTime;

    public void Attack()
    {
        lastAttackTime = Time.time;
        animator.SetTrigger("AxesAttack");
        abilitySystem.UseAbility(0); // Используем первую способность
    }
}