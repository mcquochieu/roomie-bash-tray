# RoomieBash Tray

Tiện ích Windows độc lập cho giao diện RoomieHome tiếng Việt. Dùng Windows UI Automation để tìm nút trong cuộc trò chuyện đang hiển thị.

> **Cảnh báo** Khi bật, tiện ích chấp nhận mọi yêu cầu Bash nhận diện được, kể cả lệnh có thể xoá tệp hoặc gửi dữ liệu. Tiện ích không kiểm tra nội dung lệnh. Chỉ bật khi bạn tin tưởng nguồn lệnh.

## Cài đặt

1. Trên Windows 64-bit có .NET Framework 4.8 và trình biên dịch C#, tải mã nguồn và giải nén vào thư mục có quyền ghi.
2. Mở PowerShell tại thư mục đó và chạy `.\build.ps1`.
3. Chạy `bin\RoomieBashTray.exe`. Bản mới mặc định tắt. Bấm biểu tượng RMH ở khay hệ thống để bật hoặc tắt. Di chuột lên biểu tượng để xem trạng thái.
4. Tuỳ chọn chạy `bin\RMHNotice.exe` để theo dõi nhãn chờ duyệt ở danh sách cuộc trò chuyện. Chức năng này đang thử nghiệm và có thể bỏ sót dấu chấm màu không có nhãn.

## Codex Task

Trong menu RMH, chọn **Bật tự duyệt Codex Task (5 giây)** và xác nhận. Chọn **Tắt tự duyệt Codex Task** để dừng sớm. Chế độ này mặc định tắt, tự tắt 5 giây sau khi xác nhận và không được lưu khi thoát. Cài đặt Bash độc lập.

Trong thời gian bật, mọi yêu cầu Codex Task nhận diện được trong cuộc trò chuyện hiển thị đều có thể được duyệt, kể cả sau khi chuyển dự án. Tác vụ có thể chạy ngoài cơ chế bảo vệ của RoomieHome, xoá tệp hoặc gửi dữ liệu. Bộ đếm gộp cả hai loại.

## Giới hạn

- Chỉ hỗ trợ RoomieHome cài tại `%LOCALAPPDATA%\Programs\dohagi-tech\DOHAGI TECH.exe`. Cửa sổ phải có tiêu đề RoomieHome — DOHAGI TECH.
- Giữ cuộc trò chuyện mở. Tiện ích không chuyển dự án. Codex Task có công tắc riêng. Nút bị ẩn, nhiều nút trùng tên hoặc thay đổi giao diện có thể khiến tiện ích bỏ qua yêu cầu.
- Bộ đếm ghi số lần gửi thao tác bấm, không xác nhận kết quả thực thi. Trạng thái và bộ đếm lưu trong tệp .state cạnh chương trình. Không chia sẻ tệp này.
- Để gỡ, bỏ chọn khởi động cùng Windows, chọn Tắt và thoát, thoát RMHNotice rồi xoá thư mục đã giải nén.

## Kiểm tra

Chạy `bin\RoomieBashTray.exe /test | Out-String` trong PowerShell để xem kết quả nhận diện mà không gửi thao tác. Kiểm tra với chế độ tắt trước khi sử dụng.

Giấy phép MIT. Dự án độc lập, không kèm mã nguồn RoomieHome.

