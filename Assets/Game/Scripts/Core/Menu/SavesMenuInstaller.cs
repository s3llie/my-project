using Zenject;

public class SavesMenuInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<SavesMenuView>()
            .FromComponentInHierarchy(true)
            .AsSingle();
    }
}
