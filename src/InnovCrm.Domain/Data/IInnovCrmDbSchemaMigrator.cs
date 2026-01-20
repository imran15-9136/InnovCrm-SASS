using System.Threading.Tasks;

namespace InnovCrm.Data;

public interface IInnovCrmDbSchemaMigrator
{
    Task MigrateAsync();
}
