using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    int score = 0;
    public int Score => score;

    public void AddScore(int amount = 1)
    {
        if (isGameOver) return;

        score += amount;
        Debug.Log($"Score: {score}");
        scoreText.text = $"{score}";
    }


    void Awake()
    {
        Instance = this;
        hp = maxHp;
    }

    [SerializeField]
    GameObject itemPrefab;

    [SerializeField]
    GameObject obstaclePrefab;

    [SerializeField]
    float itemSpawnInterval = 2f;

    [SerializeField]
    Vector2 itemSpawnYRange = new Vector2(-2f, 2f);

    [SerializeField]
    public float scrollSpeed = 10f;

    [SerializeField]
    Camera targetCamera;

    [SerializeField]
    Transform itemParent;

    [SerializeField]
    TextMeshProUGUI scoreText;

    [SerializeField]
    TextMeshProUGUI distanceText;
    float distance = 0f;

    [SerializeField]
    int itemsPerObstacle = 10;

    float spawnTimer;
    int itemSpawnCount;

    [SerializeField]
    int maxHp = 3;
    int hp;
    bool isGameOver = false;

    [SerializeField]
    GameObject HP3;

    [SerializeField]
    GameObject HP2;

    [SerializeField]
    GameObject HP1;

    [SerializeField]
    GameObject gameOverPanel;

    [SerializeField]
    Button overRetry;

    [SerializeField]
    Button overExit;

    [Header("Speed Scale")]
    [SerializeField]
    float speedIncreaseRate = 0.5f;

    [SerializeField]
    float maxScrollSpeed = 30f;

    [Header("Platform Settings")]
    public GameObject platformPrefab;
    [SerializeField] float platformSpawnChance = 0.1f;
    [SerializeField] int bonusScoreAmount = 5;
    [SerializeField] int bonusItemCount = 3;
    [SerializeField] float bonusItemSpacing = 1.5f;

    private Platform currentPlatform = null;

    void Start()
    {
        overRetry.onClick.AddListener(() => Retry());
        overExit.onClick.AddListener(() => Exit());
    }
    void Update()
    {
        if (isGameOver) return;

        scrollSpeed = Mathf.Min(scrollSpeed + speedIncreaseRate * Time.deltaTime, maxScrollSpeed);
        Debug.Log($"Scroll Speed: {scrollSpeed}");

        distance += scrollSpeed * Time.deltaTime;
        if (distanceText != null)
            distanceText.text = $"{(int)distance}m";


        spawnTimer += Time.deltaTime;
        if (spawnTimer < itemSpawnInterval)
            return;

        spawnTimer = 0f;

        itemSpawnCount++;


        if(currentPlatform == null)
        {
            if (Random.value < platformSpawnChance)
            {
                SpawnPlatform();
            }
            else if (itemSpawnCount >= itemsPerObstacle)
            {
                itemSpawnCount = 0;
                SpawnObstacle();
            }
            else
            {
                SpawnItem();
            }
        }
        else
        {
            SpawnItem();
        }
    }

    public void TakeDamage()
    {
        if (isGameOver) return;

        hp--;
        Debug.Log($"HP: {hp}");

        if (hp == 2)
            HP1.SetActive(false);
        if (hp == 1)
            HP2.SetActive(false);

        if (hp <= 0)
        {
            HP3.SetActive(false);
            GameOver();
        }
    }

    void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over");
        Time.timeScale = 0f;

        gameOverPanel.SetActive(true);
    }

    void SpawnItem()
    {
        float spawnX = GetCameraRightX();
        float spawnY = Random.Range(itemSpawnYRange.x, itemSpawnYRange.y);
        Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

        GameObject item = Instantiate(itemPrefab, spawnPosition, Quaternion.identity, itemParent);

        ItemMover mover = item.GetComponent<ItemMover>();
        if (mover == null)
            mover = item.AddComponent<ItemMover>();

        mover.scrollSpeed = scrollSpeed;
        mover.targetCamera = targetCamera != null ? targetCamera : Camera.main;
    }

    void SpawnObstacle()
    {
        float spawnX = GetCameraRightX();

        float[] possibleY = new float[] { -3.4f, -1.3f, -0.5f};
        float spawnY = possibleY[Random.Range(0, possibleY.Length)];

        Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

        GameObject obstacle = Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity, itemParent);

        ItemMover mover = obstacle.GetComponent<ItemMover>();
        if (mover == null)
            mover = obstacle.AddComponent<ItemMover>();

        mover.scrollSpeed = scrollSpeed;
        mover.targetCamera = targetCamera != null ? targetCamera : Camera.main;
        mover.isObstacle = true;
    }
    
    void SpawnPlatform()
    {
        if (platformPrefab == null) return;

        float spawnX = GetCameraRightX();
        Vector3 spawnPosition = new Vector3(spawnX, -1.3f, 0f);

        GameObject platform = Instantiate(platformPrefab, spawnPosition, Quaternion.identity, itemParent);

        Platform platformScript = platform.GetComponent<Platform>();
        if (platformScript != null)
            platformScript.targetCamera = targetCamera != null ? targetCamera : Camera.main;

        currentPlatform = platformScript;

        for (int i = 0; i < bonusItemCount; i++)
        {
            Vector3 itemPos = spawnPosition + new Vector3(i * bonusItemSpacing, -0.8f, 0f);
            GameObject item = Instantiate(itemPrefab, itemPos, Quaternion.identity, itemParent);

            ItemMover mover = item.GetComponent<ItemMover>();

            mover.bonusScore = bonusScoreAmount;

            if (platformScript != null)
                platformScript.AddBounusItem(item);
        }
    }

    public void OnPlatformDestroyed()
    {
        currentPlatform = null;
    }

    float GetCameraRightX()
    {
        Camera cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam == null)
            return 10f;

        float distance = Mathf.Abs(cam.transform.position.z);
        return cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, distance)).x;
    }

    void Retry()
    {
        GameObject[] items = GameObject.FindGameObjectsWithTag("Item");
        foreach (GameObject item in items)
        {
            Destroy(item);
        }

        hp = maxHp;
        score = 0;
        spawnTimer = 0;
        itemSpawnCount = 0;
        distance = 0;
        scrollSpeed = 10f;
        isGameOver = false;

        scoreText.text = $"{score}";
        distanceText.text = $"{distance}m";
        HP3.SetActive(true);
        HP2.SetActive(true);
        HP1.SetActive(true);
        gameOverPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
    }

}
