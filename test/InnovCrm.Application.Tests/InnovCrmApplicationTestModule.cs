using Volo.Abp.Modularity;

namespace InnovCrm;

[DependsOn(
    typeof(InnovCrmApplicationModule),
    typeof(InnovCrmDomainTestModule)
)]
public class InnovCrmApplicationTestModule : AbpModule
{

}
