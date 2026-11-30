# Ch04 — EF Core, PostgreSQL và Full API: EduHub Database (starter)

Bài tập Ch04, đánh giá theo HĐ1.3 (Bài tập chương). Đọc đề bài đầy đủ ở `../de-bai.html` và rubric ở `../rubric.html`.
CLO liên quan: CLO1, CLO2, CLO4 (và CLO5, CLO7 qua quy trình Pull Request và tự nghiên cứu).

Starter đã build được. Mọi chỗ cần bạn viết đều có `// TODO [Nhiệm vụ n]` khớp với đề bài.

## Chạy

```bash
docker compose up -d                       # PostgreSQL 16 (DB_PORT=5433 nếu cổng 5432 đã bị chiếm)
dotnet build
dotnet test                                # test mẫu của Domain chạy ngay; các test Skip là việc của bạn
dotnet ef migrations add Init --project EduHub.Infrastructure --startup-project EduHub.API
dotnet run --project EduHub.API --urls http://localhost:5000     # Swagger: http://localhost:5000/swagger
```

Cài công cụ nếu chưa có: `dotnet tool install --global dotnet-ef`.

## Danh sách TODO theo nhiệm vụ

| Nhiệm vụ | Việc cần làm | Nơi làm |
|---|---|---|
| 1. EF Core, PostgreSQL, migration, seeding (20đ) | `OnModelCreating`, `SeedAsync`, `AddDbContext`, tự động migrate khi khởi động, migration `Init` | `EduHubDbContext.cs`, `Program.cs` |
| 2. Repository và Unit of Work (15đ) | `EfUnitOfWork`, các hàm truy vấn của repository, DI | `Repositories/*.cs` |
| 3. CRUD, DTO, validation, phân trang (25đ) | `SearchAsync` (filter, order, skip/take), `EventService`, `ClubService`, `GetEventsQueryHandler`, validation trong `Requests.cs` | `EduHub.Application`, `Requests.cs` |
| 4. Registration API (15đ) | đăng ký, hủy, danh sách đăng ký, các test Moq | `RegisterForEventCommand.cs`, `RegistrationQueries.cs`, `EfRegistrationRepository.cs`, `EduHub.Tests` |
| 5. Dapper cho báo cáo (10đ) | câu SQL và `QueryAsync` | `DapperEventReportQuery.cs` |
| 6. ProblemDetails và Serilog (15đ) | `GlobalExceptionHandler`, `AddProblemDetails`, cấu hình Serilog, log có cấu trúc | `GlobalExceptionHandler.cs`, `Program.cs`, `appsettings.json` |

## Ghi chú thiết kế cần bạn trả lời trong README của repo nộp bài

## Ghi chú thiết kế cần bạn trả lời trong README của repo nộp bài

1. **Vì sao dự án này có `IEventRepository` nhưng không tạo `IMemberRepository` hay generic `IRepository<T>`?**
   - **Không tạo `IMemberRepository`:** Trong phạm vi bài toán hiện tại, `Member` không có các nghiệp vụ CRUD độc lập mà chỉ đóng vai trò dữ liệu tham chiếu phục vụ kiểm tra tồn tại (`MemberExistsAsync`) và ghép thông tin người đăng ký sự kiện (`GetByEventAsync`). Đặt các truy vấn này vào `IRegistrationRepository` giúp tránh tạo interface dư thừa (nguyên lý YAGNI).
   - **Không dùng generic `IRepository<T>`:**
     1. Mỗi Aggregate Root có nhu cầu truy vấn đặc thù (ví dụ `IEventRepository.SearchAsync` lọc theo `clubId`, `search` và sắp xếp theo `StartTime`; `IRegistrationRepository` cần đếm lượt đăng ký hợp lệ và join bảng `Members`). Dùng `IRepository<T>` chung chung sẽ không đáp ứng được hoặc buộc phải trả về `IQueryable<T>`, làm rò rỉ chi tiết truy vấn của EF Core lên tầng `Application`.
     2. Bản thân `DbSet<T>` trong EF Core đã là một Generic Repository hoàn chỉnh; bọc thêm một lớp `IRepository<T>` bên ngoài chỉ làm tăng độ phức tạp mà không mang lại giá trị thực tế.

2. **`IUnitOfWork` có cần thiết không khi `DbContext` đã là Unit of Work? Nêu một lý do giữ và một lý do bỏ.**
   - `IUnitOfWork` **không bắt buộc** trong mọi dự án vì `DbContext` của EF Core đã cài đặt sẵn mẫu Unit of Work (theo dõi thay đổi của các entity và lưu nguyên tử qua `SaveChangesAsync`).
   - **Lý do giữ:** Đảm bảo nguyên tắc đảo ngược phụ thuộc (Dependency Inversion) của Clean Architecture và tăng khả năng kiểm thử đơn vị (Unit Test). Tầng `Application` chỉ phụ thuộc vào `IUnitOfWork` thuần C# mà không cần tham chiếu gói `Microsoft.EntityFrameworkCore`, giúp dễ dàng dùng `Moq` để kiểm tra `SaveChangesAsync` được gọi đúng số lần trong `RegisterForEventTests`.
   - **Lý do bỏ:** Tránh lớp trừu tượng dư thừa (over-engineering). Nếu dự án xác định gắn chặt với EF Core, không có nhu cầu đổi ORM và ưu tiên kiểm thử tích hợp (Integration Test với database thật/Testcontainers) thay vì mock `DbContext`, việc gọi trực tiếp `DbContext.SaveChangesAsync()` sẽ giúp code ngắn gọn và ít file hơn.