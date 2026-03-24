using UnityEngine;

public class BallView : MonoBehaviour
{
    [SerializeField] private ColorType colorType; // set sẵn trên từng Prefab
    [SerializeField] private float fallSpeed = 5f;

    private BallService ballService;
    private bool hasHit;

    public ColorType ColorType => colorType;

    public void Initialize(BallService service)
    {
        ballService = service;
    }

    private void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        var side = other.GetComponent<HexSideView>();
        if (side != null)
        {
            hasHit = true;

            ballService.HandleBallHit(colorType, side.Color);
            Destroy(gameObject);
        }
    }

    private void OnBecameInvisible()
    {
        if (hasHit) return;

        hasHit = true;
        ballService.HandleBallMissed();
        Destroy(gameObject);
    }
}