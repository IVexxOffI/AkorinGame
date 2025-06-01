using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField] private Vector3 healthBarOffset = new Vector3(0, 2f, 0);

    [Header("Animation Settings")]
    [SerializeField] private string[] takeDamageTriggers = { "TakeDamage", "TakeDamage2" };
    [SerializeField] private string[] dieTriggers = { "Die", "Die2" };
    [SerializeField] private float destroyAfterDeath = 3f;

    private int currentHealth;
    private Animator animator;
    private Slider healthSlider;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        InitializeHealthBar();
    }

    void InitializeHealthBar()
    {
        if (healthBarPrefab == null)
        {
            Debug.LogWarning("HealthBar prefab is not assigned in inspector!", this);
            return;
        }

        Canvas canvas = FindOrCreateWorldCanvas();
        GameObject healthBarObj = Instantiate(healthBarPrefab, canvas.transform);
        healthSlider = healthBarObj.GetComponent<Slider>();

        if (healthSlider == null)
        {
            Debug.LogError("HealthBar prefab is missing Slider component!", healthBarObj);
            Destroy(healthBarObj);
        }

        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            float healthPercentage = (float)currentHealth / maxHealth;
            healthSlider.value = healthPercentage;

            if (healthSlider.GetComponentInParent<Canvas>().renderMode == RenderMode.WorldSpace)
            {
                healthSlider.transform.position =
                    Camera.main.WorldToScreenPoint(transform.position + healthBarOffset);
            }
        }
    }

    Canvas FindOrCreateWorldCanvas()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null || canvas.renderMode != RenderMode.WorldSpace)
        {
            GameObject canvasObj = new GameObject("WorldSpaceCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        return canvas;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            PlayRandomDamageAnimation();
        }
    }

    void PlayRandomDamageAnimation()
    {
        if (animator != null && takeDamageTriggers.Length > 0)
        {
            int randomIndex = Random.Range(0, takeDamageTriggers.Length);
            string trigger = takeDamageTriggers[randomIndex];

            if (!string.IsNullOrEmpty(trigger))
            {
                animator.SetTrigger(trigger);
                Debug.Log($"Playing damage animation: {trigger}");
            }
        }
    }

    void Die()
    {
        isDead = true;
        PlayRandomDeathAnimation();
        DisablePhysics();

        if (healthSlider != null)
        {
            Destroy(healthSlider.gameObject);
        }
        Destroy(gameObject, destroyAfterDeath);
    }

    void PlayRandomDeathAnimation()
    {
        if (animator != null && dieTriggers.Length > 0)
        {
            int randomIndex = Random.Range(0, dieTriggers.Length);
            string trigger = dieTriggers[randomIndex];

            if (!string.IsNullOrEmpty(trigger))
            {
                animator.SetTrigger(trigger);
                Debug.Log($"Playing death animation: {trigger}");
            }
        }
    }

    void DisablePhysics()
    {
        foreach (var col in GetComponents<Collider>())
        {
            col.enabled = false;
        }

        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
    }

    void LateUpdate()
    {
        if (healthSlider != null &&
            healthSlider.GetComponentInParent<Canvas>().renderMode == RenderMode.WorldSpace)
        {
            healthSlider.transform.position =
                Camera.main.WorldToScreenPoint(transform.position + healthBarOffset);
        }
    }
}