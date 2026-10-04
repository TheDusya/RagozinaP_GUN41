using Assets.Scripts;
using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Assets.Scripts.Text;
using Assets.Scripts.UI;
using Assets.Scripts.Utilities;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Dictionaries;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MainInstaller : MonoInstaller
{
    [SerializeField]
    PlayerBaseController _player; //no multiplayer
    [SerializeField, Header("Parameters")]
    AimingParameters _aimingParameters;
    [SerializeField]
    GameParameters _gameParameters;
    [SerializeField]
    PlayerParameters _playerParameters;
    [SerializeField]
    SurroundingsParameters _surroundingsParameters;
    [SerializeField, Header("UI")]
    GameObject _inventorySlotPrefab;
    [SerializeField]
    GameObject _craftSlotInventorySlotPrefab;
    [SerializeField]
    GridLayoutGroup _inventoryGridLayout;
    [SerializeField]
    GridLayoutGroup _craftInventoryGridLayout;
    [SerializeField, Header("Buses")]
    PlayerSignalBus _playerSignalBus;
    [SerializeField]
    UISignalBus _UISignalBus;
    [SerializeField]
    EnvironmentSignalBus _environmentSignalBus; //TODO: maybe get rid of it
    [SerializeField, Header("Dictionaries")]
    EquippableStorage _equippableStorage;
    [SerializeField]
    LanguageSetsDictionary _languageSetsDictionary;
    [SerializeField]
    ItemDictionary _itemDictionary;
    public override void InstallBindings()
    {
        if (_player != null)
            Container.Bind<PlayerBaseController>().FromInstance(_player).AsSingle();
        else
            Debug.LogError("Player not found!");
        if (_aimingParameters != null)
        //Parameters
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

        if (_surroundingsParameters != null)
            Container.Bind<SurroundingsParameters>().FromInstance(_surroundingsParameters).AsSingle();
        else
            Debug.LogError("SurroundingsParameters not found!");
        //Buses
        if (_playerSignalBus != null)
            Container.Bind<PlayerSignalBus>().FromInstance(_playerSignalBus).AsSingle();
        else
            Debug.LogError("PlayerSignalBus not found!");

        if (_UISignalBus != null)
            Container.Bind<UISignalBus>().FromInstance(_UISignalBus).AsSingle();
        else
            Debug.LogError("UISignalBus not found!");

        if (_environmentSignalBus != null)
            Container.Bind<EnvironmentSignalBus>().FromInstance(_environmentSignalBus).AsSingle();
        else
            Debug.LogError("EnvironmentSignalBus not found!");
        //Dictionaries
        if (_languageSetsDictionary != null)
            Container.Bind<LanguageSetsDictionary>().FromInstance(_languageSetsDictionary).AsSingle();
        else
            Debug.LogError("Text Manager not found!");

        if (_equippableStorage != null)
            Container.Bind<EquippableStorage>().FromInstance(_equippableStorage).AsSingle();
        else
            Debug.LogError("Equippable storage not found!");

        if (_itemDictionary != null)
            Container.Bind<ItemDictionary>().FromInstance(_itemDictionary).AsSingle();
        else
            Debug.LogError("Item dictionary not found!");

        Container.BindFactory<InventorySlot, InventorySlotFactory>().FromComponentInNewPrefab(_inventorySlotPrefab).UnderTransform(_inventoryGridLayout.transform);
        Container.BindFactory<DragNDropSlot, DragNDropSlotFactory>().FromComponentInNewPrefab(_craftSlotInventorySlotPrefab).UnderTransform(_craftInventoryGridLayout.transform);
    }
}