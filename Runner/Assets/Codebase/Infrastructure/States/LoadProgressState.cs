using Codebase.Data;
using CodeBase.Infrastructure.Services.PersistentProgress;
using CodeBase.Infrastructure.Services.SaveLoad;
using Zenject;

namespace CodeBase.Infrastructure.States
{
  public class LoadProgressState : IState
  {
    private GameStateMachine _gameStateMachine;
    private IPersistentProgressService _progressService;
    private ISaveLoadService _saveLoadProgress;
    
    [Inject]
    public void Construct(IPersistentProgressService progressService, ISaveLoadService saveLoadProgress,GameStateMachine gameStateMachine)
    {
      _gameStateMachine = gameStateMachine;
      _progressService = progressService;
      _saveLoadProgress = saveLoadProgress;
    }

    public void Enter()
    {
      LoadProgressOrInitNew();
      _gameStateMachine.Enter<LoadLevelState, string>(_progressService.Progress.WorldData.LevelName);
    }

    public void Exit()
    {
    }

    private void LoadProgressOrInitNew()
    {
      var progress = _saveLoadProgress.LoadProgress() ?? new PlayerProgress("Main");
      // Older saves used properties that JsonUtility did not serialize.
      if (string.IsNullOrEmpty(progress.WorldData?.LevelName))
        progress.WorldData = new WorldData("Main");
      progress.Campaign ??= new Campaign();
      progress.Campaign.Normalize();
      _progressService.Progress = progress;
    }
  }
}
