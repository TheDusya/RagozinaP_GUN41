using UnityEngine;

namespace EcsWebinar.Shared.Assets._Project.Shared.Scripts
{
    [AddComponentMenu("GameConfigs")]
    public class GameConfig : ScriptableObject
    {
        [SerializeField]
        private int _dragThreshold;
        public int DragThreshold {get => _dragThreshold;}
    }
}
