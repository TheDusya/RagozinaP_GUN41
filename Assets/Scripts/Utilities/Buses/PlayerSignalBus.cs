using Assets.Scripts.Items.Utilities;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Utilities.Buses
{
    public class PlayerSignalBus : MonoBehaviour
    {
        public event Action<MovementDirection, bool> Move;
        public event Action<bool> Jump;
        public event Action<bool> Run;
        public event Action<bool> Aim;
        public event Action<Vector2> MoveCamera;
        public event Action Click;

        public event Action<Item, int> Obtain;
        public event Action<Item> Equip;
        public event Action InventoryFull;

        public event Action<float> AddFuel;
        public event Action<float> TakeDamage;
        public event Action<float> FuelTick;
        public event Action Die;

        public event Action<PlayerMode> SetMode;

        public void OnForward(InputValue value) => Move?.Invoke(MovementDirection.Forward, value.isPressed);
        public void OnBack(InputValue value) => Move?.Invoke(MovementDirection.Backward, value.isPressed);
        public void OnRight(InputValue value) => Move?.Invoke(MovementDirection.Right, value.isPressed);
        public void OnLeft(InputValue value) => Move?.Invoke(MovementDirection.Left, value.isPressed);
        public void OnRun(InputValue value) => Run?.Invoke(value.isPressed);
        public void OnAim(InputValue value) =>  Aim?.Invoke(value.isPressed);
        public void OnMouseMove(InputValue value) => MoveCamera?.Invoke(value.Get<Vector2>());
        public void OnClick() => Click?.Invoke();
        public void OnJump() => Jump?.Invoke(true);
        public void OnLand() => Jump?.Invoke(false);

        public void OnObtain(Item item, int number = 1) => Obtain?.Invoke(item, number);
        public void OnEquip(Item item) => Equip?.Invoke(item);
        public void OnInventaryFull() => InventoryFull?.Invoke();

        public void OnAddFuel(float amount) => AddFuel?.Invoke(amount);
        public void OnTakeDamage(float amount) => TakeDamage?.Invoke(amount);
        public void OnFuelTick(float current) => FuelTick?.Invoke(current);
        public void OnDie() => Die?.Invoke();

        public void OnSetMode(PlayerMode mode) => SetMode?.Invoke(mode);

    }
}
