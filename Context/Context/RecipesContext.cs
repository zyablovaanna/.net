using Microsoft.EntityFrameworkCore;
using Data.Entities; 

namespace Context.Context;  

public class RecipesContext : DbContext
{
    public RecipesContext(DbContextOptions<RecipesContext> options) : base(options) { }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<RoleEntity> Roles => Set<RoleEntity>();
    public DbSet<UserRoleEntity> UserRoles => Set<UserRoleEntity>();
    public DbSet<RecipeEntity> Recipes => Set<RecipeEntity>();
    public DbSet<StepEntity> Steps => Set<StepEntity>();
    public DbSet<IngredientEntity> Ingredients => Set<IngredientEntity>();
    public DbSet<CompositionEntity> Compositions => Set<CompositionEntity>();
    public DbSet<RecipeRatingEntity> Ratings => Set<RecipeRatingEntity>();
    public DbSet<FavoriteEntity> Favorites => Set<FavoriteEntity>();
    public DbSet<ModerationDecisionEntity> ModerationDecisions => Set<ModerationDecisionEntity>();
    public DbSet<AppealEntity> Appeals => Set<AppealEntity>();


    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<UserRoleEntity>(e =>
        {
            e.ToTable("RolesUser");
            //e.HasIndex(x => new { x.User, x.Role }).IsUnique();
            e.HasOne(x => x.User).WithMany(u => u.UserRoles);
            e.HasOne(x => x.Role).WithMany(r => r.UserRoles);
            
            e.HasIndex("UserId", "RoleId").IsUnique();
        });

        mb.Entity<RecipeEntity>(e =>
        {
            e.ToTable("Recipes");
            e.HasOne(x => x.Author).WithMany(u => u.Recipes)
                .OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Name).HasMaxLength(200);
        });

        mb.Entity<StepEntity>(e =>
        {
            e.ToTable("Steps");
            e.HasOne(x => x.Recipe).WithMany(r => r.Steps)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.StepNext).WithMany()
                .OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<CompositionEntity>(e =>
        {
            e.ToTable("Composition");
            //e.HasIndex(x => new { x.Recipe, x.Ingredient }).IsUnique();
            e.HasOne(x => x.Recipe).WithMany(r => r.Compositions)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Ingredient).WithMany(i => i.Compositions)
                .OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Quantity).HasPrecision(10, 2);
            e.HasIndex("RecipeId", "IngredientId").IsUnique();
        });

        mb.Entity<RecipeRatingEntity>(e =>
        {
            e.ToTable("Rating");
            //e.HasIndex(x => new { x.User, x.Recipe }).IsUnique();
            e.HasOne(x => x.User).WithMany(u => u.Ratings)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Recipe).WithMany(r => r.Ratings)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex("UserId", "RecipeId").IsUnique();
        });

        mb.Entity<FavoriteEntity>(e =>
        {
            e.ToTable("Favorites");
            //e.HasIndex(x => new { x.User, x.Recipe }).IsUnique();
            e.HasOne(x => x.User).WithMany(u => u.Favorites)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Recipe).WithMany(r => r.Favorites)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex("UserId", "RecipeId").IsUnique();
        });

        mb.Entity<ModerationDecisionEntity>(e =>
        {
            e.ToTable("ModerationDecisions");
            e.HasOne(x => x.Recipe).WithMany()
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Moderator).WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StatusDecision).HasConversion<string>();
        });

        mb.Entity<AppealEntity>(e =>
        {
            e.ToTable("Appeals");
            e.HasOne(x => x.Recipe).WithMany()
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Sender).WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Employee).WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StatusAppeal).HasConversion<string>();
        });

        mb.Entity<UserEntity>(e =>
        {
            e.ToTable("Users");
            e.Property(x => x.Name).HasMaxLength(100);
            e.Property(x => x.Surname).HasMaxLength(100);
            e.Property(x => x.Login).HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(100);
            e.HasIndex(x => x.Login).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
        });

        mb.Entity<RoleEntity>(e =>
        {
            e.ToTable("Roles");
            e.Property(x => x.Name).HasConversion<string>();
        });
        
        
        mb.Entity<IngredientEntity>(e =>
        {
            e.ToTable("Ingredients");
            e.Property(x => x.Name).HasMaxLength(150);
        });
        
    }
}