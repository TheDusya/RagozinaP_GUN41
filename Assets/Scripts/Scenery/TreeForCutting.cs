using Assets.Scripts.Items.Instruments;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Interaction.Interactables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zenject;

namespace Assets.Scripts.Scenery
{
    public class TreeForCutting : InteractableWithInstrument
    {
        Random _random;
        List<EntityType> _possibleDrops;
        (int min, int max) _dropAmountRange;

        [Inject]
        private void OnInject(SurroundingsParameters surroundingsParameters)
        {
            _random = new();
            _requiredInstrumentType = surroundingsParameters.InstrumentForTreeCutting;
            _possibleDrops = surroundingsParameters.DropFromTree;
            _dropAmountRange = (surroundingsParameters.DropFromTreeMin, surroundingsParameters.DropFromTreeMax);
        }
        public (EntityType type, int amount) GetRandomDrop() => 
            (_possibleDrops[_random.Next(_possibleDrops.Count)], _random.Next(_dropAmountRange.min, _dropAmountRange.max + 1));
        public override void Interact(PlayerBaseController player)
        {
            var (type, amount) = GetRandomDrop();
            player.Obtain(type, amount);
        }
    }
}
