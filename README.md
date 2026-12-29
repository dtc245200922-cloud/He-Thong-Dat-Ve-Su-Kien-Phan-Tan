# ĐỀ TÀI 03 – HỆ THỐNG ĐẶT VÉ SỰ KIỆN PHÂN TÁN

**Distributed Event Ticket Booking System**

## Thông tin sinh viên

| Thông tin | Nội dung |
|---|---|
| **Họ và tên** | **Vy Thị Hồng Ngọc** |
| **Mã sinh viên** | **DTC245200922** |
| **Lớp** | **CNTT K23A** |
| **Đề tài** | **03 – Hệ thống đặt vé sự kiện phân tán** |
| **Nền tảng** | C# / .NET 10 |

## 1. Giới thiệu đề tài

Dự án mô phỏng một hệ thống đặt vé sự kiện theo kiến trúc phân tán. Người dùng tương tác thông qua **Console Client**, gửi yêu cầu đến **Ticket API**. Các yêu cầu đặt vé được lưu trạng thái `Pending`, sau đó **RabbitMQ** chuyển thông điệp cho **Booking Worker** để xác nhận (`Confirmed`) hoặc từ chối (`Rejected`) tùy tình trạng vé. Dữ liệu được lưu trong **PostgreSQL**.

Mục tiêu của dự án là tách biệt việc tiếp nhận yêu cầu với việc xử lý vé; hạn chế bán vượt số lượng; xử lý an toàn khi thông điệp bị gửi lại; hỗ trợ triển khai nhiều dịch vụ bằng Docker Compose.

**Phạm vi:** Dự án học tập, sử dụng Console Client; **không xây dựng Frontend Web** và chưa tích hợp thanh toán thực tế.

## 2. Công nghệ sử dụng

| Công nghệ | Vai trò |
|---|---|
| C# và .NET 10 | Nền tảng phát triển |
| ASP.NET Core Minimal API | Cung cấp REST API |
| Entity Framework Core / Npgsql | Truy cập và thao tác PostgreSQL |
| PostgreSQL 17 | Lưu sự kiện, người dùng và yêu cầu đặt vé |
| RabbitMQ | Hàng đợi `booking_requests` và truyền thông điệp bất đồng bộ |
| BackgroundService (Booking Worker) | Xử lý và cập nhật trạng thái đặt vé |
| Docker / Docker Compose | Đóng gói và chạy các dịch vụ |
| Console Client | Giao diện dòng lệnh để thử chức năng |

## 3. Kiến trúc hệ thống

```mermaid
flowchart TD
    C[Console Client] --> A[Ticket API]
    A --> DB[(PostgreSQL)]
    A --> P[Pending Booking Publisher]
    P --> MQ[RabbitMQ: booking_requests]
    MQ --> W[Booking Worker]
    W --> DB
```

**Quy trình đặt vé:**

1. Console Client gửi `POST /bookings` tới Ticket API.
2. API kiểm tra người dùng và sự kiện, lưu booking trạng thái `Pending`, trả về HTTP `202 Accepted`.
3. Publisher tìm các booking đang `Pending` và gửi thông điệp lên RabbitMQ.
4. Worker nhận thông điệp, khóa bản ghi booking và cập nhật số vé một cách có điều kiện.
5. Nếu còn vé, booking chuyển `Confirmed`; nếu hết vé, chuyển `Rejected`.
6. Người dùng tra cứu kết quả thông qua API hoặc Console Client.

## 4. Cấu trúc mã nguồn

```text
DistributedTicket/
├── src/
│   ├── Ticket.Api/             # REST API và PendingBookingPublisher
│   ├── Ticket.Worker/          # BookingConsumer xử lý yêu cầu đặt vé
│   ├── Ticket.Shared/          # Models và TicketDbContext
│   └── Ticket.Client/          # Console Client (5 chức năng)
├── docs/                       # Ghi chú tiến độ các tuần
├── .dockerignore
├── .env.example
├── .gitignore
├── docker-compose.yml
├── DistributedTicket.slnx
├── NuGet.Config
└── README.md
```

## 5. Chức năng chính

- Xem danh sách sự kiện, tìm kiếm theo tên, xem chi tiết và số vé còn lại.
- Gửi yêu cầu đặt vé cho người dùng và sự kiện hợp lệ.
- Tra cứu trạng thái booking `Pending`, `Confirmed` hoặc `Rejected`.
- Xem danh sách booking của một người dùng.
- Xử lý bất đồng bộ qua RabbitMQ; ngăn trừ vé trùng khi nhận lại cùng thông điệp; cập nhật số vé có điều kiện để hạn chế bán vượt.

### REST API

