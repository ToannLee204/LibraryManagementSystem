using Abp.Application.Navigation;
using Abp.Authorization;
using Abp.Localization;
using InternProject.Authorization;

namespace InternProject.Web.Startup;

/// <summary>
/// This class defines menus for the application.
/// </summary>
public class InternProjectNavigationProvider : NavigationProvider
{
    public override void SetNavigation(INavigationProviderContext context)
    {
        //context.Manager.MainMenu

        //    .AddItem(
        //        new MenuItemDefinition(
        //            PageNames.Tenants,
        //            L("Tenants"),
        //            url: "Tenants",
        //            icon: "fas fa-building",
        //            permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Tenants)
        //        )
        //    )
        //    .AddItem(
        //        new MenuItemDefinition(
        //            PageNames.Users,
        //            L("Users"),
        //            url: "Users",
        //            icon: "fas fa-users",
        //            permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Users)
        //        )
        //    )
        //    .AddItem(
        //        new MenuItemDefinition(
        //            PageNames.Roles,
        //            L("Roles"),
        //            url: "Roles",
        //            icon: "fas fa-theater-masks",
        //            permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Roles)
        //        )
        //    )
        //    .AddItem(new MenuItemDefinition(
        //        "Books",
        //        L("Menu_Books"),
        //        url: "Books",
        //        icon: "fas fa-book"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "Readers",
        //        L("Menu_Readers"),
        //        url: "Readers",
        //        icon: "fas fa-users"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "BorrowTickets",
        //        L("Menu_BorrowTickets"),
        //        url: "BorrowTickets",
        //        icon: "fas fa-clipboard-list"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "Authors",
        //        L("Menu_Authors"),
        //        url: "Authors",
        //        icon: "fas fa-user-edit"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "Categories",
        //        L("Menu_Categories"),
        //        url: "Categories",
        //        icon: "fas fa-tags"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "Publishers",
        //        L("Menu_Publishers"),
        //        url: "Publishers",
        //        icon: "fas fa-building"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "Fines",
        //        L("Menu_Fines"),
        //        url: "Fines",
        //        icon: "fas fa-money-bill-wave"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "ReaderPortal",
        //        L("Menu_ReaderPortal"),
        //        url: "/ReaderPortal",
        //        icon: "fas fa-user"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "ReaderBook",
        //        L("Menu_ReaderBook"),
        //        url: "/ReaderBook",
        //        icon: "fas fa-book-open"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "ReaderFines",
        //        L("Menu_ReaderFines"),
        //        url: "/ReaderFine",
        //        icon: "fas fa-money-check-alt"
        //    ))
        //    .AddItem(new MenuItemDefinition(
        //        "Notifications",
        //        L("Menu_Notifications"),
        //        url: "/Notifications",
        //        icon: "fas fa-bell"
        //    ))
        //            ; 
        context.Manager.MainMenu

            // ================= SYSTEM =================
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Tenants,
                    L("Tenants"),
                    url: "Tenants",
                    icon: "fas fa-building",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Tenants)
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Users,
                    L("Users"),
                    url: "Users",
                    icon: "fas fa-users",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Users)
                )
            )
            .AddItem(
                new MenuItemDefinition(
                    PageNames.Roles,
                    L("Roles"),
                    url: "Roles",
                    icon: "fas fa-theater-masks",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Roles)
                )
            )

            // ================= LIBRARY =================
            .AddItem(new MenuItemDefinition(
                "Books",
                L("Menu_Books"),
                url: "Books",
                icon: "fas fa-book",
                permissionDependency: new SimplePermissionDependency("Pages.Books")
            ))
            .AddItem(new MenuItemDefinition(
                "Authors",
                L("Menu_Authors"),
                url: "Authors",
                icon: "fas fa-user-edit",
                permissionDependency: new SimplePermissionDependency("Pages.Authors")
            ))
            .AddItem(new MenuItemDefinition(
                "Categories",
                L("Menu_Categories"),
                url: "Categories",
                icon: "fas fa-tags",
                permissionDependency: new SimplePermissionDependency("Pages.Categories")
            ))
            .AddItem(new MenuItemDefinition(
                "Publishers",
                L("Menu_Publishers"),
                url: "Publishers",
                icon: "fas fa-building",
                permissionDependency: new SimplePermissionDependency("Pages.Publishers")
            ))

            // ================= BORROW =================
            .AddItem(new MenuItemDefinition(
                "BorrowTickets",
                L("Menu_BorrowTickets"),
                url: "BorrowTickets",
                icon: "fas fa-clipboard-list",
                permissionDependency: new SimplePermissionDependency("Pages.Borrow")
            ))

            // ================= READERS =================
            .AddItem(new MenuItemDefinition(
                "Readers",
                L("Menu_Readers"),
                url: "Readers",
                icon: "fas fa-users",
                permissionDependency: new SimplePermissionDependency("Pages.Readers")
            ))

            // ================= FINES =================
            .AddItem(new MenuItemDefinition(
                "Fines",
                L("Menu_Fines"),
                url: "Fines",
                icon: "fas fa-money-bill-wave",
                permissionDependency: new SimplePermissionDependency("Pages.Fines")
            ))

            // ================= READER UI =================
            .AddItem(new MenuItemDefinition(
                "ReaderPortal",
                L("Menu_ReaderPortal"),
                url: "/ReaderPortal",
                icon: "fas fa-user",
                permissionDependency: new SimplePermissionDependency("Pages.ReaderPortal")
            ))
            .AddItem(new MenuItemDefinition(
                "ReaderBook",
                L("Menu_ReaderBook"),
                url: "/ReaderBook",
                icon: "fas fa-book-open",
                permissionDependency: new SimplePermissionDependency("Pages.ReaderBook")
            ))
            .AddItem(new MenuItemDefinition(
                "ReaderFines",
                L("Menu_ReaderFines"),
                url: "/ReaderFine",
                icon: "fas fa-money-check-alt",
                permissionDependency: new SimplePermissionDependency("Pages.ReaderFines")
            ))
            .AddItem(new MenuItemDefinition(
                "Notifications",
                L("Menu_Notifications"),
                url: "/Notifications",
                icon: "fas fa-bell",
                permissionDependency: new SimplePermissionDependency("Pages.Notifications")
            ));
    }

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, InternProjectConsts.LocalizationSourceName);
    }
}