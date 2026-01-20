using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace InnovCrm.Data;

/* This is used if database provider does't define
 * IInnovCrmDbSchemaMigrator implementation.
 */
public class NullInnovCrmDbSchemaMigrator : IInnovCrmDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
