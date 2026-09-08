using Assets.Scripts;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using UnityEngine;
using Zenject;

public class MainInstaller : MonoInstaller
{
    [SerializeField]
    AimingParameters _aimingParameters;
    [SerializeField]
    GameParameters _gameParameters;
    [SerializeField]
    PlayerParameters _playerParameters;
    [SerializeField]
    PlayerSignalBus _playerSignalBus;
    [SerializeField]
    UIManager _UIManager;
    public override void InstallBindings()
    {
        if (_aimingParameters != null)
            Container.Bind<AimingParameters>().FromInstance(_aimingParameters).AsSingle();
        else
            Debug.LogError("AimingParameters not found!");

        if (_gameParameters != null)
            Container.Bind<GameParameters>().FromInstance(_gameParameters).AsSingle();
        else
            Debug.LogError("GameParameters not found!");

        if (_playerParameters != null)
            Container.Bind<PlayerParameters>().FromInstance(_playerParameters).AsSingle();
        else
            Debug.LogError("PlayerParameters not found!");

        if (_playerSignalBus != null)
            Container.Bind<PlayerSignalBus>().FromInstance(_playerSignalBus).AsSingle();
        else
            Debug.LogError("PlayerSignalBus not found!");

        if (_UIManager != null)
            Container.Bind<UIManager>().FromInstance(_UIManager).AsSingle();
        else
            Debug.LogError("UI manager not found!");
    }
}