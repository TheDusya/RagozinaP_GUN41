using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Items.Pickups
{
    public abstract class AreaPickup : MonoBehaviour, IPickable
    {
        public abstract Item Item { get; }
        public abstract void Pick(PlayerBaseController player);
    }
}
