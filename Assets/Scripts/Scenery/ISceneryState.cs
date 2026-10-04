using UnityEngine;

namespace Assets.Scripts.Scenery
{
    public interface ISceneryState
    {
        public EntityType Entity { get; }
        public void Activate();
        public void Deactivate();
    }
}
