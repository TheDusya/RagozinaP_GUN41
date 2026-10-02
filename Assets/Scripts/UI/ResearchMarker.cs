using Assets.Scripts.Utilities.Buses;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ResearchMarker : MonoBehaviour
{
    [Inject]
    PlayerSignalBus _signalBus;
    CanvasRenderer[] _children; //TODO: special class for this?

    private void Start()
    {
        _children = GetComponentsInChildren<CanvasRenderer>();
        foreach (var child in _children)
            child.gameObject.SetActive(false);
    }
    void OnEnable()
    {
        _signalBus.SetMode += SetMode;
    }

    private void SetMode(PlayerMode mode)
    {
        if (mode is PlayerMode.Research)
            foreach (var child in _children)
                child.gameObject.SetActive(true);
        else
            foreach (var child in _children)
                child.gameObject.SetActive(false);
    }
    void OnDisable()
    {
        _signalBus.SetMode -= SetMode;
    }
}
