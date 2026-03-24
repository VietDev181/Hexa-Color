using UnityEngine;
using DG.Tweening;

public class HexController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform hexTransform;

    [Header("6 cánh — kéo vào không cần đúng thứ tự")]
    [SerializeField] private HexSideView[] sides;

    [Header("Settings")]
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private Ease ease = Ease.OutBack;

    private HexRotationService rotationService;

    public void Initialize(HexRotationService service)
    {
        rotationService = service;
    }

    private void Update()
    {
        if (!rotationService.CanRotate) return;

        if (Input.GetMouseButtonDown(0))
            HandleTap(Input.mousePosition);

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            HandleTap(Input.GetTouch(0).position);
    }

    private void HandleTap(Vector2 screenPos)
    {
        RotateDirection dir = screenPos.x < Screen.width / 2f
            ? RotateDirection.Left
            : RotateDirection.Right;

        Rotate(dir);
    }

    private void Rotate(RotateDirection dir)
    {
        float targetAngle = rotationService.GetTargetAngle(dir);

        rotationService.SetRotating(true);

        hexTransform
            .DORotate(new Vector3(0, 0, targetAngle), duration, RotateMode.FastBeyond360)
            .SetEase(ease)
            .OnComplete(() => rotationService.SetRotating(false));
    }
}