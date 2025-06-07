using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TurnSystem : MonoBehaviour
{
    public static TurnSystem Instance;

    public enum BattleState { PlayerTurn, EnemyTurn }
    public BattleState currentState = BattleState.PlayerTurn;

    [Header("Settings")]
    [SerializeField] private int actionsPerTurn = 2;
    private int actionsRemaining;
    [SerializeField] private Button endTurnButton; // Кнопка завершения хода

    [Header("Events")]
    public UnityEvent onPlayerTurnStart;
    public UnityEvent onEnemyTurnStart;
    public UnityEvent onActionUsed; // Событие при использовании действия

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        endTurnButton.onClick.AddListener(EndPlayerTurnEarly);
        StartPlayerTurn();
    }

    public void StartPlayerTurn()
    {
        currentState = BattleState.PlayerTurn;
        actionsRemaining = actionsPerTurn;
        endTurnButton.interactable = true;
        Debug.Log($"Player turn started. Actions left: {actionsRemaining}");
        onPlayerTurnStart.Invoke();
    }

    public void StartEnemyTurn()
    {
        currentState = BattleState.EnemyTurn;
        endTurnButton.interactable = false;
        Debug.Log("Enemy turn started");
        onEnemyTurnStart.Invoke();

        StartCoroutine(EnemyTurnRoutine());
    }

    private System.Collections.IEnumerator EnemyTurnRoutine()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");

        if (enemy != null && player != null)
        {
            AbilitySystem enemyAbilities = enemy.GetComponent<AbilitySystem>();

            // Первое действие
            if (enemyAbilities != null)
            {
                yield return new WaitForSeconds(1.5f);
                enemyAbilities.UseAbility("EnemyAttack", player);
                yield return new WaitForSeconds(2f);
            }

            // Второе действие
            if (enemyAbilities != null)
            {
                enemyAbilities.UseAbility("EnemyAttack", player);
                yield return new WaitForSeconds(2f);
            }
        }

        StartPlayerTurn();
    }

    public bool UsePlayerAction()
    {
        if (currentState != BattleState.PlayerTurn) return false;

        actionsRemaining--;
        Debug.Log($"Action used. Remaining: {actionsRemaining}");
        onActionUsed.Invoke();

        if (actionsRemaining <= 0)
        {
            EndPlayerTurn();
        }

        return true;
    }

    public void EndPlayerTurnEarly()
    {
        if (currentState == BattleState.PlayerTurn && actionsRemaining > 0)
        {
            actionsRemaining = 0;
            EndPlayerTurn();
        }
    }

    private void EndPlayerTurn()
    {
        StartEnemyTurn();
    }

    public int GetRemainingActions()
    {
        return actionsRemaining;
    }
}