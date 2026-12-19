using CodeBase.CameraLogic;
using CodeBase.Infrastructure.Factory;
using CodeBase.Infrastructure.Services.PersistentProgress;
using CodeBase.Logic;
using CodeBase.Logic.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using CodeBase.Infrastructure.Services.SaveLoad;
using CodeBase.UI;
using UnityEngine.UI;
using Zenject;

namespace CodeBase.Infrastructure.States
{
  public class LoadLevelState : IPayloadedState<string>
  {
    private readonly GameStateMachine _stateMachine;
    private readonly IGameFactory _gameFactory;
    private readonly IPersistentProgressService _progressService;
    private readonly ISaveLoadService _saves;
    private int _level;
    private bool _loading;

    [Inject]
    public LoadLevelState(GameStateMachine gameStateMachine, IPersistentProgressService progressService,
      IGameFactory gameFactory, ISaveLoadService saves)
    {
      _stateMachine = gameStateMachine;
      _progressService = progressService;
      _gameFactory = gameFactory;
      _saves = saves;
    }

    public void Enter(string sceneName)
    {
      _loading = true;
      DriveAudio.Current.StopDrive();
      _gameFactory.Cleanup();
      var loadScene =  SceneManager.LoadSceneAsync(sceneName);
      loadScene.completed += OnLoaded;
    }

    public void Enter() { }
    public void Exit() { }

    private void Navigate(int level)
    {
      if (_loading || (level != 0 && !_progressService.Progress.Campaign.Open(level))) return;
      _level = level;
      _stateMachine.Enter<LoadLevelState,string>(_progressService.Progress.WorldData.LevelName);
    }

    private void OnLoaded(AsyncOperation operation)
    {
      GameObject hero = _gameFactory.CreateHero(Vector3.zero);
      if (_level > 0)
      {
        _gameFactory.CreateRoad(hero.transform);
        if (_level <= 4) _gameFactory.CreateRoadsideEnvironment(hero.transform);
        else new GameObject("District").AddComponent<ChapterScenery>().Construct(hero.transform,_level);
      }
      GameObject hud = _gameFactory.CreateHud();
      hud.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
      foreach (var reader in _gameFactory.ProgressReaders)
        reader.LoadProgress(_progressService.Progress);
      var vehicle = hero.GetComponent<PlayerVehicle>();
      if (_level == 0)
      {
        hero.GetComponent<HeroMove>().enabled = false;
        new CampaignMenu(hud.transform,_progressService.Progress,vehicle,Navigate,_saves.SaveProgress).Home();
      }
      else StartCourse(hero,hud.transform,vehicle);
      _stateMachine.Enter<GameLoopState>();
      _loading = false;
    }

    private void StartCourse(GameObject hero, Transform hud, PlayerVehicle vehicle)
    {
      var course = hero.AddComponent<RoadCourse>();
      course.Construct(_level);
      DriveAudio.Current.StartDrive(vehicle,course);
      LaneButton.CreatePair(hud,hero.GetComponent<HeroMove>());
      VehicleHud.Create(hud,vehicle,course);
      SettingsPanel.Add(hud,hero.GetComponent<HeroMove>(),()=>Navigate(0),QuitGame);
      var results = new RunResults(hud,_level,Navigate);
      bool ended = false;
      vehicle.ChangeHealth += () =>
      {
        if (_loading || ended || vehicle.Current > 0) return;
        ended = true;
        results.Defeat();
      };
      course.Finished += () =>
      {
        if (_loading || ended) return;
        ended = true;
        var campaign = _progressService.Progress.Campaign;
        bool first = !campaign.Completed(course.Level);
        int earned = campaign.Complete(course.Level,course.Coins,course.TotalCoins,vehicle.TookDamage);
        _saves.SaveProgress();
        results.Victory(earned,campaign.Awards[course.Level-1],campaign.Stars,course.Coins,course.TotalCoins,first);
      };
      Camera.main.GetComponent<CameraFollow>().Follow(hero);
    }

    private void QuitGame()
    {
      _saves.SaveProgress();
#if UNITY_EDITOR
      UnityEditor.EditorApplication.ExitPlaymode();
#else
      Application.Quit();
#endif
    }
  }
}