| Phương thức | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/health` | Kiểm tra API |
| `GET` | `/events` | Danh sách sự kiện; tìm kiếm bằng `?search=...` |
| `GET` | `/events/{id}` | Chi tiết sự kiện |
| `POST` | `/bookings` | Tiếp nhận yêu cầu đặt vé (HTTP 202) |
| `GET` | `/bookings/{id}` | Trạng thái booking |
| `GET` | `/users/{userId}/bookings` | Danh sách booking theo người dùng |

Ví dụ nội dung gửi khi đặt vé:

```json
{"userId":1,"eventId":1}
```

## 6. Hướng dẫn chạy bằng Docker Compose

### Yêu cầu

- Docker Desktop đã khởi động Docker Engine.
- Các cổng `5547`, `5677`, `15677` và `8098` trên máy chưa bị ứng dụng khác chiếm.
- Thực hiện lệnh tại thư mục gốc chứa `docker-compose.yml`.

### Khởi động hệ thống

Có thể tạo `.env` từ `.env.example` và thay các mật khẩu mặc định bằng mật khẩu riêng. **Không đưa `.env` lên GitHub.**

```powershell
docker compose -p ticket-week8-test up -d --build
docker compose -p ticket-week8-test ps
```

Các dịch vụ chính: `postgres`, `rabbitmq`, `ticket-api`, `booking-worker`.

| Dịch vụ | Địa chỉ/cổng từ máy Windows |
|---|---|
| Ticket API | `http://127.0.0.1:8098` |
| RabbitMQ Management | `http://127.0.0.1:15677` |
| PostgreSQL | `127.0.0.1:5547` |
| RabbitMQ AMQP | `127.0.0.1:5677` |

Tên đăng nhập RabbitMQ do `.env` quy định; với cấu hình mẫu là `ticket_user`. Chỉ sử dụng mật khẩu mẫu trong môi trường học tập cục bộ.

### Kiểm tra API

```powershell
Invoke-RestMethod "http://127.0.0.1:8098/health"
Invoke-RestMethod "http://127.0.0.1:8098/events"
```

### Chạy Console Client trên Windows

Cần cài .NET SDK 10 để sử dụng `dotnet run`:

```powershell
dotnet run --project .\src\Ticket.Client -- http://127.0.0.1:8098
```

Menu gồm: xem danh sách sự kiện, xem chi tiết, đặt vé, kiểm tra trạng thái, xem booking của người dùng. Nhập `0` để thoát.

### Dừng môi trường kiểm thử

```powershell
docker compose -p ticket-week8-test down
```

**Không thêm `-v`** nếu muốn giữ dữ liệu PostgreSQL và RabbitMQ trong các volume hiện có.

## 7. Kịch bản kiểm thử tích hợp

Các bài kiểm thử cần thực hiện trên bản triển khai cuối cùng:

| Kịch bản | Kết quả cần xác nhận |
|---|---|
| Khởi động từ Docker Compose | PostgreSQL và RabbitMQ healthy; API và Worker hoạt động |
| Tra cứu sự kiện | API trả HTTP 200 và danh sách sự kiện |
| Đặt vé còn chỗ | `Pending` → `Confirmed`, số vé giảm đúng 1 |
| Đặt vé khi hết chỗ | Booking chuyển `Rejected`, số vé không âm |
| Nhiều yêu cầu đồng thời | Không xác nhận vượt quá số vé còn lại |
| Gửi lại cùng thông điệp | Booking không bị xử lý hoặc trừ vé thêm lần nữa |
| Tạm dừng rồi khởi động lại RabbitMQ/Worker | Hệ thống tiếp tục xử lý booking chưa hoàn thành |
| Console Client | Hoạt động đủ 5 lựa chọn chức năng |

**Trạng thái:** Đây là checklist nghiệm thu; chỉ đánh dấu hoàn thành sau khi thực hiện kiểm thử tổng thể với cấu hình cuối cùng.

## 8. Tiến độ thực hiện theo tuần

| Tuần | Nội dung |
|---|---|
| 1 | Khởi tạo Solution .NET 10 và các project |
| 2 | PostgreSQL, Entity Framework Core, Models |
| 3 | API tra cứu sự kiện |
| 4 | API đặt vé và quản lý trạng thái `Pending` |
| 5 | Tích hợp RabbitMQ Publisher |
| 6 | Booking Worker xử lý `Confirmed` / `Rejected` |
| 7 | Hoàn thiện Console Client |
| 8 | Đóng gói và triển khai bằng Docker Compose |
| 9 | Kiểm thử tích hợp, chịu lỗi và hoàn thiện tài liệu (theo kế hoạch) |

## 9. Giới hạn và hướng phát triển

Đây là sản phẩm phục vụ học tập. Phiên bản hiện tại chưa có giao diện Frontend Web, thanh toán và xác thực tài khoản cho môi trường thương mại. Nếu mở rộng sử dụng thực tế, cần bổ sung xác thực, phân quyền, giám sát, bảo vệ API, quản lý cấu hình bí mật và quy trình migration cơ sở dữ liệu.

---

**Sinh viên thực hiện:** Vy Thị Hồng Ngọc — **DTC245200922** — **CNTT K23A**.
