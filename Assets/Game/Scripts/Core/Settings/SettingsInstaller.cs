using Zenject;

public class SettingsInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<SettingsView>()
            .FromComponentInHierarchy(true)
            .AsSingle();
    }
}
