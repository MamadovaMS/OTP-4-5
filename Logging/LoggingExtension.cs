using Unity;
using Unity.Extension;
using Unity.Lifetime;

namespace Lab4_Polyclinic.Logging;

public class LoggingExtension : UnityContainerExtension
{
    protected override void Initialize()
    {
        Container.RegisterType(typeof(ILogger<>), typeof(SerilogLogger<>), new TransientLifetimeManager());
    }
}
