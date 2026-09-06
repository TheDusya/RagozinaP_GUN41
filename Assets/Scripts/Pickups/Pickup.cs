using UnityEngine;

namespace Assets.Scripts.Pickups
{
    public abstract class Pickup : MonoBehaviour
    {
        public abstract void ApplyPickup(Character character);
    }
}
