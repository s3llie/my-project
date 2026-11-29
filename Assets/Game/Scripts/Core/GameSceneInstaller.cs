using UnityEngine;
using Zenject;

public class GameSceneInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<InputService>()
            .AsSingle()
            .NonLazy();

        Container.BindInterfacesAndSelfTo<VisualEffectsService>()
            .FromComponentInHierarchy()
            .AsSingle()
            .NonLazy();

        Container.BindInterfacesAndSelfTo<PeepholeController>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.BindInterfacesAndSelfTo<RadioController>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.BindInterfacesAndSelfTo<PlayerMovement>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.BindInterfacesTo<PeepholeView>()
            .FromComponentInHierarchy()
            .AsSingle();

        Container.BindInterfacesTo<RadioView>()
            .FromComponentInHierarchy()
            .AsSingle();
        
        Container.BindInterfacesTo<DialogueService>()
        .FromComponentInHierarchy()
        .AsSingle()
        .NonLazy();

        Container.BindInterfacesTo<NoteView>()
            .FromComponentInHierarchy()
            .AsSingle()
            .NonLazy();

        Container.BindInterfacesTo<CrosshairView>()
            .FromComponentInHierarchy(true)
            .AsSingle()
            .NonLazy();

        Container.BindInterfacesTo<StoryProgressService>()
            .FromComponentInHierarchy(true)
            .AsSingle()
            .NonLazy();
        Container.BindInterfacesTo<PauseMenuView>()
            .FromComponentInHierarchy(true)
            .AsSingle();

    }
}
