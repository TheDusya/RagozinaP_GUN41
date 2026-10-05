using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    public class PlayerBaseController : MonoBehaviour
    {
        private EquipmentController _equipment;
        public Equippable CurrentEquippable { get => _equipment.CurrentEquippable; }
        private PlayerSignalBus _signalBus;
        public float Speed { get; private set; }

        [Inject]
        private void Inject(PlayerSignalBus signalBus)
        {
            _signalBus = signalBus;
            _equipment = GetComponent<EquipmentController>();
            if (_equipment == null)
                Debug.LogError("No equipment controller!");
        }

        private void OnEnable()
        {
            _signalBus.Die += Die;
        }

        public void Obtain(EntityType item, int number = 1) => _signalBus.OnObtain(item, number);
        public void Lose(EntityType item) => _signalBus.OnLose(item);
        public void Unequip() => _signalBus.OnUnequip();
        public void TakeDamage(float damage) => _signalBus.OnTakeDamage(damage);
        public void AddFuel(float healingPower) => _signalBus.OnAddFuel(healingPower);
        public void Die()
        {
            throw new System.NotImplementedException();
        }
        public void OnDisable()
        {
            _signalBus.Die -= Die;
        }
    }
}
