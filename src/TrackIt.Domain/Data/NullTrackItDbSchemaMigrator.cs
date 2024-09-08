using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace TrackIt.Data;

/* This is used if database provider does't define
 * ITrackItDbSchemaMigrator implementation.
 */
public class NullTrackItDbSchemaMigrator : ITrackItDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
