using System;
using EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection;
using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.Movement;
using EcsWebinar.Proto.Presentation;
using EcsWebinar.Proto.Steps;
using EcsWebinar.Proto.UnitLifecycle;
using EcsWebinar.Shared;
using EcsWebinar.Shared.UI;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
using VContainer.Unity;

namespace EcsWebinar.Proto
{
    // Сервисы — из контейнера в конструктор, в мир — через AddService; дальше системы берут их через [DI].
    public sealed class ProtoEcsRunner : IStartable, ITickable, IDisposable
    {
        private readonly PointerInput pointerInput;
        private readonly IUnitStatusView statusView;
        private readonly ISpeedControlView speedView;
        private readonly IStopCommandView stopView;
        private readonly ISpawnCommandView spawnView;
        private readonly IDespawnCommandView despawnView;
        private readonly ClickMarker clickMarker;
        private readonly SelectionBox selectionBox;
        private readonly PathService pathService;
        private readonly SceneUnits units;
        private readonly UnitViewPool unitViewPool;
        //private readonly BeaconViewPool beaconViewPool;
        //private readonly BeaconConfig beaconConfig;

        private ProtoWorld world;
        private IProtoSystems systems;

        public ProtoEcsRunner(PointerInput pointerInput, IUnitStatusView statusView, ISpeedControlView speedView,
            IStopCommandView stopView, ISpawnCommandView spawnView, IDespawnCommandView despawnView, ClickMarker clickMarker, 
            SelectionBox selectionBox, PathService pathService, SceneUnits units, UnitViewPool unitViewPool)
        {
            this.pointerInput = pointerInput;
            this.statusView = statusView;
            this.speedView = speedView;
            this.stopView = stopView;
            this.spawnView = spawnView;
            this.despawnView = despawnView;
            this.clickMarker = clickMarker;
            this.selectionBox = selectionBox;
            this.pathService = pathService;
            this.units = units;
            this.unitViewPool = unitViewPool;
            //this.beaconViewPool = beaconViewPool;
            //this.beaconConfig = beaconConfig;
        }

        public void Start()
        {
            var modules = new ProtoModules(
                new AutoInjectModule(injectToServices: true), // заполняет поля [DI] в системах
                new UnityModule(),                            // ProtoUnityAction и отладка мира в Hierarchy
                // Зависимость — раньше зависимого.
                new CoreModule(),
                new MovementModule(),
                new StepsModule(),
                //new BeaconModule(), //disabled
                new SelectionModule(),
                new PresentationModule());

            world = new ProtoWorld(modules.BuildAspect());
            systems = new ProtoSystems(world);
            systems
                // Ключ — тип, под которым их ищет [DI].
                .AddService(pointerInput)
                .AddService(statusView, typeof(IUnitStatusView))
                .AddService(speedView, typeof(ISpeedControlView))
                .AddService(stopView, typeof(IStopCommandView))
                .AddService(spawnView, typeof(ISpawnCommandView))
                .AddService(despawnView, typeof(IDespawnCommandView))
                .AddService(clickMarker)
                .AddService(selectionBox)
                .AddService(pathService)
                .AddService(units)
                .AddService(unitViewPool)
                .AddModule(modules.BuildModule())
                //.AddService(beaconViewPool)
                //.AddService(beaconConfig)
                .Init();
        }

        public void Tick()
        {
            systems?.Run();
        }

        public void Dispose()
        {
            systems?.Destroy();
            systems = null;
            world?.Destroy();
            world = null;
        }
    }
}
