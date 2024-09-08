using Microsoft.AspNetCore.Builder;
using TrackIt;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
await builder.RunAbpModuleAsync<TrackItWebTestModule>();

public partial class Program
{
}
