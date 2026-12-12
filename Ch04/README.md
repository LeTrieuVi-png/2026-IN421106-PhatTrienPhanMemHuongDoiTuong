## Trả lời câu hỏi thiết kế

### 1. Vì sao có `IEventRepository` nhưng không có `IMemberRepository` hay `IRepository<T>`?
Member chỉ cần thao tác "thành viên có tồn tại không", đã nằm trong
`IRegistrationRepository.MemberExistsAsync`, nên chưa cần repository riêng.
`IRepository<T>` dùng chung sẽ đưa ra các hàm thừa (sửa, xóa tùy ý) và che mất các truy vấn đặc thù
(lọc theo `clubId`, join Registration với Member). Chưa có nhu cầu thật thì không thêm tầng trừu tượng.

### 2. `IUnitOfWork` có cần thiết không khi `DbContext` đã là Unit of Work?
- Lý do giữ: lớp Application không phụ thuộc EF Core, nên test được bằng Moq mà không cần database;
  mỗi handler chỉ gọi lưu đúng một lần.
- Lý do bỏ: `DbContext` đã gom thay đổi và lưu trong một transaction, nên `IUnitOfWork` chỉ là lớp bọc mỏng,
  thêm một tầng gián tiếp mà không bổ sung chức năng.