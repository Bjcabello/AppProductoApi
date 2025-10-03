using ProductApi.Models;
using Microsoft.EntityFrameworkCore;
namespace ProductApi.Data
{
    public class ProductDbContext: DbContext
    {
        public ProductDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Producto> Producto { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Producto>(tb => {
                tb.HasKey(col => col.IdProducto);
                tb.Property(col => col.IdProducto)
                .HasColumnType("int")
                .ValueGeneratedOnAdd();

                tb.Property(col => col.Nombre).HasMaxLength(50).IsRequired();
                tb.Property(col => col.Descripcion).HasMaxLength(100).IsRequired();
                tb.Property(col => col.Precio).HasColumnType("decimal(10,2)").IsRequired();
                tb.Property(col => col.Stock).HasColumnType("int").IsRequired().HasDefaultValue(0);


            });
            modelBuilder.Entity<Producto>().ToTable("Producto");
        }

    }
}
