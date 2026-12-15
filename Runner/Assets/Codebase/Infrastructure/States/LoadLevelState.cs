using CodeBase.CameraLogic;
using CodeBase.Infrastructure.Factory;
using CodeBase.Infrastructure.Services.PersistentProgress;
using CodeBase.Logic;
using CodeBase.Logic.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace CodeBase.Infrastructure.States
{
  public class LoadLevelState : IPayloadedState<string>
  {
    private const string InitialPointTag = "InitialPoint";

    private readonly GameStateMachine _stateMachine;
    //private readonly SceneLoader _sceneLoader;
    //private readonly LoadingCurtain _loadingCurtain;
    private IGameFactory _gameFactory;
    private IPersistentProgressService _progressService;
    private int _testLevel = 1;

    
   
    [Inject]
    public LoadLevelState(GameStateMachine gameStateMachine, IPersistentProgressService progressService, IGameFactory gameFactory)
    {
      _stateMachine = gameStateMachine;
      _progressService = progressService;
      _gameFactory = gameFactory;
      
    }

    public void Enter(string sceneName)
    {
      //_loadingCurtain.Show();
      _gameFactory.Cleanup();
      var loadScene =  SceneManager.LoadSceneAsync(sceneName);
      loadScene.completed += OnLoaded;
    }

    public void Enter()
    {
    }

    public void Exit()
    {
      //_loadingCurtain.Hide();
    }
    

    private void OnLoaded(AsyncOperation asyncOperation)
    {
      InitGameWorld();
      InformProgressReaders();

      _stateMachine.Enter<GameLoopState>();
    }

    private void InformProgressReaders()
    {
      foreach (ISavedProgressReader progressReader in _gameFactory.ProgressReaders)
        progressReader.LoadProgress(_progressService.Progress);
    }

    private void InitGameWorld()
    {
      GameObject hero = _gameFactory.CreateHero(Vector3.zero);
      _gameFactory.CreateRoad(hero.transform);
      _gameFactory.CreateRoadsideEnvironment(hero.transform);
      var course = hero.AddComponent<RoadCourse>();
      course.Construct(_testLevel);
      InitHud(hero, course);

      CameraFollow(hero);
    }

    private void InitHud(GameObject hero, RoadCourse course)
    {
      GameObject hud = _gameFactory.CreateHud();
      LaneButton.CreatePair(hud.transform, hero.GetComponent<HeroMove>());
      VehicleHud.Create(hud.transform, hero.GetComponent<PlayerVehicle>(), course, Retry, NextLevel);
    }

    private void NextLevel()
    {
      _testLevel = _testLevel == TestCourse.Count ? 1 : _testLevel + 1;
      Retry();
    }

    private void Retry() =>
      _stateMachine.Enter<LoadLevelState, string>(_progressService.Progress.WorldData.LevelName);

    private void CameraFollow(GameObject hero) =>
      Camera.main.GetComponent<CameraFollow>().Follow(hero);
  }
}
