
using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Data")]
    [SerializeField] private PlayerStats stats;

    [Header("Health UI")]
    [SerializeField] private GameObject heart1;
    [SerializeField] private GameObject heart2;
    [SerializeField] private GameObject heart3;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource hitAudioSource;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip deathSound;

    [Header("Particle Effects")]
    [SerializeField] private GameObject hitParticlesPrefab;
    [SerializeField] private GameObject deathParticlesPrefab;

    [Header("Camera Effects")]
    [SerializeField] private CameraShake cameraShake;

    private int currentHealth;
    private bool isInvulnerable = false;
    private bool isDead = false;
    private bool isHitStopping = false;

    private SpriteRenderer spriteRenderer;
    private Color originalSpriteColor;

    void Awake()
    {
        Transform bunnyVisual = transform.Find("BunnyVisual");

        if (bunnyVisual != null)
        {
            spriteRenderer = bunnyVisual.GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            Debug.LogError("BunnyVisual SpriteRenderer is missing!", this);
        }
        else
        {
            originalSpriteColor = spriteRenderer.color;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (cameraShake == null && Camera.main != null)
        {
            cameraShake = Camera.main.GetComponent<CameraShake>();
        }

        if (stats == null)
        {
            Debug.LogError("PlayerStats is missing!", this);
            enabled = false;
            return;
        }

        currentHealth = stats.maxHealth;
    }

    void Start()
    {
        UpdateHearts();
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable || isDead || !enabled)
            return;

        if (cameraShake != null)
        {
            cameraShake.Shake(0.15f, 0.12f);
        }

        if (!isHitStopping)
        {
            StartCoroutine(HitStop());
        }

        if (hitAudioSource != null && hitSound != null)
        {
            hitAudioSource.pitch = Random.Range(0.65f, 1.35f);
            Debug.Log("Hit sound pitch: " + hitAudioSource.pitch);
            hitAudioSource.PlayOneShot(hitSound);
        }

        SpawnParticles(hitParticlesPrefab);

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log("Player HP: " + currentHealth);

        UpdateHearts();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(DamageFlash());
        }
    }

    IEnumerator HitStop()
    {
        isHitStopping = true;

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(0.05f);

        Time.timeScale = 1f;

        isHitStopping = false;
    }

    IEnumerator DamageFlash()
    {
        isInvulnerable = true;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.Lerp(
                originalSpriteColor,
                Color.red,
                0.75f
            );
        }

        // Keep the bunny red for one second.
        yield return new WaitForSecondsRealtime(1f);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalSpriteColor;
        }

        // Finish the remaining invulnerability time.
        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, stats.invulnerabilityDuration - 1f)
        );

        isInvulnerable = false;
    }

    void SpawnParticles(GameObject prefab)
    {
        if (prefab == null)
            return;

        GameObject particles = Instantiate(
            prefab,
            transform.position,
            Quaternion.identity
        );

        ParticleSystem[] particleSystems =
            particles.GetComponentsInChildren<ParticleSystem>();

        foreach (ParticleSystem ps in particleSystems)
        {
            var main = ps.main;
            main.useUnscaledTime = true;
        }

        StartCoroutine(DestroyParticlesAfterDelay(particles));
    }

    IEnumerator DestroyParticlesAfterDelay(GameObject particles)
    {
        yield return new WaitForSecondsRealtime(2f);

        if (particles != null)
            Destroy(particles);
    }

    void UpdateHearts()
    {
        if (heart1 != null)
            heart1.SetActive(currentHealth >= 1);

        if (heart2 != null)
            heart2.SetActive(currentHealth >= 2);

        if (heart3 != null)
            heart3.SetActive(currentHealth >= 3);
    }

    void Die()
    {
        isDead = true;

        Debug.Log("Player died!");

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.gray;
        }

        SpawnParticles(deathParticlesPrefab);

        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        PlayerMovement movement = GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.enabled = false;
        }

        LevelFlow levelFlow = FindFirstObjectByType<LevelFlow>();

        if (levelFlow != null)
        {
            levelFlow.FinishLevel(
                false,
                true,
                deathSound != null ? deathSound.length : 0f
            );
        }
    }
}
