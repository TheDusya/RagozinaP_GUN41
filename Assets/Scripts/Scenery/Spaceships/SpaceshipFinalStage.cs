using Assets.Scripts.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Scenery.Spaceships
{
    internal class SpaceshipFinalStage : MonoBehaviour, ISceneryState //TODO
    {
        public EntityType Entity => EntityType.Ship5;
        public void Activate() => gameObject.SetActive(true);
        public void Deactivate() => gameObject.SetActive(false);
    }
}
