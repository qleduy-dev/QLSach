using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySach.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLySach.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Trang hiển thị danh sách dạng Card + Menu Danh Mục bên trái
        public async Task<IActionResult> Index(int? categoryId)
        {
            // Lấy danh sách danh mục để hiển thị menu trái
            var categories = await _context.Categories.Include(c => c.Books).ToListAsync();
            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = categoryId;

            // Truy vấn danh sách sách
            var query = _context.Books.Include(b => b.Category).AsQueryable();

            // Nếu người dùng click lọc theo danh mục
            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }

            return View(await query.ToListAsync());
        }

        // Trang thông tin chi tiết cuốn sách (Slide 27)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            // Lấy danh mục để menu trái không bị lỗi giao diện ở trang chi tiết
            ViewBag.Categories = await _context.Categories.Include(c => c.Books).ToListAsync();

            return View(book);
        }

        // ============================================================
        // BỔ SUNG CÁC CHỨC NĂNG: THÊM - SỬA - XÓA PHÍA DƯỚI ĐÂY
        // ============================================================

        // 3. CHỨC NĂNG THÊM MỚI SÁCH (CREATE)
        // GET: Book/Create (Hiển thị Form trống)
        public async Task<IActionResult> Create()
        {
            // Nạp danh sách danh mục vào DropdownList để người dùng chọn khi thêm sách
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "CategoryName");
            return View();
        }

        // POST: Book/Create (Xử lý nhận dữ liệu từ Form gửi lên và lưu vào DB)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Author,Price,Description,CategoryId")] Book book, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                // Xử lý tải ảnh lên nếu người dùng có chọn file
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Tự động lấy tên file gốc
                    var fileName = Path.GetFileName(imageFile.FileName);
                    // Đường dẫn tuyệt đối lưu vào thư mục Content/ImageBooks
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Content", "ImageBooks", fileName);

                    // Ghi file xuống ổ đĩa
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    // Gán tên file vào thuộc tính Image của đối tượng Book để lưu vào DB
                    book.Image = fileName;
                }

                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        // 4. CHỨC NĂNG CHỈNH SỬA SÁCH (EDIT)
        // GET: Book/Edit/5 (Tìm sách theo Id và hiển thị thông tin cũ lên Form)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            // Khởi tạo DropdownList chọn danh mục và đánh dấu chọn sẵn danh mục hiện tại của sách
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        // POST: Book/Edit/5 (Xử lý lưu các thay đổi vào DB)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,Price,Description,Image,CategoryId")] Book book, IFormFile imageFile)
        {
            if (id != book.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Nếu người dùng chọn file ảnh mới thay thế
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var fileName = Path.GetFileName(imageFile.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Content", "ImageBooks", fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        // Cập nhật tên ảnh mới
                        book.Image = fileName;
                    }
                    // Nếu không chọn ảnh mới, thuộc tính book.Image ẩn từ form vẫn giữ nguyên tên ảnh cũ

                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books.Any(e => e.Id == book.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        // 5. CHỨC NĂNG XÓA SÁCH (DELETE)
        // GET: Book/Delete/5 (Hiển thị trang trung gian xác nhận xóa)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        // POST: Book/Delete/5 (Thực thi xóa bản ghi khỏi DB sau khi bấm nút xác nhận)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id) // <-- Tên tham số "id" phải trùng với tên cột ID trong Model
        {
            // Tìm kiếm cuốn sách dựa vào ID truyền lên
            var book = await _context.Books.FindAsync(id);

            if (book != null)
            {
                // Thực thi xóa khỏi DbContext
                _context.Books.Remove(book);

                // BẮT BUỘC: Phải có dòng này để EF Core đồng bộ và lưu thay đổi xuống SQL Server Database
                await _context.SaveChangesAsync();
            }

            // Xóa xong quay về trang danh sách sản phẩm
            return RedirectToAction(nameof(Index));
        }
    }
}