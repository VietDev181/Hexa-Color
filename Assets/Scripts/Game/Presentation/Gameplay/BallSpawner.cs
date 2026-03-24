using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [Header("Ball Prefabs — đúng thứ tự ColorType enum")]
    [SerializeField] private GameObject[] ballPrefabs; // [0]=Red [1]=Blue [2]=Green [3]=Navy [4]=Purple [5]=Yellow

    [SerializeField] private Transform spawnPoint; // đặt phía trên màn hình

    private BallService ballService;
    private DifficultyService difficultyService;
    private ScoreUseCase scoreUseCase;

    private float timer;
    private bool isActive;

    public void Initialize(BallService ballService,
                           DifficultyService difficultyService,
                           ScoreUseCase scoreUseCase)
    {
        this.ballService = ballService;
        this.difficultyService = difficultyService;
        this.scoreUseCase = scoreUseCase;
        isActive = true;
    }

    public void Stop() => isActive = false;

    private void Update()
    {
        if (!isActive) return;

        timer += Time.deltaTime;

        float interval = difficultyService.GetSpawnInterval(scoreUseCase.GetCurrentScore());

        if (timer >= interval)
        {
            timer = 0f;
            SpawnBall();
        }
    }

    private void SpawnBall()
    {
        ColorType color = ballService.GetRandomColor();
        GameObject prefab = ballPrefabs[(int)color];

        GameObject obj = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        BallView view = obj.GetComponent<BallView>();
        view.Initialize(ballService); // không cần truyền color nữa
    }
}

