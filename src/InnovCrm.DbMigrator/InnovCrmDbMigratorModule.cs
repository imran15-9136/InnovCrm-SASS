using InnovCrm.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace InnovCrm.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(InnovCrmEntityFrameworkCoreModule),
    typeof(InnovCrmApplicationContractsModule)
)]
public class InnovCrmDbMigratorModule : AbpModule
{
}
