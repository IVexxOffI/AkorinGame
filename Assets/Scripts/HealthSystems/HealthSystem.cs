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
    [Tooltip("Delay before playing damage animation")]
    [SerializeField] private float damageAnimationDelay = 0.5f;
    [Tooltip("How long damage animation lasts")]
    [SerializeField] private float damageDuration = 0.5f;
    [Tooltip("Delay before playing death animation")]
    [SerializeField] private float deathAnimationDelay = 0.7f;
    [Tooltip("How long death animation lasts before destroying object")]
    [SerializeField] private float deathDuration = 5f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem hitEffect;
    [SerializeField] private AudioClip hitSound;

    private bool isDead;
    private bool isPlayingDamageAnimation;
    private float damageAnimationEndTime;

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
        // Сбрасываем флаг анимации урона по истечении времени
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

        // Запускаем анимацию урона с задержкой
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

        if (characterAnimator != null && !string.IsNullOrEmpty(deathTrigger))
        {
            characterAnimator.SetTrigger(deathTrigger);
        }

        DisableCharacterComponents();
        OnDeath?.Invoke();
        Destroy(gameObject, deathDuration);
    }

    private void DisableCharacterComponents()
    {
        var collider = GetComponent<Collider>();
        if (collider != null) collider.enabled = false;

        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // Отключаем другие компоненты, если нужно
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