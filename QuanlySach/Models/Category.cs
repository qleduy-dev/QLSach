using System.Collections.Generic;

namespace QuanLySach.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        // Quan hệ 1 - Nhiều: Một danh mục có nhiều sách
        public List<Book> Books { get; set; }
    }
}