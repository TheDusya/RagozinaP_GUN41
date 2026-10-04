using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Scenery
{
    public abstract class CompositeScenery : MonoBehaviour
    {
        protected List<ISceneryState> _states;
        protected ISceneryState _currentState;

        private void OnEnable()
        {
            _states = GetComponentsInChildren<ISceneryState>().ToList();
            if (_states.Count == 0)
                Debug.LogError("No states found!");
            if (_states.Select(el => el.Entity).ToHashSet().Count < _states.Count)
                Debug.LogError("Identical entities in scenery states list!");
        }
        public void SetState(EntityType entity)
        {
            bool wasFound = false;
            foreach (var state in _states)
            {
                if (state.Entity == entity)
                {
                    _currentState = state;
                    state.Activate();
                    wasFound = true;
                }
                else
                    state.Deactivate();
            }
            if (!wasFound)
                Debug.LogError($"Entity {entity} not found!");
        }
    }
}
