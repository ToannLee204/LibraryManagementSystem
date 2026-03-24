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
        context.Manager.MainMenu
                //.AddItem(
                //    new MenuItemDefinition(
                //        PageNames.About,
                //        L("About"),
                //        url: "About",
                //        icon: "fas fa-info-circle"
                //    )
                //)
                //.AddItem(
                //    new MenuItemDefinition(
                //        PageNames.Home,
                //        L("HomePage"),
                //        url: "",
                //        icon: "fas fa-home",
                //        requiresAuthentication: true
                //    )
                //).AddItem(
                //    new MenuItemDefinition(
                //        PageNames.Tenants,
                //        L("Tenants"),
                //        url: "Tenants",
                //        icon: "fas fa-building",
                //        permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Tenants)
                //    )
                //).AddItem(
                //    new MenuItemDefinition(
                //        PageNames.Users,
                //        L("Users"),
                //        url: "Users",
                //        icon: "fas fa-users",
                //        permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Users)
                //    )
                //).AddItem(
                //    new MenuItemDefinition(
                //        PageNames.Roles,
                //        L("Roles"),
                //        url: "Roles",
                //        icon: "fas fa-theater-masks",
                //        permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Roles)
                //    )
                //)
                //.AddItem( // Menu items below is just for demonstration!
                //    new MenuItemDefinition(
                //        "MultiLevelMenu",
                //        L("MultiLevelMenu"),
                //        icon: "fas fa-circle"
                //    ).AddItem(
                //        new MenuItemDefinition(
                //            "AspNetBoilerplate",
                //            new FixedLocalizableString("ASP.NET Boilerplate"),
                //            icon: "far fa-circle"
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetBoilerplateHome",
                //                new FixedLocalizableString("Home"),
                //                url: "https://aspnetboilerplate.com?ref=abptmpl",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetBoilerplateTemplates",
                //                new FixedLocalizableString("Templates"),
                //                url: "https://aspnetboilerplate.com/Templates?ref=abptmpl",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetBoilerplateSamples",
                //                new FixedLocalizableString("Samples"),
                //                url: "https://aspnetboilerplate.com/Samples?ref=abptmpl",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetBoilerplateDocuments",
                //                new FixedLocalizableString("Documents"),
                //                url: "https://aspnetboilerplate.com/Pages/Documents?ref=abptmpl",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        )
                //    ).AddItem(
                //        new MenuItemDefinition(
                //            "AspNetZero",
                //            new FixedLocalizableString("ASP.NET Zero"),
                //            icon: "far fa-circle"
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetZeroHome",
                //                new FixedLocalizableString("Home"),
                //                url: "https://aspnetzero.com?ref=abptmpl",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetZeroFeatures",
                //                new FixedLocalizableString("Features"),
                //                url: "https://aspnetzero.com/Features?ref=abptmpl",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetZeroPricing",
                //                new FixedLocalizableString("Pricing"),
                //                url: "https://aspnetzero.com/Pricing?ref=abptmpl#pricing",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetZeroFaq",
                //                new FixedLocalizableString("Faq"),
                //                url: "https://aspnetzero.com/Faq?ref=abptmpl",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        ).AddItem(
                //            new MenuItemDefinition(
                //                "AspNetZeroDocuments",
                //                new FixedLocalizableString("Documents"),
                //                url: "https://aspnetzero.com/Documents?ref=abptmpl",
                //                icon: "far fa-dot-circle",
                //                target: "_blank"
                //            )
                //        )
                //    )
                //);

                //.AddItem(
                //    new MenuItemDefinition(
                //        "LibraryManagement",
                //        new FixedLocalizableString("Quản lý Thư viện"),
                //        icon: "fas fa-book-reader"
                //    )
                    .AddItem(new MenuItemDefinition(
                        "Books",
                        new FixedLocalizableString("1. Quản lý Sách"),
                        url: "Books", 
                        icon: "fas fa-book"
                    ))
                    .AddItem(new MenuItemDefinition(
                        "Readers",
                        new FixedLocalizableString("2. Quản lý Độc giả"),
                        url: "Readers",
                        icon: "fas fa-users"
                    ))
                    .AddItem(new MenuItemDefinition(
                        "BorrowTickets",
                        new FixedLocalizableString("3. Phiếu Mượn - Trả"),
                        url: "BorrowTickets",
                        icon: "fas fa-clipboard-list"
                    ))

                

                //.AddItem(
                //    new MenuItemDefinition(
                //        "CategoryManagement",
                //        new FixedLocalizableString("Quản lý Danh mục"),
                //        icon: "fas fa-cogs"
                //    )
                    .AddItem(new MenuItemDefinition(
                        "Authors",
                        new FixedLocalizableString("Tác giả"),
                        url: "Authors",
                        icon: "fas fa-user-edit"
                    ))
                    .AddItem(new MenuItemDefinition(
                        "Categories",
                        new FixedLocalizableString("Thể loại"),
                        url: "Categories",
                        icon: "fas fa-tags"
                    ))
                    .AddItem(new MenuItemDefinition(
                        "Publishers",
                        new FixedLocalizableString("Nhà xuất bản"),
                        url: "Publishers",
                        icon: "fas fa-building"
                    ))

                    .AddItem(new MenuItemDefinition(
                        "ReaderPortal",
                        new FixedLocalizableString("Trang của tôi"),
                        url: "ReaderPortal",
                        icon: "fas fa-user",
                        requiresAuthentication: true
                    ))
                    // 1. MENU DÀNH CHO ADMIN (Duyệt đặt sách)
                    .AddItem(
                        new MenuItemDefinition(
                            "AdminBookReservations",
                            new FixedLocalizableString("Duyệt Đặt sách"), // Tên hiển thị
                            url: "BookReservations/AdminIndex",           // Gọi vào hàm AdminIndex
                            icon: "fas fa-clipboard-check"                // Icon
                            // permissionDependency: new SimplePermissionDependency("Tên_Permission_Admin_Của_Bạn") 
                        )
                    )

                    // 2. MENU DÀNH CHO ĐỘC GIẢ (Đặt trước sách)
                    .AddItem(
                        new MenuItemDefinition(
                            "BookReservations",
                            new FixedLocalizableString("Đặt trước sách"),
                            url: "BookReservations",                      // Gọi vào hàm Index mặc định
                            icon: "fas fa-book-reader"
                            // permissionDependency: new SimplePermissionDependency("Tên_Permission_Reader_Của_Bạn")
                        )

                ); 
    }

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, InternProjectConsts.LocalizationSourceName);
    }
}