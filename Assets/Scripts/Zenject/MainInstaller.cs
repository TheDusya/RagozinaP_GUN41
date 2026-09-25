using Assets.Scripts;
using Assets.Scripts.Inventory;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Assets.Scripts.UI;
using Assets.Scripts.Utilities;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MainInstaller : MonoInstaller
{
    [SerializeField]
    PlayerBaseController _player; //no multiplayer
    [SerializeField]
    AimingParameters _aimingParameters;
    [SerializeField]
    GameParameters _gameParameters;
    [SerializeField]
    PlayerParameters _playerParameters;
    [SerializeField]
    PlayerSignalBus _playerSignalBus;
    [SerializeField]
    InventoryBase _inventoryBase;
    [SerializeField, Header("UI")]
    GameObject _slotPrefab;
    [SerializeField]
    GridLayoutGroup _gridLayout;
    [SerializeField]
    InventorySignalBus _inventorySignalBus;
    public override void InstallBindings()
    {
        if (_player != null)
            Container.Bind<PlayerBaseController>().FromInstance(_player).AsSingle();
        else
            Debug.LogError("Player not found!");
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

        if (_inventorySignalBus != null)
            Container.Bind<InventorySignalBus>().FromInstance(_inventorySignalBus).AsSingle();
        else
            Debug.LogError("InventorySignalBus not found!");

        if (_inventoryBase != null)
            Container.Bind<InventoryBase>().FromInstance(_inventoryBase).AsSingle();
        else
            Debug.LogError("InventoryBase not found!");

        Container.BindFactory<InventorySlot, InventorySlotFactory>().FromComponentInNewPrefab(_slotPrefab).UnderTransform(_gridLayout.transform);
    }
}