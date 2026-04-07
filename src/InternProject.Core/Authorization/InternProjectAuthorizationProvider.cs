using Abp.Authorization;
using Abp.Localization;
using Abp.MultiTenancy;

namespace InternProject.Authorization;

public class InternProjectAuthorizationProvider : AuthorizationProvider
{
    public override void SetPermissions(IPermissionDefinitionContext context)
    {
        context.CreatePermission(PermissionNames.Pages_Users, L("Users"));
        context.CreatePermission(PermissionNames.Pages_Users_Activation, L("UsersActivation"));
        context.CreatePermission(PermissionNames.Pages_Roles, L("Roles"));
        context.CreatePermission(PermissionNames.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);


        // ================= BOOKS =================
        var books = context.CreatePermission("Pages.Books", L("Books"));
        books.CreateChildPermission("Pages.Books.Create", L("CreateBook"));
        books.CreateChildPermission("Pages.Books.Edit", L("EditBook"));
        books.CreateChildPermission("Pages.Books.Delete", L("DeleteBook"));
        books.CreateChildPermission("Pages.Books.View", L("ViewBook"));

        // ================= AUTHORS =================
        var authors = context.CreatePermission("Pages.Authors", L("Authors"));
        authors.CreateChildPermission("Pages.Authors.Create", L("CreateAuthor"));
        authors.CreateChildPermission("Pages.Authors.Edit", L("EditAuthor"));
        authors.CreateChildPermission("Pages.Authors.Delete", L("DeleteAuthor"));
        authors.CreateChildPermission("Pages.Authors.View", L("ViewAuthor"));


        // ================= PUBLISHERS =================
        var publishers = context.CreatePermission("Pages.Publishers", L("Publishers"));
        publishers.CreateChildPermission("Pages.Publishers.Create", L("CreatePublisher"));
        publishers.CreateChildPermission("Pages.Publishers.Edit", L("EditPublisher"));
        publishers.CreateChildPermission("Pages.Publishers.Delete", L("DeletePublisher"));
        publishers.CreateChildPermission("Pages.Publishers.View", L("ViewPublisher"));

        // ================= CATEGORIES =================
        var categories = context.CreatePermission("Pages.Categories", L("Categories"));
        categories.CreateChildPermission("Pages.Categories.Create", L("CreateCategory"));
        categories.CreateChildPermission("Pages.Categories.Edit", L("EditCategory"));
        categories.CreateChildPermission("Pages.Categories.Delete", L("DeleteCategory"));
        categories.CreateChildPermission("Pages.Categories.View", L("ViewCategory"));

        // ================= BORROW =================
        var borrow = context.CreatePermission("Pages.Borrow", L("Borrow"));
        borrow.CreateChildPermission("Pages.Borrow.Create", L("CreateBorrow"));
        borrow.CreateChildPermission("Pages.Borrow.Return", L("ReturnBook"));
        borrow.CreateChildPermission("Pages.Borrow.Approve", L("ApproveBorrow"));
        borrow.CreateChildPermission("Pages.Borrow.View", L("ViewBorrow"));

        // ================= READERS =================
        var readers = context.CreatePermission("Pages.Readers", L("Readers"));
        readers.CreateChildPermission("Pages.Readers.Create", L("CreateReader"));
        readers.CreateChildPermission("Pages.Readers.Edit", L("EditReader"));
        readers.CreateChildPermission("Pages.Readers.Delete", L("DeleteReader"));

        // ================= FINES =================
        var fines = context.CreatePermission("Pages.Fines", L("Fines"));
        fines.CreateChildPermission("Pages.Fines.Pay", L("PayFine"));

        // ================= READER UI =================
        context.CreatePermission("Pages.ReaderPortal", L("ReaderPortal"));
        context.CreatePermission("Pages.ReaderBook", L("ReaderBook"));
        context.CreatePermission("Pages.ReaderFines", L("ReaderFines"));
        context.CreatePermission("Pages.Notifications", L("Notifications"));
    }

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, InternProjectConsts.LocalizationSourceName);
    }
}
