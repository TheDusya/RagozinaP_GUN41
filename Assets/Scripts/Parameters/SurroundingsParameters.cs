using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Parameters
{
    [CreateAssetMenu(fileName = "SurroundingsParameters")]
    public class SurroundingsParameters : ScriptableObject
    {
        [SerializeField, Header("Tree")]
        private List<EntityType> _dropFromTree;
        public List<EntityType> DropFromTree { get => _dropFromTree; }
        [SerializeField]
        private int _dropFromTreeMin;
        public int DropFromTreeMin{ get => _dropFromTreeMin; }
        [SerializeField]
        private int _dropFromTreeMax;
        public int DropFromTreeMax{ get => _dropFromTreeMax; }
        [SerializeField]
        private float _oilExtractedFromTree;
        public float OilExtractedFromTree { get => _oilExtractedFromTree; }
        [SerializeField]
        private EntityType _instrumentForTreeCutting;
        public EntityType InstrumentForTreeCutting { get => _instrumentForTreeCutting; }
        [SerializeField]
        private EntityType _instrumentForOilExtraction;
        public EntityType InstrumentForOilExtraction { get => _instrumentForOilExtraction; }
    }
}
