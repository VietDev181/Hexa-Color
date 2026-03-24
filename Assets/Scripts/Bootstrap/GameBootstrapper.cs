using UnityEngine;
using System.Collections.Generic;

public class GameBootstrapper : MonoBehaviour
{
    [SerializeField] private AudioService audioServiceMono;
    [SerializeField] private GameController gameController;
    [SerializeField] private HexController hexController;
    [SerializeField] private BallSpawner ballSpawner;
    [SerializeField] private UIGame uiGame;
    [SerializeField] private UISetting uiSetting;

    private void Awake()
    {
        // Infrastructure
        IAudioService audio = audioServiceMono;
        SaveSystem saveSystem = new SaveSystem();
        ScoreModel scoreModel = new ScoreModel(saveSystem.LoadHighScore());
        ScoreUseCase scoreUseCase = new ScoreUseCase(scoreModel);

        // Core
        GameService gameService = new GameService(scoreUseCase);
        HexRotationService hexRotationService = new HexRotationService();
        DifficultyService difficultyService = new DifficultyService();

        hexController.Initialize(hexRotationService);
        BallService ballService = new BallService(gameService);

        // State machine
        var states = new Dictionary<GameStateType, IGameState>
        {
            { GameStateType.Playing, new PlayingState(gameService) },
            { GameStateType.GameOver, new GameOverState() }
        };

        GameStateMachine stateMachine = new GameStateMachine(states);
        gameService.SetStateMachine(stateMachine);

        gameService.OnGameOver += (_, __) => ballSpawner.Stop();

        // Inject
        gameController.Initialize(gameService, saveSystem, audio);
        ballSpawner.Initialize(ballService, difficultyService, scoreUseCase);
        uiGame.Initialize(audio);
        uiSetting.Initialize(audio);

        // Start game
        stateMachine.ChangeState(GameStateType.Playing);
    }
}