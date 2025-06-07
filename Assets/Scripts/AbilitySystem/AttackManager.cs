using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static System.Collections.IEnumerator;
public class AttackManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AbilitySystem abilitySystem;
    [SerializeField] private Animator animator;
    [SerializeField] private Button[] attackButtons;
    [SerializeField] private float hitFrameTime = 0.72f; // Установите ваше значение

    private IEnumerator DelayedDamage(string abilityName, GameObject target)
    {
        yield return new WaitForSeconds(hitFrameTime);
        abilitySystem.UseAbility(abilityName, target);
    }
    private void Start()
    {
        // Автоматическая подписка на события
        TurnSystem.Instance.onPlayerTurnStart.AddListener(EnableButtons);
        TurnSystem.Instance.onEnemyTurnStart.AddListener(DisableButtons);
    }

    public void OnAttackButtonClick()
    {
        // Получаем TurnSystem через синглтон
        if (TurnSystem.Instance.UsePlayerAction())
        {
            // Ваша логика атаки
            GetComponent<AttackManager>();
        }
        else
        {
            Debug.Log("Нет действий или не ваш ход!");
        }
    }
    public void AttemptAttack(string abilityName)
    {
        if (!TurnSystem.Instance.UsePlayerAction())
        {
            Debug.Log("Сейчас нельзя атаковать!");
            return;
        }

        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy == null)
        {
            Debug.LogError("Враг не найден!");
            return;
        }

        // Запуск анимации
        var ability = abilitySystem.abilities.Find(a => a.name == abilityName);
        if (ability != null && !string.IsNullOrEmpty(ability.animationTrigger))
        {
            animator.SetTrigger(ability.animationTrigger);
        }

        // Применение способности
        abilitySystem.UseAbility(abilityName, enemy);
    }

    private void EnableButtons()
    {
        foreach (Button btn in attackButtons)
        {
            btn.interactable = true;
        }
    }

    private void DisableButtons()
    {
        foreach (Button btn in attackButtons)
        {
            btn.interactable = false;
        }
    }

}
