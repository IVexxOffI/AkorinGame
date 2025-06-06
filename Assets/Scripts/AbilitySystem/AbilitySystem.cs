using System.Collections.Generic;
using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    [System.Serializable]
    public class Ability
    {
        public string name;
        public int damage;
        public float cooldown;
        public string animationTrigger;
        public string condition; // Например: "targetHP<=25"

        public bool CanExecute(GameObject target)
        {
            if (string.IsNullOrEmpty(condition)) return true;

            try
            {
                if (condition.Contains("targetHP<="))
                {
                    // Извлекаем число после "<="
                    string[] parts = condition.Split(new string[] { "<=" }, System.StringSplitOptions.None);
                    if (parts.Length == 2 && float.TryParse(parts[1], out float percent))
                    {
                        HealthSystem targetHealth = target.GetComponent<HealthSystem>();
                        return targetHealth != null &&
                               targetHealth.currentHealth <= (targetHealth.maxHealth * percent / 100f);
                    }
                }
                else if (condition.Contains("targetHP>="))
                {
                    // Аналогично для ">="
                    string[] parts = condition.Split(new string[] { ">=" }, System.StringSplitOptions.None);
                    if (parts.Length == 2 && float.TryParse(parts[1], out float percent))
                    {
                        HealthSystem targetHealth = target.GetComponent<HealthSystem>();
                        return targetHealth != null &&
                               targetHealth.currentHealth >= (targetHealth.maxHealth * percent / 100f);
                    }
                }

            }
            catch (System.Exception e)
            {
                Debug.LogError($"Invalid condition format: {condition}. Error: {e.Message}");
                return false;
            }

            return false;
        }

    }

    public List<Ability> abilities = new List<Ability>();

    public void UseAbility(string abilityName, GameObject target)
    {
        Debug.Log($"Попытка использовать способность: {abilityName} на {target.name}");

        Ability ability = abilities.Find(a => a.name == abilityName);
        if (ability == null)
        {
            Debug.LogError($"Способность {abilityName} не найдена!");
            return;
        }

        Debug.Log($"Условие для способности: {ability.condition}");
        if (ability.CanExecute(target))
        {
            Debug.Log("Условие выполнено, применяем способность");

            Animator animator = GetComponent<Animator>();
            if (animator != null)
            {
                Debug.Log($"Запуск анимации: {ability.animationTrigger}");
                animator.SetTrigger(ability.animationTrigger);
            }
            else
            {
                Debug.LogError("Animator не найден!");
            }

            HealthSystem targetHealth = target.GetComponent<HealthSystem>();
            if (targetHealth != null)
            {
                Debug.Log($"Нанесение урона: {ability.damage}");
                targetHealth.TakeDamage(ability.damage);
            }
            else
            {
                Debug.LogError("HealthSystem не найден у цели!");
            }
        }
        else
        {
            Debug.Log("Условие не выполнено, способность не применена");
        }

    }

}