
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class LevelFlow : MonoBehaviour
{
    [Header("Level Data")]
    [SerializeField] private LevelData[] levels;

    [Header("Starting Level")]
    [SerializeField] private int startingLevel = 1;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Level UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text resultText;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;

    [Header("Particle Effects")]
    [SerializeField] private GameObject winParticlesPrefab;

    [Header("Level Complete Delay")]
    [SerializeField] private float levelCompleteDelay = 1.2f;

    private LevelData currentLevel;

    private List<GameObject> spawnedEnemies =
        new List<GameObject>();

    private float timeRemaining;
    private int carrotsCollected;
    private bool levelFinished;
    private bool levelFinishing;

    void Start()
    {
        int selectedLevel = LevelSelectMenu.SelectedLevelToLoad;

        Debug.Log("LevelFlow received level: " + selectedLevel);

        LevelSelectMenu.SelectedLevelToLoad = 0;

        if (selectedLevel <= 0)
        {
            selectedLevel = startingLevel;
        }

        LoadLevel(selectedLevel);

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayLevelMusic();
        }
    }

    void Update()
    {
        if (currentLevel == null ||
            levelFinished ||
            levelFinishing)
            return;

        timeRemaining -= Time.deltaTime;
        timeRemaining = Mathf.Max(0f, timeRemaining);

        UpdateTimerUI();

        if (timeRemaining <= 0f)
        {
            FinishLevel(false);
        }
    }

    public void LoadLevel(int levelNumber)
    {
        if (levels == null ||
            levelNumber < 1 ||
            levelNumber > levels.Length)
        {
            Debug.LogError("Level not found!");
            return;
        }

        LevelData selectedLevel = levels[levelNumber - 1];

        if (selectedLevel == null)
        {
            Debug.LogError("LevelData is missing!");
            return;
        }

        foreach (GameObject enemy in spawnedEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }

        spawnedEnemies.Clear();

        currentLevel = selectedLevel;

        timeRemaining = currentLevel.timeLimit;
        carrotsCollected = 0;
        levelFinished = false;
        levelFinishing = false;

        Time.timeScale = 1f;

        if (resultText != null)
            resultText.text = "";

        UpdateTimerUI();

        Debug.Log("Loaded level: " + currentLevel.levelName);

        if (currentLevel.enemies == null)
            return;

        foreach (EnemySpawnData enemyData in currentLevel.enemies)
        {
            if (enemyData == null ||
                enemyData.enemyPrefab == null)
                continue;

            GameObject enemy = Instantiate(
                enemyData.enemyPrefab,
                enemyData.spawnPosition,
                Quaternion.identity
            );

            spawnedEnemies.Add(enemy);

            Charger charger = enemy.GetComponent<Charger>();

            if (charger != null)
                charger.SetPlayer(player);

            Patroller patroller = enemy.GetComponent<Patroller>();

            if (patroller != null)
                patroller.SetPlayer(player);

            Shooter shooter = enemy.GetComponent<Shooter>();

            if (shooter != null)
                shooter.SetPlayer(player);
        }
    }

    public void RegisterCarrotCollected()
    {
        if (levelFinished ||
            levelFinishing ||
            currentLevel == null)
            return;

        carrotsCollected++;

        Debug.Log(
            "Carrots: " + carrotsCollected +
            "/" + currentLevel.requiredCarrots
        );

        if (currentLevel.goal == LevelGoal.CollectCarrots &&
            carrotsCollected >= currentLevel.requiredCarrots)
        {
            StartCoroutine(CompleteLevelAfterDelay());
        }
    }

    IEnumerator CompleteLevelAfterDelay()
    {
        levelFinishing = true;

        // Give the final pickup particles time to play
        yield return new WaitForSecondsRealtime(levelCompleteDelay);

        levelFinishing = false;

        FinishLevel(true);
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text =
                "Time: " + Mathf.CeilToInt(timeRemaining);
        }
    }

    public void FinishLevel(
        bool won,
        bool playerDied = false,
        float deathSoundDuration = 0f)
    {
        if (levelFinished)
            return;

        levelFinished = true;

        // Stop background music
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.StopMusic();
        }

        if (won)
        {
            Debug.Log("LEVEL COMPLETE!");

            // Spawn golden win particles
            SpawnWinParticles();

            if (resultText != null)
                resultText.text = "LEVEL COMPLETE!";

            if (audioSource != null && winSound != null)
            {
                audioSource.PlayOneShot(winSound);
            }

            SaveLevelProgress();
        }
        else
        {
            Debug.Log("LEVEL LOST!");

            if (resultText != null)
            {
                resultText.text = playerDied
                    ? "YOU DIED!"
                    : "TIME'S UP!";
            }

            // Play Lose sound after Death sound finishes
            StartCoroutine(
                PlayLoseSoundAfterDelay(deathSoundDuration)
            );
        }

        Time.timeScale = 0f;
    }

    void SpawnWinParticles()
    {
        if (winParticlesPrefab == null || player == null)
            return;

        GameObject particles = Instantiate(
            winParticlesPrefab,
            player.position,
            Quaternion.identity
        );

        // Allow particles to play even when the game is paused
        ParticleSystem[] particleSystems =
            particles.GetComponentsInChildren<ParticleSystem>();

        foreach (ParticleSystem ps in particleSystems)
        {
            var main = ps.main;
            main.useUnscaledTime = true;
        }

        Destroy(particles, 3f);
    }

    IEnumerator PlayLoseSoundAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (audioSource != null && loseSound != null)
        {
            audioSource.PlayOneShot(loseSound);
        }
    }

    void SaveLevelProgress()
    {
        if (SaveManager.Instance == null ||
            SaveManager.Instance.Data == null)
        {
            Debug.LogWarning(
                "SaveManager not found! Progress not saved."
            );
            return;
        }

        SaveData data = SaveManager.Instance.Data;

        int completedLevel = currentLevel.levelNumber;

        data.highestCompletedLevel = Mathf.Max(
            data.highestCompletedLevel,
            completedLevel
        );

        data.bestScore = Mathf.Max(
            data.bestScore,
            carrotsCollected
        );

        int nextLevel = completedLevel + 1;

        if (nextLevel <= levels.Length &&
            !data.unlockedLevels.Contains(nextLevel))
        {
            data.unlockedLevels.Add(nextLevel);
            data.unlockedLevels.Sort();

            Debug.Log("Level " + nextLevel + " unlocked!");
        }

        SaveManager.Instance.SaveNow();

        Debug.Log("Level progress saved!");
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
