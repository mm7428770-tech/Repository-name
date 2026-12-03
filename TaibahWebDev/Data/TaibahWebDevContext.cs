using Microsoft.EntityFrameworkCore;
using TaibahWebDev.Models;

namespace TaibahWebDev.Data;

public class TaibahWebDevContext : DbContext
{
    public TaibahWebDevContext(DbContextOptions<TaibahWebDevContext> options)
        : base(options)
    {
    }

    // Lab 3 - ADO.NET (table name in DB: phones)
    public DbSet<phone> phone { get; set; } = default!;

    // Lab 3 - Client & Accounts (Slide: Breaking Large Entity)
    public DbSet<client> client { get; set; } = default!;
    public DbSet<accounts> accounts { get; set; } = default!;

    // Lab 4/5 - Books & Categories
    public DbSet<book> book { get; set; } = default!;
    public DbSet<book1> book1 { get; set; } = default!;
    public DbSet<mycata> categories { get; set; } = default!;

    // Lab 5 - Join result (keyless entity)
    public DbSet<orderdetail> Orderdetail { get; set; } = default!;

    // Lab 6 - Authentication
    public DbSet<usersaccounts> usersaccounts { get; set; } = default!;

    // Lab 6 - Shopping Cart & Orders
    public DbSet<myorders> myorders { get; set; } = default!;
    public DbSet<bookorder> bookorder { get; set; } = default!;
    public DbSet<orderline> orderline { get; set; } = default!;

    // Lab 7 - API Items
    public DbSet<items> items { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map model class → actual SQL table names
        modelBuilder.Entity<phone>().ToTable("phones");           // DB table = phones
        modelBuilder.Entity<client>().ToTable("client");
        modelBuilder.Entity<accounts>().ToTable("accounts");
        modelBuilder.Entity<book>().ToTable("book");
        modelBuilder.Entity<book1>().ToTable("book1");
        modelBuilder.Entity<mycata>().ToTable("categories");
        modelBuilder.Entity<usersaccounts>().ToTable("usersaccounts");
        modelBuilder.Entity<myorders>().ToTable("myorders");
        modelBuilder.Entity<bookorder>().ToTable("bookorder");
        modelBuilder.Entity<orderline>().ToTable("orderline");
        modelBuilder.Entity<items>().ToTable("items");

        // orderdetail is a keyless entity (result of raw SQL join)
        modelBuilder.Entity<orderdetail>().HasNoKey().ToView(null);
    }
}
