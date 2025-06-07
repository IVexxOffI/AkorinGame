using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Animator))]
public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    [SerializeField] public int currentHealth;
    public Text healthText;
    public System.Action<int> OnDamageTaken;
    public System.Action OnDeath;

    [Header("Animation Settings")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private string damageTrigger = "TakeDamage";
    [SerializeField] private string deathTrigger = "Die";
    [SerializeField] private float damageAnimationDelay = 0.5f;
    [SerializeField] private float damageDuration = 0.5f;
    [SerializeField] private float deathAnimationDelay = 0.7f;
    [SerializeField] private float deathDuration = 5f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem hitEffect;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip deathSound;

    [Header("Death Settings")]
    [SerializeField] private MonoBehaviour[] componentsToDisable;
    [SerializeField] private Collider[] collidersToDisable;
    [SerializeField] private GameObject[] objectsToDisable;
    [SerializeField] private GameObject[] objectsToEnable;

    private bool isDead;
    private bool isPlayingDamageAnimation;
    private float damageAnimationEndTime;

    // Публичное свойство для проверки смерти
    public bool IsDead => isDead;

    private void Awake()
    {
        if (characterAnimator == null) characterAnimator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    private void Update()
    {
        if (isPlayingDamageAnimation && Time.time >= damageAnimationEndTime)
        {
            isPlayingDamageAnimation = false;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isPlayingDamageAnimation) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        OnDamageTaken?.Invoke(damage);
        UpdateHealthUI();

        Invoke(nameof(PlayDamageSequence), damageAnimationDelay);

        if (currentHealth <= 0)
        {
            Invoke(nameof(Die), deathAnimationDelay);
        }
    }

    private void PlayDamageSequence()
    {
        PlayHitEffects();
        PlayDamageAnimation();
        isPlayingDamageAnimation = true;
        damageAnimationEndTime = Time.time + damageDuration;
    }

    private void PlayHitEffects()
    {
        if (hitEffect != null) hitEffect.Play();
        if (hitSound != null) AudioSource.PlayClipAtPoint(hitSound, transform.position);
    }

    private void PlayDamageAnimation()
    {
        if (characterAnimator != null && !string.IsNullOrEmpty(damageTrigger))
        {
            characterAnimator.ResetTrigger(damageTrigger);
            characterAnimator.SetTrigger(damageTrigger);
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // Анимация смерти
        if (characterAnimator != null && !string.IsNullOrEmpty(deathTrigger))
        {
            characterAnimator.SetTrigger(deathTrigger);
        }

        // Звук смерти
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position);
        }

        // Отключаем все компоненты
        DisableComponents();

        // Управляем объектами
        ToggleObjects();

        // Событие смерти
        OnDeath?.Invoke();

        // Уничтожаем объект
        Destroy(gameObject, deathDuration);
    }

    private void DisableComponents()
    {
        // Отключаем коллайдеры
        foreach (var collider in collidersToDisable)
        {
            if (collider != null) collider.enabled = false;
        }

        // Отключаем физику
        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // Отключаем указанные компоненты
        foreach (var component in componentsToDisable)
        {
            if (component != null) component.enabled = false;
        }

        // Автоматически отключаем часто используемые компоненты
        var abilitySystem = GetComponent<AbilitySystem>();
        if (abilitySystem != null) abilitySystem.enabled = false;

        var attackManager = GetComponent<AttackManager>();
        if (attackManager != null) attackManager.enabled = false;
    }

    private void ToggleObjects()
    {
        // Отключаем объекты
        foreach (var obj in objectsToDisable)
        {
            if (obj != null) obj.SetActive(false);
        }

        // Включаем объекты
        foreach (var obj in objectsToEnable)
        {
            if (obj != null) obj.SetActive(true);
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = $"{gameObject.name}: {currentHealth}/{maxHealth}";
        }
    }

    // Метод для настройки времени через другие скрипты
    public void SetAnimationTimes(float damageDelay, float damageTime, float deathDelay, float deathTime)
    {
        damageAnimationDelay = damageDelay;
        damageDuration = damageTime;
        deathAnimationDelay = deathDelay;
        deathDuration = deathTime;
    }
}