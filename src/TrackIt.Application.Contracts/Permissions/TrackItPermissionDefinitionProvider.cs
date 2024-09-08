using TrackIt.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace TrackIt.Permissions;

public class TrackItPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(TrackItPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(TrackItPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(TrackItPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(TrackItPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(TrackItPermissions.Books.Delete, L("Permission:Books.Delete"));

        var productsPermission = myGroup.AddPermission(TrackItPermissions.Products.Default, L("Permission:Products"));
        productsPermission.AddChild(TrackItPermissions.Products.Create, L("Permission:Products.Create"));
        productsPermission.AddChild(TrackItPermissions.Products.Edit, L("Permission:Products.Edit"));
        productsPermission.AddChild(TrackItPermissions.Products.Delete, L("Permission:Products.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(TrackItPermissions.GroupName, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TrackItResource>(name);
    }
}
