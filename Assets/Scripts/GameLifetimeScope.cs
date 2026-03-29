using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<GridManager>();
        builder.RegisterComponentInHierarchy<InputManager>();
        builder.RegisterEntryPoint<GameManager>();
    }
}
