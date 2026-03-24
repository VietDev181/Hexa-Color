using System;

public class BallService
{
    private readonly GameService gameService;

    private static readonly ColorType[] AllColors = (ColorType[])Enum.GetValues(typeof(ColorType));

    public BallService(GameService gameService)
    {

        this.gameService = gameService;
    }

    public void HandleBallHit(ColorType ballColor, ColorType sideColor)
    {
        if (ballColor == sideColor)
            gameService.AddScore(1);
        else
            gameService.GameOver();
    }

    public void HandleBallMissed()
    {
        gameService.GameOver();
    }

    public ColorType GetRandomColor()
    {
        return AllColors[UnityEngine.Random.Range(0, AllColors.Length)];
    }
}