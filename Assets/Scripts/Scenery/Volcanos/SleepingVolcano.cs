using UnityEngine;

namespace Assets.Scripts.Scenery
{
    public class SleepingVolcano : MonoBehaviour, ISceneryState
    {
        public EntityType Entity => EntityType.VolcanoAtDay;
        public void Activate() => gameObject.SetActive(true);
        public void Deactivate() => gameObject.SetActive(false);
    }
}
