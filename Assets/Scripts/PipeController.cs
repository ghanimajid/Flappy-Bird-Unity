using UnityEngine;

public class PipeController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float hideXPosition = -10f;

    private PipeSpawner Spawner;
    private ScoreZone scoreZone;

    void Awake()
    {
        scoreZone = GetComponentInChildren<ScoreZone>(); // looks inside the prefab and gets scorezone
    }
    private void OnEnable()
    {
        scoreZone.ResetScoreZone();
    }
    private void Update()
    {
        if (GameManager.Instance.GameState != GameState.Playing) return;
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < hideXPosition)
        {
            Spawner.ReturntoPool(this);
        }
    }
    public void Initialize(PipeSpawner pipeSpawner)
    {
        Spawner = pipeSpawner;
    }

}
