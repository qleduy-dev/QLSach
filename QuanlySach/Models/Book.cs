namespace QuanLySach.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; }        // Thêm dấu ? để không bị bắt lỗi cảnh báo
        public string? Author { get; set; }       // Thêm dấu ?
        public decimal Price { get; set; }
        public string? Description { get; set; }  // Thêm dấu ?
        public string? Image { get; set; }        // Thêm dấu ?

        // Khóa ngoại liên kết tới Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }   // Thêm dấu ?
    }
}