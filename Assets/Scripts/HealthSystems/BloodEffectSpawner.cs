using UnityEngine;

public class BloodEffectSpawner : MonoBehaviour
{
    [Header("Blood Effect Settings")]
    [SerializeField] private ParticleSystem bloodEffectPrefab;
    [SerializeField] private float effectSize = 0.2f;
    [SerializeField] private float bloodDropSpeed = 1.5f;
    [SerializeField] private float effectDuration = 1f;
    [SerializeField] private float spawnDelay = 0.5f; // Добавлена задержка перед появлением
    [SerializeField] private Vector3 spawnOffset = new Vector3(0, 1f, 0); // Смещение от центра объекта

    [Header("Advanced Settings")]
    [SerializeField] private bool useGravity = true;
    [SerializeField] private float gravityModifier = 1.5f;
    [SerializeField] private ParticleSystemShapeType shapeType = ParticleSystemShapeType.Sphere;
    [SerializeField] private float shapeRadius = 0.1f;

    private HealthSystem healthSystem;
    private Transform bloodParent; // Родительский объект для эффектов

    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        healthSystem.OnDamageTaken += HandleDamageTaken;

        // Создаем родительский объект для эффектов
        bloodParent = new GameObject("BloodEffects").transform;
    }

    private void HandleDamageTaken(int damage)
    {
        if (bloodEffectPrefab == null) return;

        // Запускаем эффект с задержкой
        Invoke(nameof(SpawnBloodEffect), spawnDelay);
    }

    private void SpawnBloodEffect()
    {
        Vector3 spawnPosition = transform.position + spawnOffset;
        ParticleSystem blood = Instantiate(bloodEffectPrefab, spawnPosition, Quaternion.identity, bloodParent);

        ConfigureBloodEffect(blood);
        Destroy(blood.gameObject, effectDuration);
    }

    private void ConfigureBloodEffect(ParticleSystem blood)
    {
        var main = blood.main;
        main.startSize = effectSize;
        main.startSpeed = bloodDropSpeed;
        main.gravityModifier = useGravity ? gravityModifier : 0f;

        var shape = blood.shape;
        shape.shapeType = shapeType;
        shape.radius = shapeRadius;
    }

    private void OnDestroy()
    {
        if (healthSystem != null)
            healthSystem.OnDamageTaken -= HandleDamageTaken;

        // Уничтожаем родительский объект, если он пуст
        if (bloodParent != null && bloodParent.childCount == 0)
            Destroy(bloodParent.gameObject);
    }

    // Метод для динамического изменения параметров
    public void SetSpawnParameters(float delay, float duration, Vector3 offset)
    {
        spawnDelay = delay;
        effectDuration = duration;
        spawnOffset = offset;
    }
}