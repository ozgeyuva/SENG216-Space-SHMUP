using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class Asteroid : MonoBehaviour
{
    [Header("Shape Settings")]
    public float irregularity = 0.25f;

    [Header("Movement Settings")]
    public float minSpeed = 2f;
    public float maxSpeed = 5f;

    [Header("Rotation Settings")]
    public float minRotationSpeed = 10f;
    public float maxRotationSpeed = 30f;

    [Header("Size Settings")]
    public float minSize = 2f;
    public float maxSize = 3.5f;

    private float movementSpeed;
    private float rotationSpeed;
    private Vector3 rotationAxis;
    private Camera mainCamera;
    private Mesh asteroidMesh;

    void Start()
    {
        mainCamera = Camera.main;

        GenerateAsteroid();
        RandomizeProperties();
    }

    void Update()
    {
        Move();
        Rotate();
        CheckBounds();
    }

    void GenerateAsteroid()
    {
        asteroidMesh = GetComponent<MeshFilter>().mesh;

        Vector3[] vertices = asteroidMesh.vertices;
        float seed = Random.Range(0f, 100f);

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 direction = vertices[i].normalized;

            float noise = Mathf.PerlinNoise(
                direction.x * 2f + direction.z + seed,
                direction.y * 2f + seed
            );

            float deformation = 1f +
                (noise - 0.5f) * 2f * irregularity;

            vertices[i] *= deformation;
        }

        asteroidMesh.vertices = vertices;

        asteroidMesh.RecalculateNormals();
        asteroidMesh.RecalculateBounds();
    }

    void RandomizeProperties()
    {
        movementSpeed = Random.Range(minSpeed, maxSpeed);

        rotationSpeed = Random.Range(
            minRotationSpeed,
            maxRotationSpeed
        );

        rotationAxis = Random.onUnitSphere;

        float size = Random.Range(minSize, maxSize);

        transform.localScale = new Vector3(
            size,
            size * Random.Range(0.7f, 1f),
            size * Random.Range(0.7f, 1f)
        );
    }

    void Move()
    {
        transform.position += Vector3.down
            * movementSpeed * Time.deltaTime;
    }

    void Rotate()
    {
        transform.Rotate(
            rotationAxis,
            rotationSpeed * Time.deltaTime
        );
    }

    void CheckBounds()
    {
        float bottom = mainCamera.transform.position.y
                       - mainCamera.orthographicSize;

        if (transform.position.y < bottom - 5f)
        {
            Respawn();
        }
    }

    void Respawn()
    {
        float halfWidth = mainCamera.orthographicSize
                          * mainCamera.aspect;

        float top = mainCamera.transform.position.y
                    + mainCamera.orthographicSize;

        float randomX = Random.Range(
            -halfWidth + 5f,
            halfWidth - 5f
        );

        transform.position = new Vector3(
            mainCamera.transform.position.x + randomX,
            top + Random.Range(5f, 20f),
            transform.position.z
        );

        RandomizeProperties();
    }

    void OnDestroy()
    {
        if (asteroidMesh != null)
        {
            Destroy(asteroidMesh);
        }
    }
}