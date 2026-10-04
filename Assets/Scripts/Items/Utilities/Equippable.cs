using Assets.Scripts.Utilities;
using System;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Items.Utilities
{
    public abstract class Equippable : MonoBehaviour
    {
        [SerializeField]
        protected Transform _handle;
        [SerializeField]
        protected Item _item;
        public Transform Handle { get => _handle; }
        public EntityType EntityType => _item.EntityType;
        public void Equip(Character wielder)
        {
            throw new NotImplementedException();
        }
        public void MakeSound()
        {
            throw new NotImplementedException();
        }
        public bool IsRightEntity(EntityType entity) => EntityType == entity;
    }
}
