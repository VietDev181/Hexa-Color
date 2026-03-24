using UnityEngine;

public class HexRotationService
{
    public float CurrentAngle { get; private set; }

    private const float STEP = 60f;
    private bool isRotating;

    public bool CanRotate => !isRotating;

    public float GetTargetAngle(RotateDirection direction)
    {
        float delta = direction == RotateDirection.Left ? STEP : -STEP;
        CurrentAngle += delta;
        return CurrentAngle;
    }

    public void SetRotating(bool value)
    {
        isRotating = value;
    }
}