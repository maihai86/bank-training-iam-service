# Dịch vụ IAM

Dịch vụ Quản lý Danh tính và Truy cập cho UC-01 (Onboarding & Identity) trong Hệ sinh thái Ngân hàng Kỹ thuật số. Xử lý đăng ký người dùng, xác thực, MFA, quản lý phiên, tín nhiệm thiết bị và cấp quyền đồng ý OAuth2.

## Ngăn xếp công nghệ

- **.NET 10** với Kiến trúc Sạch
- **CQRS + MediatR 12.x**: Lệnh (ghi qua EF Core) và Truy vấn (đọc qua Dapper)
- **PostgreSQL 16**: Lưu trữ chính
- **Redis 7**: Bộ nhớ cache phiên (HybridCache)
- **Keycloak**: Phát hành JWT và xác thực dựa trên PKCE
- **MassTransit + Kafka**: Phát hành sự kiện miền
- **OpenTelemetry**: Phân tán theo dõi
- **xUnit + FluentAssertions + NSubstitute**: Thử nghiệm

## Điều kiện tiên quyết

- .NET 10 SDK
- PostgreSQL 16 (để thử nghiệm tích hợp: yêu cầu Docker Desktop)
- Redis 7 (để bộ nhớ cache cục bộ)
- Keycloak (dịch vụ token bên ngoài)
- Master repository (để project nắm được tài liệu và context của master project khi dùng Claude Code): https://github.com/maihai86/Banking-Training
Clone master repository: `https://github.com/maihai86/Banking-Training.git`
Đi tới thư mục master: `cd base-training`
Clone repository này.
```bash
git clone https://github.com/maihai86/bank-training-iam-service.git backend-iam-service
```

Để phát triển cục bộ, hãy khởi động PostgreSQL + Redis qua Docker:

```bash
docker run -d --name postgres -e POSTGRES_PASSWORD=password -p 5432:5432 postgres:16-alpine
docker run -d --name redis -p 6379:6379 redis:7-alpine
```

## Bắt đầu nhanh chóng

### Xây dựng

```bash
dotnet build IamService.slnx
```

### Chạy kiểm tra

```bash
# Tất cả các bài kiểm tra
dotnet test IamService.slnx

# Chỉ kiểm tra đơn vị
dotnet test tests/IamService.UnitTests/IamService.UnitTests.csproj

# Kiểm tra kiến trúc
dotnet test tests/IamService.ArchitectureTests/IamService.ArchitectureTests.csproj

# Kiểm tra tích hợp (yêu cầu Docker)
dotnet test tests/IamService.IntegrationTests/IamService.IntegrationTests.csproj
```

### Chạy API

```bash
dotnet run --project src/IamService.Api/IamService.Api.csproj
```

API lắng nghe trên `https://localhost:5001` theo mặc định. Kiểm tra sức khỏe:
- Sức sống: `GET /health/live`
- Sẵn sàng: `GET /health/ready`

## Gỡ lỗi

### Visual Studio / VS Code

1. Đặt điểm dừng trong mã
2. Nhấn `F5` hoặc **Chạy → Bắt đầu Gỡ lỗi**
3. API chạy trên `https://localhost:5001`

### Dòng lệnh

```bash
# Chạy với ký hiệu gỡ lỗi
dotnet run --project src/IamService.Api/IamService.Api.csproj --configuration Debug
```

### Nhật ký và theo dõi

- ID tương quan yêu cầu: Được kích hoạt qua `CorrelationIdMiddleware`
- Ghi nhật ký hiệu suất: Ngưỡng 500ms qua `PerformanceLoggingBehavior`
- Ghi nhật ký kiểm toán: Tất cả các lệnh được ghi qua `AuditLoggingBehavior`

## Di chuyển cơ sở dữ liệu

Tạo một bản di chuyển mới:

```bash
dotnet ef migrations add <MigrationName> \
  --project src/IamService.Infrastructure \
  --startup-project src/IamService.Api
```

