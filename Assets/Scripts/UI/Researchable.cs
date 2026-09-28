using Assets.Scripts.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.UI
{
    public class Researchable : MonoBehaviour
    {
        [Inject]
        TextManager _textManager;
        [SerializeField]
        EntityType entity;
        Outline _outline;

        public void Research() => _textManager.AskForTextAbout(entity);
    }
}
