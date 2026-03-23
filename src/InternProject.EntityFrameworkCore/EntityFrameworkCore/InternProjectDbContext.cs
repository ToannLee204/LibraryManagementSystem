using Abp.Zero.EntityFrameworkCore;
using InternProject.Authorization.Roles;
using InternProject.Authorization.Users;
using InternProject.Library;
using InternProject.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace InternProject.EntityFrameworkCore;

public class InternProjectDbContext : AbpZeroDbContext<Tenant, Role, User, InternProjectDbContext>
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Publisher> Publishers { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<BookCategory> BookCategories { get; set; }
    public DbSet<Reader> Readers { get; set; }
    public DbSet<BorrowTicket> BorrowTickets { get; set; }
    public DbSet<BorrowTicketDetail> BorrowTicketDetails { get; set; }
    public DbSet<BookReservation> BookReservations { get; set; }
    public DbSet<LibraryFine> LibraryFines { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    public InternProjectDbContext(DbContextOptions<InternProjectDbContext> options)
        : base(options)
    {
    }
}
