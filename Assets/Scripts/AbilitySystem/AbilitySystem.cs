using System.Collections.Generic;
using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    [System.Serializable]
    public class Ability
    {
        public string name;
        public int damage;
        [Tooltip("Количество ходов на кулдауне")]
        public int cooldownSteps = 1;
        public string animationTrigger;

        [Tooltip("Условие для использования (например: targetHP<=25)")]
        public string condition;

        [Tooltip("Шанс срабатывания вне условий (0-100)")]
        [Range(0, 100)] public float procChance = 0f;

        [HideInInspector] public int currentCooldown = 0;

        public bool CanExecute(GameObject target)
        {
            // Проверка кулдауна
            if (currentCooldown > 0)
            {
                Debug.Log($"{name} на кулдауне ({currentCooldown} ходов осталось)");
                return false;
            }

            // Проверка на прок (случайное срабатывание)
            if (procChance > 0 && Random.Range(0f, 100f) <= procChance)
            {
                Debug.Log($"Способность {name} сработала по прок-эффекту (шанс {procChance}%)");
                return true;
            }

            if (string.IsNullOrEmpty(condition)) return true;

            try
            {
                HealthSystem targetHealth = target.GetComponent<HealthSystem>();
                if (targetHealth == null) return false;

                if (condition.Contains("targetHP<="))
                {
                    float percent = float.Parse(condition.Replace("targetHP<=", ""));
                    float threshold = targetHealth.maxHealth * (percent / 100f);
                    return targetHealth.currentHealth <= threshold;
                }
                else if (condition.Contains("targetHP>="))
                {
                    float percent = float.Parse(condition.Replace("targetHP>=", ""));
                    float threshold = targetHealth.maxHealth * (percent / 100f);
                    return targetHealth.currentHealth >= threshold;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Ошибка в условии: {condition}. Error: {e.Message}");
                return false;
            }

            return false;
        }
    }

    public List<Ability> abilities = new List<Ability>();

    // Вызывается в конце каждого хода
    public void OnTurnEnd()
    {
        foreach (Ability ability in abilities)
        {
            if (ability.currentCooldown > 0)
            {
                ability.currentCooldown--;
                Debug.Log($"{ability.name} кулдаун уменьшен до {ability.currentCooldown}");
            }
        }
    }

    public void UseAbility(string abilityName, GameObject target)
    {
        Ability ability = abilities.Find(a => a.name == abilityName);
        if (ability == null)
        {
            Debug.LogError($"Способность {abilityName} не найдена!");
            return;
        }

        if (ability.CanExecute(target) || RandomProcCheck(ability))
        {
            ExecuteAbility(ability, target);
            // Устанавливаем кулдаун
            ability.currentCooldown = ability.cooldownSteps;
            Debug.Log($"Установлен кулдаун {ability.cooldownSteps} ходов для {ability.name}");
        }
        else
        {
            Debug.Log($"Условия для {abilityName} не выполнены");
        }
    }

    private bool RandomProcCheck(Ability ability)
    {
        if (ability.procChance <= 0) return false;

        bool procSuccess = Random.Range(0f, 100f) <= ability.procChance;
        if (procSuccess)
        {
            Debug.Log($"Сработал прок-эффект для {ability.name} ({ability.procChance}% шанс)");
        }
        return procSuccess;
    }

    private void ExecuteAbility(Ability ability, GameObject target)
    {
        Debug.Log($"Используем способность: {ability.name}");

        // Анимация
        Animator animator = GetComponent<Animator>();
        if (animator != null && !string.IsNullOrEmpty(ability.animationTrigger))
        {
            animator.SetTrigger(ability.animationTrigger);
        }

        // Нанесение урона
        HealthSystem targetHealth = target.GetComponent<HealthSystem>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(ability.damage);
        }
    }

    // Для отладки (можно вызвать из Inspector)
    public void DebugReduceCooldowns()
    {
        OnTurnEnd();
    }

}