Áp dụng di chuyển:

```bash
dotnet ef database update \
  --project src/IamService.Infrastructure \
  --startup-project src/IamService.Api
```

## Xuất bản

### Xây dựng gói phát hành

```bash
dotnet publish -c Release -o ./publish src/IamService.Api/IamService.Api.csproj
```

### Xây dựng hình ảnh Docker

```bash
dotnet publish src/IamService.Api/IamService.Api.csproj -c Release -o publish
docker build -t iam-service:latest -f Dockerfile publish
docker run -p 5001:8080 iam-service:latest
```

### Cấu hình

Đặt các biến môi trường (xem `appsettings.Production.json`):

- `ConnectionStrings:Default` — Kết nối PostgreSQL
- `Redis:ConnectionString` — Kết nối Redis
- `Keycloak:Authority` — URL lãnh thổ Keycloak
- `Keycloak:ClientId` — ID khách hàng OAuth2
- `Kafka:Bootstraps` — Các nhà môi giới Kafka

## Điểm cuối API

Tất cả các điểm cuối dưới `/api/v1`:

| Phương pháp | Đường dẫn | Mô tả |
|--------|------|-------------|
| POST | `/auth/register` | Đăng ký người dùng mới |
| POST | `/auth/login` | Xác thực người dùng |
| POST | `/auth/logout` | Revoke phiên |
| POST | `/auth/refresh` | Làm mới token truy cập |
| POST | `/auth/reset-password` | Bắt đầu đặt lại mật khẩu |
| POST | `/mfa/enroll` | Ghi danh TOTP MFA |
| POST | `/mfa/verify` | Xác minh mã MFA |
| POST | `/devices/trust` | Thiết bị tin cậy |
| DELETE | `/devices/{deviceId}` | Revoke thiết bị |
| GET | `/sessions` | Liệt kê các phiên hoạt động |
| DELETE | `/sessions/{sessionId}` | Revoke phiên |
| POST | `/consents/grant` | Cấp quyền đồng ý OAuth2 |
| DELETE | `/consents/{consentId}` | Revoke đồng ý |

## Kiến trúc

**Các lớp** (quy tắc phụ thuộc được thực thi bằng kiểm tra kiến trúc):

```
Api → Application → Domain ← Infrastructure
```

- **Domain**: Logic kinh doanh, tổng hợp, đối tượng giá trị, không có phụ thuộc bên ngoài
- **Application**: Trình xử lý CQRS, bộ xác thực, hành vi đường ống
- **Infrastructure**: Triển khai EF Core, Dapper, Keycloak, Kafka
- **Api**: Bộ điều hợp HTTP mỏng, chỉ định tuyến điểm cuối

**Mẫu**:
- Đối tượng giá trị với nhà máy xác thực
- Tổng hợp với sự kiện miền
- Loại kết quả để xử lý lỗi (không có ngoại lệ cho lỗi kinh doanh)
- Mẫu hộp thư cho phát hành sự kiện đáng tin cậy
- Giới hạn tốc độ trên điểm cuối xác thực

## Trạng thái dự án

- ✅ Cấu trúc giải pháp và bộ xương kiến trúc sạch
- ✅ Tập hợp miền (User, Session, DeviceTrust, Consent)
- ✅ Lớp ứng dụng với trình xử lý CQRS và bộ xác thực
- ✅ Cơ sở hạ tầng (EF Core, Dapper, Keycloak, Kafka)
- ✅ Điểm cuối API với middleware và giới hạn tốc độ
- ✅ Kiểm tra đơn vị, tích hợp và kiến trúc (độ che phủ 80%+)
- ⏳ Di chuyển cơ sở dữ liệu (chạy `dotnet ef migrations add InitialCreate` sau khi docker-compose đang chạy)
- ⏳ Thiết lập docker-compose để phát triển cục bộ (trong `../docker`)

Xem `CLAUDE.md` để biết kiến trúc chi tiết và cấu trúc thư mục.
