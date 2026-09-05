using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(PlayerSignalBus))]
    internal class PlayerFeaturesCreator : MonoBehaviour
    {
        [Inject]
        private void OnEnable()
        {
            var animator = GetComponent<Animator>();
            var playerSignalBus = GetComponent<PlayerSignalBus>();
            new PlayerAnimationController(animator, playerSignalBus);
        }
    }
}
