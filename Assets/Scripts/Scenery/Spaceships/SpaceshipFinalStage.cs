using System;
using UnityEngine;

namespace Assets.Scripts.Scenery.Spaceships
{
    internal class SpaceshipFinalStage : MonoBehaviour, ISceneryState //TODO
    {
        public EntityType Entity => EntityType.Ship5;
        public void Activate() => gameObject.SetActive(true);
        public void Deactivate() => gameObject.SetActive(false);
        public void SendMessage(string message) => throw new NotImplementedException();
    }
}
