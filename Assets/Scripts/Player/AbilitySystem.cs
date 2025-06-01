using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class AbilitySystem : MonoBehaviour
{
    [System.Serializable]
    public class Ability
    {
        public string name;
        public Button button;
        public float cooldown = 3f;
        public string animationTrigger;
        public int damage = 20;
        [HideInInspector] public bool isOnCooldown;
    }

    [Header("Настройки")]
    public List<Ability> abilities = new List<Ability>()
    {
        new Ability { name = "AxesAttack", animationTrigger = "AxesAttack", damage = 15, cooldown = 3f },
        new Ability { name = "RageAttack", animationTrigger = "RageAttack", damage = 25, cooldown = 6f },
        new Ability { name = "BerserkerAttack", animationTrigger = "BerserkerAttack", damage = 35, cooldown = 8f },
        new Ability { name = "ExecutAttack", animationTrigger = "ExecutAttack", damage = 40, cooldown = 10f }
    };

    [Header("Ссылки")]
    public Transform attackPoint;
    public LayerMask enemyLayer;
    public Image[] cooldownOverlays;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        // Инициализация кнопок
        for (int i = 0; i < abilities.Count; i++)
        {
            int index = i;
            abilities[i].button.onClick.AddListener(() => UseAbility(index));
        }
    }

    public void UseAbility(int abilityIndex)
    {
        if (abilityIndex >= abilities.Count || abilities[abilityIndex].isOnCooldown)
            return;

        StartCoroutine(StartCooldown(abilityIndex));
        animator.SetTrigger(abilities[abilityIndex].animationTrigger);
        StartCoroutine(DealDamageWithDelay(abilityIndex, 0.3f)); // Задержка перед уроном
    }

    IEnumerator DealDamageWithDelay(int abilityIndex, float delay)
    {
        yield return new WaitForSeconds(delay);

        // Поиск врагов в радиусе
        Collider[] hitEnemies = Physics.OverlapSphere(
            attackPoint.position,
            abilities[abilityIndex].damage / 5f, // Динамический радиус
            enemyLayer
        );

        foreach (Collider enemy in hitEnemies)
        {
            enemy.GetComponent<EnemyHealth>()?.TakeDamage(abilities[abilityIndex].damage);
        }
    }

    IEnumerator StartCooldown(int abilityIndex)
    {
        abilities[abilityIndex].isOnCooldown = true;
        abilities[abilityIndex].button.interactable = false;

        float timer = 0;
        while (timer < abilities[abilityIndex].cooldown)
        {
            timer += Time.deltaTime;
            if (cooldownOverlays.Length > abilityIndex)
                cooldownOverlays[abilityIndex].fillAmount = 1 - (timer / abilities[abilityIndex].cooldown);
            yield return null;
        }

        abilities[abilityIndex].isOnCooldown = false;
        abilities[abilityIndex].button.interactable = true;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        foreach (var ability in abilities)
        {
            Gizmos.DrawWireSphere(attackPoint.position, ability.damage / 5f);
        }
    }
}