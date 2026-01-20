using Volo.Abp.Modularity;

namespace InnovCrm;

public abstract class InnovCrmApplicationTestBase<TStartupModule> : InnovCrmTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
