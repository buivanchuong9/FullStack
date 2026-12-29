# Website quản lý trung tâm can thiệp và hỗ trợ trẻ chậm nói

FE: Vue 3, Vuetify 3, Vue Router, Pinia, Axios
Biểu đồ: Highcharts
BE: ASP.NET Core 8 Web API, Entity Framework Core, PostgreSQL, JWT

## Cách chạy (mở 2 terminal)

### Chuẩn bị trên máy mới

Cài .NET SDK 8, Node.js (20.19 trở lên hoặc 22.12 trở lên) và Docker Desktop.

Tạo file `.env` từ file mẫu (chạy ở thư mục gốc, Windows dùng `copy` thay cho `cp`):

```bash
cp BE/.env.example BE/.env
cp FE/.env.example FE/.env
```

File mẫu đã khớp với database trong `docker-compose.yml` (cổng 5433), không cần sửa gì.
Nếu dùng PostgreSQL cài sẵn trên máy thì sửa dòng `ConnectionStrings__Default` trong `BE/.env`.
File `.env` không đưa lên git.

### Chạy

Mở Docker Desktop, rồi ở thư mục gốc bật database:

```bash
docker compose up -d
```

Sau đó:

```bash
cd BE
dotnet run          # http://localhost:5090/swagger
```

```bash
cd FE
npm install         # chỉ cần lần đầu
npm run dev         # http://localhost:5173
```

Lần chạy đầu BE tự tạo database `trungtam_chamnoi` và dữ liệu mẫu.

## Tài khoản mẫu (mật khẩu: 123456)

| Email | Vai trò |
|---|---|
| admin@gmail.com | Admin |
| chuyengia@gmail.com | Bác sĩ |
| phuhuynh@gmail.com | Phụ huynh |

## Phân quyền

| Chức năng | Phụ huynh | Bác sĩ | Admin |
|---|---|---|---|
| Xem hồ sơ bác sĩ (không cần đăng nhập) | Có | Sửa hồ sơ của mình | Sửa mọi hồ sơ |
| Xem chương trình can thiệp | Có | Có | Có (thêm, sửa, xóa) |
| Hồ sơ trẻ | Con mình: thêm, sửa, xóa | Xem trẻ được phân công | Sửa, xóa, phân công |
| Lịch đánh giá / tư vấn | Đặt, hủy | Bảng Kanban lịch đã được duyệt: hoàn thành, hủy | Phê duyệt, chọn bác sĩ khám |
| Đánh giá ban đầu, mục tiêu | Xem | Ghi cho trẻ được phân công | Ghi, sửa |
| Tiến độ từng buổi | Xem | Thêm, sửa, xóa | Xem |
| Tổng quan (biểu đồ) | Không có | Trẻ được phân công | Toàn trung tâm |
| Tài khoản của tôi, đổi mật khẩu | Có | Có | Có |
| Quản lý tài khoản | | | Xem, thêm, sửa, đặt lại mật khẩu |

## Luồng sử dụng

1. Phụ huynh đăng ký tài khoản, thêm hồ sơ trẻ.
2. Phụ huynh đặt lịch Đánh giá, có thể đề nghị một bác sĩ.
3. Admin chọn bác sĩ còn trống và phê duyệt. Trẻ được giao cho bác sĩ đó.
4. Bác sĩ ghi đánh giá ban đầu, mục tiêu, rồi ghi từng buổi học.
5. Phụ huynh xem đánh giá, tiến độ, bài tập và đặt lịch Tư vấn.

## Cấu trúc

```
BE/
  Models/        các bảng dữ liệu
  Data/          DbContext và dữ liệu mẫu
  Dtos/          dữ liệu FE gửi lên
  Services/      tạo JWT
  Controllers/   API
FE/src/
  services/      gọi API bằng axios
  stores/        Pinia (đăng nhập)
  router/        đường dẫn và chặn theo vai trò
  components/    mỗi component một folder: AppChart/AppChart.vue + AppChart.css
  utils/         định dạng ngày, cấu hình biểu đồ
  views/         mỗi màn một folder: Home/HomeView.vue + HomeView.css
```

## Muốn thêm một chức năng mới

1. BE: thêm class trong `Models`, thêm `DbSet` trong `AppDbContext`, viết Controller.
2. FE: thêm file trong `services`, thêm folder màn mới trong `views` (file `.vue` và `.css`), khai báo trong `router` và menu ở `App.vue`.

Lưu ý: dự án dùng `EnsureCreated`, nên khi đổi Models phải xóa database
(`docker compose down -v` rồi `docker compose up -d`, mất hết dữ liệu) rồi chạy lại, hoặc chuyển sang EF Migrations.

## Ảnh

Ảnh nằm ở `FE/public/images`, chụp tại Việt Nam, lấy từ Wikimedia Commons. Tác giả và giấy phép ghi trong
`nguon.txt` (giấy phép CC yêu cầu ghi nguồn, đừng xóa file này). Muốn đổi ảnh thì chép đè file cùng tên.

## Giao diện

- Màu sắc: phần `theme` trong `FE/src/main.js`.
- CSS riêng: file `.css` cùng folder với màn hoặc component (khung menu, chân trang ở `FE/src/App.css`).
- CSS dùng chung cho nhiều nơi: `FE/src/assets/style.css`; hiệu ứng chung: `assets/animations.css`.
- Các file CSS không dùng `scoped`, nên đặt tên class đừng trùng nhau.

## Nếu `dotnet run` bị đứng

Chạy `dotnet run --no-restore`.

## Biểu đồ

Gọi component `AppChart`, cấu hình lấy từ `utils/charts.js`:

```vue
<AppChart :options="columnChart(['T1', 'T2'], [{ name: 'Số buổi', data: [3, 5] }])" />
```

Highcharts miễn phí cho mục đích học tập, phi thương mại; dùng thương mại phải mua giấy phép.

## Bác sĩ và chương trình

Tên, bằng cấp, kinh nghiệm của bác sĩ trong dữ liệu mẫu là **hư cấu**, chỉ để trình bày. Sửa ở trang
Tài khoản (Admin) hoặc "tài khoản của tôi" (bác sĩ). Ảnh chân dung: bấm "Tải ảnh lên" trong form hồ sơ,
file được lưu ở `BE/uploads` trên từng máy (không đưa lên git).
