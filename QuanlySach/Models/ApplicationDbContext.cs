using Microsoft.EntityFrameworkCore;

namespace QuanLySach.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed dữ liệu danh mục chuẩn slide
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Cuộc sống" },
                new Category { CategoryId = 2, CategoryName = "Lập trình" },
                new Category { CategoryId = 3, CategoryName = "Sức khỏe" }
            );

            // Seed dữ liệu sách mẫu
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Cho tôi xin một vé đi tuổi thơ", Author = "Nguyễn Nhật Ánh", Price = 61600m, Description = "Truyện dài của Nguyễn Nhật Ánh", Image = "tuoitho.jpg", CategoryId = 1 },
                new Book { Id = 2, Title = "Cuộc Sống Rất Giống Cuộc Đời", Author = "Hải Dở", Price = 51000m, Description = "Mô tả cuộc sống hài hước", Image = "cuocdoi.jpg", CategoryId = 1 }
            );
        }
    }
}