# RoomieBash Tray

Tiện ích độc lập cho RoomieHome tiếng Việt trên Windows và macOS (thử nghiệm).

> **Cảnh báo** Khi bật, tiện ích chấp nhận mọi yêu cầu Bash nhận diện được, kể cả lệnh có thể xoá tệp hoặc gửi dữ liệu. Tiện ích không kiểm tra nội dung lệnh. Chỉ bật khi bạn tin tưởng nguồn lệnh.

## Windows

1. Trên Windows 64-bit có .NET Framework 4.8 và trình biên dịch C#, tải mã nguồn và giải nén vào thư mục có quyền ghi.
2. Mở PowerShell tại thư mục đó và chạy `.\build.ps1`.
3. Chạy `bin\RoomieBashTray.exe`. Bản mới mặc định tắt. Bấm biểu tượng RMH ở khay hệ thống để bật hoặc tắt. Di chuột lên biểu tượng để xem trạng thái.
4. Tuỳ chọn chạy `bin\RMHNotice.exe` để theo dõi nhãn chờ duyệt ở danh sách cuộc trò chuyện. Chức năng này đang thử nghiệm và có thể bỏ sót dấu chấm màu không có nhãn.

## Codex Task

Trong menu RMH, chọn **Bật tự duyệt Codex Task (1 lần)** trên Windows hoặc **Codex Task • một lần** trên Mac và xác nhận. Công cụ chờ đến khi gửi được một lần bấm Cho phép, không có giới hạn 5 giây. Chọn lại để hủy. Thoát chương trình cũng hủy lượt chờ. Bash hoạt động độc lập và không tiêu lượt Codex Task.

Lượt chờ áp dụng cho yêu cầu nhận diện được tiếp theo, kể cả khi bạn chuyển cuộc trò chuyện. Hãy hủy trước khi chuyển nếu cần. Tác vụ có thể xoá tệp hoặc gửi dữ liệu. Bộ đếm gộp cả hai loại. Hệ điều hành xác nhận gửi thao tác không có nghĩa tác vụ đã chạy xong. Nếu nút vẫn còn, hãy kiểm tra trước khi bật lại.

## macOS 12 trở lên (thử nghiệm)

Dành cho Mac Intel và Apple Silicon. Cần có ứng dụng RoomieHome cho Mac với tiêu đề cửa sổ và nhãn tiếng Việt giống bản Windows. Chưa kiểm thử trên RoomieHome thật ở macOS.

1. Cài Xcode Command Line Tools bằng `xcode-select --install` nếu chưa có. Từ thư mục mã nguồn, chạy `bash mac/build.sh`. Chép `bin/RMH.app` vào Applications. Bản tự biên dịch dùng chữ ký ad hoc, chưa được Apple công chứng.
2. Mở RMH, cấp quyền **Trợ năng (Accessibility)** cho RMH trong cài đặt quyền riêng tư của macOS và mở lại nếu cần. Quyền này cho phép điều khiển giao diện, chỉ cấp cho bản bạn tin cậy.
3. Từ thanh menu chọn **RMH → Chọn ứng dụng RoomieHome…**, chọn đúng ứng dụng đã cài rồi mở cuộc trò chuyện. Hai chế độ mặc định tắt sau mỗi lần mở tiện ích. Bấm lại mục đã đánh dấu để tắt.
4. Nếu không nhận diện cửa sổ, kiểm tra quyền Trợ năng, tiêu đề cửa sổ và ứng dụng đã chọn. Để gỡ, thoát RMH, thu hồi quyền và xóa RMH.app.

[GitHub Actions](../../actions/workflows/macos.yml) biên dịch gói universal và thử logic một lần. Sau khi quy trình thành công, đăng nhập GitHub và mở mục Artifacts của lần chạy để lấy RMH-macOS. Kiểm thử này không thao tác trên RoomieHome.

## Giới hạn Windows

- Chỉ hỗ trợ RoomieHome cài tại `%LOCALAPPDATA%\Programs\dohagi-tech\DOHAGI TECH.exe`. Cửa sổ phải có tiêu đề RoomieHome — DOHAGI TECH.
- Giữ cuộc trò chuyện mở. Tiện ích không chuyển dự án. Codex Task có công tắc riêng. Nút bị ẩn, nhiều nút trùng tên hoặc thay đổi giao diện có thể khiến tiện ích bỏ qua yêu cầu.
- Bộ đếm ghi số lần gửi thao tác bấm, không xác nhận kết quả thực thi. Trạng thái và bộ đếm lưu trong tệp .state cạnh chương trình. Không chia sẻ tệp này.
- Để gỡ, bỏ chọn khởi động cùng Windows, chọn Tắt và thoát, thoát RMHNotice rồi xoá thư mục đã giải nén.

## Kiểm tra Windows

Chạy `bin\RoomieBashTray.exe /test | Out-String` trong PowerShell để xem kết quả nhận diện mà không gửi thao tác. Kiểm tra với chế độ tắt trước khi sử dụng.

Giấy phép MIT. Dự án độc lập, không kèm mã nguồn RoomieHome.

