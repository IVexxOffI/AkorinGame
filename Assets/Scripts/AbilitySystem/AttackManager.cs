using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AttackManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AbilitySystem abilitySystem;
    [SerializeField] private Animator animator;
    [SerializeField] private Button[] attackButtons;
    [SerializeField] private float hitFrameTime = 0.72f;
    [SerializeField] private Color cooldownColor = Color.gray;
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(0.5f, 0, 0, 0.5f); // Темно-красный с прозрачностью

    [Header("Execute Settings")]
    [SerializeField][Range(0, 1)] private float executeProcChance = 0.15f; // 15% шанс
    private bool isExecuteAvailable = false;

    private void Start()
    {
        // Инициализация кнопок
        foreach (var btn in attackButtons)
        {
            var abilityBtn = btn.GetComponent<AbilityButton>();
            if (abilityBtn != null)
            {
                btn.onClick.AddListener(() => AttemptAttack(abilityBtn.abilityName));
            }
        }

        // Подписка на события ходов
        TurnSystem.Instance.onPlayerTurnStart.AddListener(EnableButtons);
        TurnSystem.Instance.onEnemyTurnStart.AddListener(DisableButtons);
        TurnSystem.Instance.onActionUsed.AddListener(UpdateButtonsState);
    }

    public void AttemptAttack(string abilityName)
    {
        // Проверяем возможность разблокировки Execute
        if (abilityName != "Execute" && Random.value <= executeProcChance)
        {
            isExecuteAvailable = true;
            Debug.Log("Execute временно разблокирована!");
            UpdateButtonsState();
        }

        // Основная логика атаки
        if (TurnSystem.Instance.currentState != TurnSystem.BattleState.PlayerTurn)
        {
            Debug.Log("Сейчас не ваш ход!");
            return;
        }

        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy == null)
        {
            Debug.LogError("Враг не найден!");
            return;
        }

        AbilitySystem.Ability ability = abilitySystem.abilities.Find(a => a.name == abilityName);
        if (ability == null)
        {
            Debug.LogError($"Способность {abilityName} не найдена!");
            return;
        }

        if (ability.currentCooldown > 0)
        {
            Debug.Log($"{abilityName} на кулдауне ({ability.currentCooldown} ходов)");
            return;
        }

        if (!CheckAbilityConditions(ability, enemy))
        {
            Debug.Log($"Условия для {abilityName} не выполнены!");
            return;
        }

        if (!TurnSystem.Instance.UsePlayerAction())
        {
            Debug.Log("Нет доступных действий!");
            return;
        }

        StartCoroutine(ExecuteAttack(ability, enemy));
    }

    private IEnumerator ExecuteAttack(AbilitySystem.Ability ability, GameObject target)
    {
        
        yield return new WaitForSeconds(hitFrameTime);

        // Применяем способность
        abilitySystem.UseAbility(ability.name, target);

        // Если использовали Execute - сбрасываем временный доступ
        if (ability.name == "Execute")
        {
            isExecuteAvailable = false;
        }

        UpdateButtonsState();
    }

    private bool CheckAbilityConditions(AbilitySystem.Ability ability, GameObject target)
    {
        // Для Execute проверяем либо стандартное условие, либо временный доступ
        if (ability.name == "Execute")
        {
            HealthSystem health = target.GetComponent<HealthSystem>();
            return health != null && (isExecuteAvailable || health.currentHealth <= health.maxHealth * 0.25f);
        }

        // Для остальных способностей - стандартная проверка
        if (string.IsNullOrEmpty(ability.condition)) return true;

        HealthSystem targetHealth = target.GetComponent<HealthSystem>();
        if (targetHealth == null) return false;

        if (ability.condition.Contains("targetHP<="))
        {
            float percent = float.Parse(ability.condition.Replace("targetHP<=", ""));
            float threshold = targetHealth.maxHealth * (percent / 100f);
            return targetHealth.currentHealth <= threshold;
        }

        return true;
    }

    private void UpdateButtonsState()
    {
        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        HealthSystem enemyHealth = enemy?.GetComponent<HealthSystem>();

        foreach (Button btn in attackButtons)
        {
            AbilityButton abilityBtn = btn.GetComponent<AbilityButton>();
            if (abilityBtn == null) continue;

            AbilitySystem.Ability ability = abilitySystem.abilities.Find(a => a.name == abilityBtn.abilityName);
            if (ability == null) continue;

            bool onCooldown = ability.currentCooldown > 0;
            bool conditionsMet = CheckAbilityConditions(ability, enemy);
            bool hasActions = TurnSystem.Instance.GetRemainingActions() > 0;

            // Особый стиль для Execute
            if (ability.name == "Execute")
            {
                bool isActive = conditionsMet && !onCooldown && hasActions;
                btn.interactable = isActive;

                if (isActive)
                {
                    btn.image.color = isExecuteAvailable ?
                        new Color(0.8f, 0.2f, 0.2f) : // Красный если активирована случайно
                        availableColor; // Обычный цвет если по условию HP
                }
                else
                {
                    btn.image.color = lockedColor;
                }

                Text buttonText = btn.GetComponentInChildren<Text>();
                if (buttonText != null)
                {
                    buttonText.text = "Execute";
                    buttonText.color = isActive ? Color.white : new Color(1, 1, 1, 0.5f);
                }
            }
            else // Обычные способности
            {
                btn.interactable = !onCooldown && hasActions;
                btn.image.color = onCooldown ? cooldownColor : availableColor;

                Text buttonText = btn.GetComponentInChildren<Text>();
                if (buttonText != null)
                {
                    buttonText.text = onCooldown ?
                        $"{ability.name}\n({ability.currentCooldown})" :
                        ability.name;
                }
            }
        }
    }

    private void EnableButtons()
    {
        UpdateButtonsState();
    }

    private void DisableButtons()
    {
        foreach (Button btn in attackButtons)
        {
            btn.interactable = false;
        }
    }
}