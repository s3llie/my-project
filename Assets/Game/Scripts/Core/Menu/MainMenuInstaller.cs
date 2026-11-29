using Zenject;

public class MainMenuInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<MainMenuView>()
            .FromComponentInHierarchy(true)
            .AsSingle();
    }
}
