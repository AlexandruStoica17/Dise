using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class DataContext(DbContextOptions options) : IdentityDbContext<AppUser, AppRole, int,
        IdentityUserClaim<int>, AppUserRole, IdentityUserLogin<int>,
        IdentityRoleClaim<int>, IdentityUserToken<int>>(options)
    {
        // public DataContext(DbContextOptions options) : base(options) { }

        // DbSet-uri pentru toate entitățile

        public DbSet<Photo> Photos { get; set; }

        public DbSet<Message> Messages { get; set; }
        public DbSet<Connection> Connections { get; set; }
        public DbSet<Group> Groups { get; set; }

        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<CosmeticProduct> CosmeticProducts { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<BlogComment> BlogComments { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<FavoriteCosmeticProduct> FavoriteCosmeticProducts { get; set; }
        public DbSet<FavoriteIngredient> FavoriteIngredients { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Config pentru Identity UserRole
            builder.Entity<AppUser>()
                .HasMany(ur => ur.UserRoles)
                .WithOne(u => u.User)
                .HasForeignKey(ur => ur.UserId)
                .IsRequired();

            builder.Entity<AppRole>()
                .HasMany(ur => ur.UserRoles)
                .WithOne(u => u.Role)
                .HasForeignKey(ur => ur.RoleId)
                .IsRequired();



            // Favorite Cosmetic Products
            builder.Entity<FavoriteCosmeticProduct>()
                .HasKey(f => new { f.UserId, f.CosmeticProductId });

            builder.Entity<FavoriteCosmeticProduct>()
                .HasOne(f => f.User)
                .WithMany(u => u.FavoriteCosmeticProducts)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<FavoriteCosmeticProduct>()
                .HasOne(f => f.CosmeticProduct)
                .WithMany() // poți adăuga colecție inversă dacă vrei
                .HasForeignKey(f => f.CosmeticProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Favorite Ingredients
            builder.Entity<FavoriteIngredient>()
                .HasKey(f => new { f.UserId, f.IngredientId });

            builder.Entity<FavoriteIngredient>()
                .HasOne(f => f.User)
                .WithMany(u => u.FavoriteIngredients)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<FavoriteIngredient>()
                .HasOne(f => f.Ingredient)
                .WithMany() // poți adăuga colecție inversă dacă vrei
                .HasForeignKey(f => f.IngredientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Mesaje
            builder.Entity<Message>()
                .HasOne(u => u.Recipient)
                .WithMany(m => m.MessagesReceived)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>()
                .HasOne(u => u.Sender)
                .WithMany(m => m.MessagesSent)
                .OnDelete(DeleteBehavior.Restrict);

            // Relații Order → Items
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Blog Comments
            builder.Entity<BlogComment>()
                .HasOne(c => c.BlogPost)
                .WithMany()
                .HasForeignKey(c => c.BlogPostId)
                .OnDelete(DeleteBehavior.Cascade);

            // BlogPost → Author
            builder.Entity<BlogPost>()
                .HasOne(bp => bp.Author)
                .WithMany()
                .HasForeignKey(bp => bp.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
