using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class EpisodeSelectInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<EpisodeSelectView>()
            .FromComponentInHierarchy(true)
            .AsSingle();
    }
}

