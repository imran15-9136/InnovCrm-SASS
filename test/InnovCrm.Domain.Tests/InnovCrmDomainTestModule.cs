using Volo.Abp.Modularity;

namespace InnovCrm;

[DependsOn(
    typeof(InnovCrmDomainModule),
    typeof(InnovCrmTestBaseModule)
)]
public class InnovCrmDomainTestModule : AbpModule
{

}
