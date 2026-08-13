# Hướng dẫn tạo API mới trong ASP.NET Core

Tài liệu này hướng dẫn các bước cơ bản để tạo một API mới trong dự án `pitch-vn_be-dotnet`.

## Kiến trúc thư mục

Dự án tuân theo kiến trúc chia các lớp (layered architecture) cơ bản bao gồm:
- **Models**: Chứa các entity tương tác trực tiếp với Database.
- **DTOs (Data Transfer Objects)**: Chứa các object để nhận dữ liệu từ request và trả dữ liệu về response.
- **Services**: Chứa logic nghiệp vụ (Business logic).
- **Controllers**: Chứa các endpoint API, nhận request, gọi Service và trả về kết quả.

---

## Các bước để tạo một API mới

### Bước 1: Tạo Model (Nếu cần thiết)
Nếu API của bạn tương tác với một bảng mới trong cơ sở dữ liệu, hãy tạo một class trong thư mục `Models`.

Ví dụ: `Models/Product.cs`
```csharp
namespace pitch_vn_be_dotnet.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
```
*Lưu ý: Đừng quên thêm `DbSet` vào `Data/AppDbContext.cs` và chạy migration (`dotnet ef migrations add ...` và `dotnet ef database update`) nếu bạn thêm Model mới.*

### Bước 2: Tạo DTOs
Tạo các lớp DTO trong thư mục `DTOs` (có thể tạo thư mục con như `DTOs/Product/` để dễ quản lý).

Ví dụ: `DTOs/Product/CreateProductDto.cs`
```csharp
namespace pitch_vn_be_dotnet.DTOs.Product
{
    public class CreateProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
```

### Bước 3: Tạo Interface và Service
Logic nghiệp vụ nên được xử lý ở Service, không nên viết trực tiếp ở Controller.
Tạo Interface và Class ở thư mục `Services`.

Ví dụ: `Services/ProductService/IProductService.cs`
```csharp
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Product;

namespace pitch_vn_be_dotnet.Services.ProductService
{
    public interface IProductService
    {
        Task<Product> CreateProductAsync(CreateProductDto dto);
    }
}
```

Ví dụ: `Services/ProductService/ProductService.cs`
```csharp
using pitch_vn_be_dotnet.Data;
using pitch_vn_be_dotnet.Models;
using pitch_vn_be_dotnet.DTOs.Product;

namespace pitch_vn_be_dotnet.Services.ProductService
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product> CreateProductAsync(CreateProductDto dto)
        {
            var product = new Product 
            {
                Name = dto.Name,
                Price = dto.Price
            };
            
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            
            return product;
        }
    }
}
```

### Bước 4: Đăng ký Service vào DI Container (Dependency Injection)
Mở file `Program.cs` và thêm dòng sau vào phần đăng ký services (trước `builder.Build()`):

```csharp
builder.Services.AddScoped<IProductService, ProductService>();
```

### Bước 5: Tạo Controller
Tạo controller mới trong thư mục `Controllers`. Controller này sẽ gọi đến Service đã tạo ở bước trên.

Ví dụ: `Controllers/ProductController.cs`
```csharp
using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.Services.ProductService;
using pitch_vn_be_dotnet.DTOs.Product;

namespace pitch_vn_be_dotnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            var result = await _productService.CreateProductAsync(dto);
            return Ok(result);
        }
    }
}
```

### Bước 6: Chạy và kiểm tra
Chạy project bằng lệnh:
```bash
dotnet run
```
Hoặc dùng `dotnet watch` để tự động reload. 
Sau đó, bạn có thể kiểm tra API thông qua Swagger (thường ở địa chỉ `http://localhost:<port>/swagger`) hoặc dùng Postman/cURL.
