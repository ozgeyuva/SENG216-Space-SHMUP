using UnityEngine;
using UnityEngine.SceneManagement;

public class Main : MonoBehaviour
{
    [Header("Enemy Spawning")]
    public bool spawnEnemies = true;
    public GameObject[] prefabEnemies;

    public float enemySpawnPerSecond = 0.5f;
    public float enemyInsetDefault = 1.5f;

    [Header("Game Settings")]
    public float gameRestartDelay = 2f;

    private bool isRestarting = false;
    private Camera mainCamera;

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
            int index = Random.Range(0, prefabEnemies.Length);

            GameObject enemyPrefab = prefabEnemies[index];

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

                Instantiate(
                    enemyPrefab,
                    spawnPosition,
                    enemyPrefab.transform.rotation
                );
            }
        }

        ScheduleNextSpawn();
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