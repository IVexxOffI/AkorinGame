using UnityEngine;

public class HealthEnemy : HealthSystem
{
    [Header("Enemy Specific Settings")]
    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private string damageAnimationTrigger = "TakeDamage";
    [SerializeField] private string deathAnimationTrigger = "Die"; // Новый параметр для анимации смерти
    [SerializeField] private float damageAnimationDelay = 0.1f;
    [SerializeField] private float deathAnimationDelay = 0.1f;
    [SerializeField] private bool isDead = false; // Флаг смерти

    // Переопределяем метод TakeDamage
    public void TakeDamage(int damage)
    {
        if (isDead) return; // Если уже мертв, не обрабатываем урон

        base.TakeDamage(damage);

        // Проигрываем анимацию получения урона
        if (enemyAnimator != null && !string.IsNullOrEmpty(damageAnimationTrigger))
        {
            Invoke("PlayDamageAnimation", damageAnimationDelay);
        }

        // Проверяем смерть
        if (currentHealth <= 0 && !isDead)
        {
            Die();
        }
    }

    private void PlayDamageAnimation()
    {
        enemyAnimator.SetTrigger(damageAnimationTrigger);
    }

    private void Die()
    {
        isDead = true;

        // Проигрываем анимацию смерти
        if (enemyAnimator != null && !string.IsNullOrEmpty(deathAnimationTrigger))
        {
            Invoke("PlayDeathAnimation", deathAnimationDelay);
        }

        // Здесь можно добавить другие действия при смерти
        // Например, отключение коллайдера:
        GetComponent<Collider>().enabled = false;

        // Или уничтожение объекта через время:
        Destroy(gameObject, 4.5f);
    }

    private void PlayDeathAnimation()
    {
        enemyAnimator.SetTrigger(deathAnimationTrigger);
    }

    public void SetEnemyAnimator(Animator newAnimator)
    {
        enemyAnimator = newAnimator;
    }
}