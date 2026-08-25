using Microsoft.EntityFrameworkCore;
using Retail_and_Wholesale.Domain.Models;
namespace Retail_and_Wholesale.Configurations
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Store> Stores { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<StockBalance> StockBalances { get; set; }
        public DbSet<ItemPrice> ItemPrices { get; set; }
        public DbSet<ItemMaster> ItemMasters { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<StockTransfer> StockTransfers { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(user => new { user.Provider, user.ProviderUserId })
                .IsUnique();

            // Enum Conversions
            modelBuilder.Entity<Store>()
                .Property(s => s.StoreType)
                .HasConversion<string>();

            modelBuilder.Entity<Customer>()
                .Property(c => c.CustomerType)
                .HasConversion<string>();

            modelBuilder.Entity<ItemPrice>()
                .Property(ip => ip.ChannelType)
                .HasConversion<string>();

            modelBuilder.Entity<StockTransaction>()
                .Property(st => st.TransactionType)
                .HasConversion<string>();

            modelBuilder.Entity<StockTransfer>()
                .Property(st => st.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Invoice>()
                .Property(i => i.ChannelType)
                .HasConversion<string>();

            modelBuilder.Entity<Invoice>()
                .Property(i => i.Status)
                .HasConversion<string>();

            // Constraints & Indexes
            modelBuilder.Entity<StockBalance>()
                .ToTable(tb => tb.HasCheckConstraint("CK_StockBalance_QtyOnHand", "\"QtyOnHand\" >= 0"));

            modelBuilder.Entity<ItemPrice>()
                .HasIndex(ip => new { ip.ItemId, ip.ChannelType });

            modelBuilder.Entity<Invoice>()
                .HasIndex(i => new { i.CustomerId, i.Status });

            // Seed Data
            modelBuilder.Entity<Store>().HasData(
                new Store { StoreId = 1, StoreCode = "S001", StoreName = "Main Retail Outlet", StoreType = Domain.Enums.StoreType.RetailOutlet, IsActive = true, Address = "123 Retail St", Province = "NY", Phone = "555-0100" },
                new Store { StoreId = 2, StoreCode = "S002", StoreName = "Central Wholesale Depot", StoreType = Domain.Enums.StoreType.WholesaleDepot, IsActive = true, Address = "456 Depot Ave", Province = "NY", Phone = "555-0200" },
                new Store { StoreId = 3, StoreCode = "S003", StoreName = "North Warehouse", StoreType = Domain.Enums.StoreType.Warehouse, IsActive = true, Address = "789 Storage Blvd", Province = "NJ", Phone = "555-0300" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerCode = "C001", CustomerName = "Retail Walk-in", CustomerType = Domain.Enums.CustomerType.Retail, IsActive = true, CreditLimit = 0, CreditTerms = 0, CurrentBalance = 0 },
                new Customer { CustomerId = 2, CustomerCode = "C002", CustomerName = "Alice Smith", CustomerType = Domain.Enums.CustomerType.Retail, IsActive = true, CreditLimit = 0, CreditTerms = 0, CurrentBalance = 0 },
                new Customer { CustomerId = 3, CustomerCode = "C003", CustomerName = "Bob Johnson", CustomerType = Domain.Enums.CustomerType.Retail, IsActive = true, CreditLimit = 0, CreditTerms = 0, CurrentBalance = 0 },
                new Customer { CustomerId = 4, CustomerCode = "C004", CustomerName = "Charlie Brown", CustomerType = Domain.Enums.CustomerType.Retail, IsActive = true, CreditLimit = 0, CreditTerms = 0, CurrentBalance = 0 },
                new Customer { CustomerId = 5, CustomerCode = "C005", CustomerName = "Diana Prince", CustomerType = Domain.Enums.CustomerType.Retail, IsActive = true, CreditLimit = 0, CreditTerms = 0, CurrentBalance = 0 },
                
                new Customer { CustomerId = 6, CustomerCode = "W001", CustomerName = "MegaMart Inc", CustomerType = Domain.Enums.CustomerType.Wholesale, IsActive = true, CreditLimit = 50000, CreditTerms = 30, CurrentBalance = 0 },
                new Customer { CustomerId = 7, CustomerCode = "W002", CustomerName = "Super Store LLC", CustomerType = Domain.Enums.CustomerType.Wholesale, IsActive = true, CreditLimit = 100000, CreditTerms = 45, CurrentBalance = 0 },
                new Customer { CustomerId = 8, CustomerCode = "W003", CustomerName = "Value Goods", CustomerType = Domain.Enums.CustomerType.Wholesale, IsActive = true, CreditLimit = 25000, CreditTerms = 15, CurrentBalance = 0 },
                new Customer { CustomerId = 9, CustomerCode = "W004", CustomerName = "Discount Warehouse", CustomerType = Domain.Enums.CustomerType.Wholesale, IsActive = true, CreditLimit = 80000, CreditTerms = 30, CurrentBalance = 0 },
                new Customer { CustomerId = 10, CustomerCode = "W005", CustomerName = "Global Traders", CustomerType = Domain.Enums.CustomerType.Wholesale, IsActive = true, CreditLimit = 150000, CreditTerms = 60, CurrentBalance = 0 }
            );

            modelBuilder.Entity<ItemMaster>().HasData(
                new ItemMaster { ItemId = 1, ItemCode = "I001", ItemName = "Widget A", Category = "Widgets", BaseUnit = "PCS", IsActive = true },
                new ItemMaster { ItemId = 2, ItemCode = "I002", ItemName = "Widget B", Category = "Widgets", BaseUnit = "PCS", IsActive = true },
                new ItemMaster { ItemId = 3, ItemCode = "I003", ItemName = "Gadget X", Category = "Gadgets", BaseUnit = "BOX", IsActive = true },
                new ItemMaster { ItemId = 4, ItemCode = "I004", ItemName = "Gadget Y", Category = "Gadgets", BaseUnit = "BOX", IsActive = true },
                new ItemMaster { ItemId = 5, ItemCode = "I005", ItemName = "Tool 1", Category = "Tools", BaseUnit = "PCS", IsActive = true },
                new ItemMaster { ItemId = 6, ItemCode = "I006", ItemName = "Tool 2", Category = "Tools", BaseUnit = "PCS", IsActive = true },
                new ItemMaster { ItemId = 7, ItemCode = "I007", ItemName = "Material Alpha", Category = "Raw Materials", BaseUnit = "KG", IsActive = true },
                new ItemMaster { ItemId = 8, ItemCode = "I008", ItemName = "Material Beta", Category = "Raw Materials", BaseUnit = "KG", IsActive = true },
                new ItemMaster { ItemId = 9, ItemCode = "I009", ItemName = "Part M", Category = "Parts", BaseUnit = "PCS", IsActive = true },
                new ItemMaster { ItemId = 10, ItemCode = "I010", ItemName = "Part N", Category = "Parts", BaseUnit = "PCS", IsActive = true }
            );
            
            modelBuilder.Entity<ItemPrice>().HasData(
                new ItemPrice { ItemPriceId = 1, ItemId = 1, ChannelType = Domain.Enums.ChannelType.Retail, UnitOfMeasure = "PCS", ConversionFactor = 1, Price = 10.00m, MinOrderQty = 1 },
                new ItemPrice { ItemPriceId = 2, ItemId = 1, ChannelType = Domain.Enums.ChannelType.Wholesale, UnitOfMeasure = "BOX", ConversionFactor = 10, Price = 80.00m, MinOrderQty = 5 },
                new ItemPrice { ItemPriceId = 3, ItemId = 3, ChannelType = Domain.Enums.ChannelType.Retail, UnitOfMeasure = "BOX", ConversionFactor = 1, Price = 50.00m, MinOrderQty = 1 },
                new ItemPrice { ItemPriceId = 4, ItemId = 3, ChannelType = Domain.Enums.ChannelType.Wholesale, UnitOfMeasure = "PALLET", ConversionFactor = 20, Price = 800.00m, MinOrderQty = 2 }
            );
        }
    }

}


