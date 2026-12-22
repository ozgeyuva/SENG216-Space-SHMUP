using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Main : MonoBehaviour
{
    [Header("Enemy Spawning")]
    public bool spawnEnemies = true;
    public GameObject[] prefabEnemies;

    public float enemySpawnPerSecond = 0.5f;
    public float enemyInsetDefault = 1.5f;

    [Header("Game Settings")]
    public float gameRestartDelay = 2f;
    
    [Header("PowerUp Settings")]
    public GameObject prefabPowerUp;

    private static Main S;

    private static readonly System.Collections.Generic.Dictionary<eWeaponType, WeaponDefinition>
        WEAP_DICT = new();

    public static void RegisterWeapons(WeaponDefinition[] definitions)
    {
        WEAP_DICT.Clear();
        foreach (var definition in definitions)
            WEAP_DICT[definition.type] = definition;
    }

    public static WeaponDefinition GET_WEAPON_DEFINITION(eWeaponType type)
    {
        return WEAP_DICT[type];
    }

    private bool isRestarting = false;
    private Camera mainCamera;
    [Header("Enemy 4 Settings")]
    public float enemy4Cooldown = 20f;

    private bool enemy4Blocked = false;

    private void Awake()
    {
        S = this;
    }

    private void OnDestroy()
    {
        if (S == this)
        {
            S = null;
        }
    }
    
    private void OnEnable()
    {
        Hero.HeroDied += DelayedRestart;
    }

    private void OnDisable()
    {
        Hero.HeroDied -= DelayedRestart;
        CancelInvoke();
    }

    private void Start()
    {
        mainCamera = Camera.main;

        ScheduleNextSpawn();
    }

    private void ScheduleNextSpawn()
    {
        if (isRestarting || enemySpawnPerSecond <= 0f)
            return;

        Invoke(nameof(SpawnEnemy), 1f / enemySpawnPerSecond);
    }

    public void SpawnEnemy()
{
    if (isRestarting)
        return;

    if (spawnEnemies && prefabEnemies != null
        && prefabEnemies.Length > 0)
    {
        GameObject[] availableEnemies = prefabEnemies;

        if (enemy4Blocked)
        {
            availableEnemies = System.Array.FindAll(
                prefabEnemies,
                prefab => prefab != null &&
                    prefab.GetComponent<Enemy_4>() == null
            );
        }

        if (availableEnemies.Length > 0)
        {
            int index = Random.Range(
                0, availableEnemies.Length
            );

            GameObject enemyPrefab = availableEnemies[index];

            if (enemyPrefab != null)
            {
                float inset = enemyInsetDefault;

                BoundsCheck boundsCheck =
                    enemyPrefab.GetComponent<BoundsCheck>();

                if (boundsCheck != null)
                {
                    inset = boundsCheck.radius;
                }

                float halfHeight = mainCamera.orthographicSize;
                float halfWidth = halfHeight * mainCamera.aspect;

                float spawnX = Random.Range(
                    -halfWidth + inset,
                    halfWidth - inset
                );

                float spawnY = halfHeight + inset;

                Vector3 spawnPosition = new Vector3(
                    mainCamera.transform.position.x + spawnX,
                    mainCamera.transform.position.y + spawnY,
                    0f
                );

                GameObject spawnedEnemy = Instantiate(
                    enemyPrefab,
                    spawnPosition,
                    enemyPrefab.transform.rotation
                );

                if (spawnedEnemy.GetComponent<Enemy_4>() != null)
                {
                    enemy4Blocked = true;

                    StartCoroutine(
                        Enemy4CooldownRoutine(spawnedEnemy)
                    );
                }
            }
        }
    }

    ScheduleNextSpawn();
}
    private IEnumerator Enemy4CooldownRoutine(GameObject enemy)
    {
        while (enemy != null)
        {
            yield return null;
        }

        yield return new WaitForSeconds(enemy4Cooldown);

        enemy4Blocked = false;
    }
    
    public static void SHIP_DESTROYED(Enemy enemy)
    {
        if (S == null || enemy == null)
            return;

        if (S.isRestarting)
            return;

        S.TrySpawnPowerUp(enemy);
    }

    private void TrySpawnPowerUp(Enemy enemy)
    {
        if (prefabPowerUp == null)
            return;

        float dropChance = Mathf.Clamp01(
            enemy.powerUpDropChance
        );

        if (dropChance <= 0f)
            return;

        if (dropChance >= 1f || Random.value < dropChance)
        {
            Instantiate(
                prefabPowerUp,
                enemy.transform.position,
                Quaternion.identity
            );
        }
    }

    private void DelayedRestart()
    {
        if (isRestarting)
            return;

        isRestarting = true;

        CancelInvoke(nameof(SpawnEnemy));

        Invoke(nameof(Restart), gameRestartDelay);
    }

    private void Restart()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}