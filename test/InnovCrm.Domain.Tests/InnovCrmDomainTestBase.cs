using Volo.Abp.Modularity;

namespace InnovCrm;

/* Inherit from this class for your domain layer tests. */
public abstract class InnovCrmDomainTestBase<TStartupModule> : InnovCrmTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
