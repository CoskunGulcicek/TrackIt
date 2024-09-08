using System.Threading.Tasks;

namespace TrackIt.Data;

public interface ITrackItDbSchemaMigrator
{
    Task MigrateAsync();
}
