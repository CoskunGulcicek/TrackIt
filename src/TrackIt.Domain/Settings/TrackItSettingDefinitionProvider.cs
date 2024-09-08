using Volo.Abp.Settings;

namespace TrackIt.Settings;

public class TrackItSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(TrackItSettings.MySetting1));
    }
}
