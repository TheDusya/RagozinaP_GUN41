using Assets.Scripts.Utilities.Buses;
using UnityEngine;

namespace Assets.Scripts.Player
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(PlayerOilController))]
    [RequireComponent(typeof(PlayerBaseController))]
    [RequireComponent(typeof(PlayerMovementController))]
    [RequireComponent(typeof(PlayerSignalBus))]
    [RequireComponent(typeof(EquipmentController))]
    internal class PlayerFeaturesController : MonoBehaviour
    {
        private void OnEnable()
        {
            var animator = GetComponent<Animator>();
            var playerSignalBus = GetComponent<PlayerSignalBus>();
            new PlayerAnimationController(animator, playerSignalBus);
        }
    }
}
