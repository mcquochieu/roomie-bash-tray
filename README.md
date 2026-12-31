# RoomieBash Tray

**[Tải Windows (.exe)](https://github.com/mcquochieu/roomie-bash-tray/releases/latest/download/RoomieBashTray.exe)** · **[Tải macOS (.zip)](https://github.com/mcquochieu/roomie-bash-tray/releases/latest/download/RMH-macOS.zip)** · [Thông tin và SHA-256](https://github.com/mcquochieu/roomie-bash-tray/releases/latest)

Windows 64-bit có .NET Framework 4.8: thoát bản cũ, đặt tệp EXE vào thư mục có quyền ghi rồi mở. Nếu muốn giữ cài đặt Bash và bộ đếm, thay tệp cũ tại cùng vị trí. Mac: giải nén, kéo RMH.app vào Applications và làm theo bước 2 của mục macOS. Hai bản chưa có chữ ký thương mại. Không bỏ qua cảnh báo hệ thống nếu bạn chưa xác minh nguồn tải.

Tiện ích độc lập cho RoomieHome tiếng Việt trên Windows và macOS (thử nghiệm).

> **Cảnh báo** Khi bật, tiện ích chấp nhận mọi yêu cầu Bash nhận diện được, kể cả lệnh có thể xoá tệp hoặc gửi dữ liệu. Tiện ích không kiểm tra nội dung lệnh. Chỉ bật khi bạn tin tưởng nguồn lệnh.

## Windows 1.3.3 · Cập nhật trong ứng dụng

**Windows 1.3.3** · Từ 1.3.0 trở lên, mở menu RMH cạnh đồng hồ → Kiểm tra cập nhật → mở lại menu → Cập nhật ngay. RoomieBashTray.exe là ứng dụng chạy trực tiếp. Nếu cài mới, lưu vào thư mục cố định có quyền ghi.

Trong **Vận hành tự động**, bật riêng từng tùy chọn nếu cần. Tự phục hồi mở lại RMH khi thoát bất ngờ hoặc quét kẹt hơn 90 giây nếu giao diện còn phản hồi và không đang gửi thao tác. Sau phục hồi, tự duyệt tắt để người dùng kiểm tra. Tự cài bản mới chỉ chạy khi các chế độ duyệt đã tắt và không còn yêu cầu đang theo dõi. Có cảnh báo và nhật ký cục bộ.

**macOS** giữ nguyên gói thử nghiệm, cập nhật thủ công. Các tệp chưa có chữ ký nhà phát hành thương mại. Chỉ bật tự duyệt trong môi trường tin cậy vì RMH không kiểm tra nội dung lệnh, có thể cho phép xóa hoặc gửi dữ liệu.

[Xem hướng dẫn vận hành](HUONG-DAN.txt)

Từ bản 1.3.0, mở menu RMH cạnh đồng hồ, chọn **Kiểm tra cập nhật**, mở lại menu rồi chọn **Cập nhật ngay**. Bản 1.3.1 giảm số lần quét khi chờ, bỏ qua hộp thoại có nhiều tiêu đề và giới hạn thời gian chờ khi khởi động bản cập nhật.

Tải EXE một lần từ đầu trang. Thoát bản cũ, đặt bản mới cùng tên vào thư mục cũ và giữ tệp .state nếu muốn giữ bộ đếm. Khi mở và mỗi 24 giờ, RMH kiểm tra GitHub Releases. Khi thấy **Cập nhật ngay**, bấm để tải, kiểm tra SHA-256 và phiên bản rồi khởi động lại. Có thể kiểm tra thủ công từ menu. Nếu máy chặn mạng, thử lại sau. Cần thư mục có quyền ghi.

Tệp .previous là bản dự phòng. Nếu khởi động bản mới thất bại, RMH thử khôi phục bản trước. Nếu cần khôi phục thủ công, thoát RMH, giữ lại tệp .state, đổi tên EXE hiện tại và bỏ đuôi .previous khỏi bản dự phòng. Mã SHA-256 lấy từ cùng kho phát hành giúp phát hiện tệp hỏng, không thay thế chữ ký số. Chỉ dùng bản từ kho tin cậy. macOS vẫn cập nhật thủ công.

**Bật tất cả** bật Bash, Codex Task liên tục, WebSearch và Write cho phiên này. Có thể bật riêng trong **Tùy chọn**. RMH bấm **Cho phép**, bỏ qua **Cho phép luôn**. Write có thể ghi đè tệp, WebSearch có thể gửi truy vấn ra ngoài. Sau khi khởi động lại, chỉ cài đặt Bash đã lưu riêng được khôi phục. Kiểm tra lại các công tắc trước khi dùng.

## Windows

Nếu muốn tự biên dịch hoặc dùng thêm RMHNotice, thực hiện các bước sau.

1. Trên Windows 64-bit có .NET Framework 4.8 và trình biên dịch C#, tải mã nguồn và giải nén vào thư mục có quyền ghi.
2. Mở PowerShell tại thư mục đó và chạy `.\build.ps1`.
3. Chạy `bin\RoomieBashTray.exe`. Bản mới mặc định tắt. Bấm biểu tượng RMH ở khay hệ thống để bật hoặc tắt. Di chuột lên biểu tượng để xem trạng thái.
4. Tuỳ chọn chạy `bin\RMHNotice.exe` để theo dõi nhãn chờ duyệt ở danh sách cuộc trò chuyện. Chức năng này đang thử nghiệm và có thể bỏ sót dấu chấm màu không có nhãn.

## Theo dõi khi chuyển cửa sổ trên Windows (1.2.1)

Giữ cuộc trò chuyện cần duyệt mở, dùng Alt+Tab để chuyển sang ứng dụng khác. Không thu nhỏ RoomieHome. RMH kiểm tra định kỳ và lắng nghe thay đổi giao diện của tiến trình RoomieHome. Nếu có nhiều nút Cho phép, RMH bỏ qua để tránh chọn nhầm.

Mở menu RMH để xem thời điểm và trạng thái ngay trước lần gửi gần nhất. “Gửi khi chạy nền” nghĩa là RoomieHome không ở phía trước khi RMH bắt đầu gửi thao tác. Dòng này không xác nhận lệnh đã chạy xong. Nếu ứng dụng chưa hiển thị nút cho Windows, RMH vẫn có thể phải đợi bạn mở lại cửa sổ. Hỗ trợ chạy nền còn thử nghiệm.

## Khóa màn hình và chế độ ngủ

RMH thao tác trên giao diện đang hiển thị. Khi nhận được tín hiệu khóa, ngủ hoặc chuyển khỏi phiên làm việc, RMH tạm dừng quét và giữ các công tắc trong bộ nhớ. Khi mở khóa và trở về phiên, RMH quét lại nếu ứng dụng vẫn chạy. Không đảm bảo duyệt lúc máy khóa. Một yêu cầu còn mở có thể được duyệt sau khi bạn trở lại. Tiện ích không thay đổi cài đặt khóa máy. Trên Mac, việc nhận tín hiệu khóa còn phụ thuộc phiên bản macOS.

## Codex Task

**Liên tục** · Chọn mục Codex Task liên tục và xác nhận để tự bấm mọi yêu cầu Codex Task nhận diện được, kể cả khi chuyển dự án. Chọn lại để tắt. Chế độ này mặc định tắt mỗi lần mở RMH. Không có thông báo nổi sau mỗi lần bấm. Kiểm tra trạng thái và bộ đếm trong menu. Trên Windows, menu tự đóng sau khoảng 8 giây không thao tác.

**Một lần** · Tắt chế độ liên tục trước khi chọn chế độ này.

Trong menu RMH, chọn **Bật tự duyệt Codex Task (1 lần)** trên Windows hoặc **Codex Task • một lần** trên Mac và xác nhận. Công cụ chờ đến khi gửi được một lần bấm Cho phép, không có giới hạn 5 giây. Chọn lại để hủy. Thoát chương trình cũng hủy lượt chờ. Bash hoạt động độc lập và không tiêu lượt Codex Task.

Lượt chờ áp dụng cho yêu cầu nhận diện được tiếp theo, kể cả khi bạn chuyển cuộc trò chuyện. Hãy hủy trước khi chuyển nếu cần. Tác vụ có thể xoá tệp hoặc gửi dữ liệu. Bộ đếm gộp cả hai loại. Hệ điều hành xác nhận gửi thao tác không có nghĩa tác vụ đã chạy xong. Nếu nút vẫn còn, hãy kiểm tra trước khi bật lại.

Trên Windows ở chế độ một lần, sau khi xác nhận bật, di chuột lên biểu tượng RMH để xem **CHỜ**. Khi đã gửi thao tác, **KIỂM TRA** nghĩa là RMH đang chờ nút biến mất hoặc bị vô hiệu hóa và không bấm lặp. Mở menu để xem lý do và thời điểm thay đổi gần nhất. Nếu nút vẫn còn, hãy kiểm tra trong RoomieHome. Chọn hủy theo dõi không thu hồi được thao tác đã gửi.

## macOS 12 trở lên (thử nghiệm)

Dành cho Mac Intel và Apple Silicon. Cần có ứng dụng RoomieHome cho Mac với tiêu đề cửa sổ và nhãn tiếng Việt giống bản Windows. Chưa kiểm thử trên RoomieHome thật ở macOS.

1. Cài Xcode Command Line Tools bằng `xcode-select --install` nếu chưa có. Từ thư mục mã nguồn, chạy `bash mac/build.sh`. Chép `bin/RMH.app` vào Applications. Bản tự biên dịch dùng chữ ký ad hoc, chưa được Apple công chứng.
2. Mở RMH, cấp quyền **Trợ năng (Accessibility)** cho RMH trong cài đặt quyền riêng tư của macOS và mở lại nếu cần. Quyền này cho phép điều khiển giao diện, chỉ cấp cho bản bạn tin cậy.
3. Từ thanh menu chọn **RMH → Chọn ứng dụng RoomieHome…**, chọn đúng ứng dụng đã cài rồi mở cuộc trò chuyện. Hai chế độ mặc định tắt sau mỗi lần mở tiện ích. Bấm lại mục đã đánh dấu để tắt.
4. Nếu không nhận diện cửa sổ, kiểm tra quyền Trợ năng, tiêu đề cửa sổ và ứng dụng đã chọn. Để gỡ, thoát RMH, thu hồi quyền và xóa RMH.app.

[GitHub Actions](../../actions/workflows/macos.yml) biên dịch gói universal và thử logic một lần. Sau khi quy trình thành công, đăng nhập GitHub và mở mục Artifacts của lần chạy để lấy RMH-macOS. Kiểm thử này không thao tác trên RoomieHome.

## Giới hạn Windows

- Windows nhận diện RoomieHome không phân biệt chữ hoa, chữ thường, khoảng trắng và các dấu gạch thông dụng. Tên cửa sổ có thể chỉ gồm RoomieHome hoặc kèm DOHAGI TECH. Tệp DOHAGI TECH.exe phải nằm trong thư mục dohagi-tech, DOHAGI TECH hoặc RoomieHome bên dưới LocalAppData\Programs, Program Files hoặc Program Files (x86).
- Giữ cuộc trò chuyện mở. Tiện ích không chuyển dự án. Codex Task có công tắc riêng. Nút bị ẩn, nhiều nút trùng tên hoặc thay đổi giao diện có thể khiến tiện ích bỏ qua yêu cầu.
- Bộ đếm ghi số lần gửi thao tác bấm, không xác nhận kết quả thực thi. Trạng thái và bộ đếm lưu trong tệp .state cạnh chương trình. Không chia sẻ tệp này.
- Để gỡ, bỏ chọn khởi động cùng Windows, chọn Tắt và thoát, thoát RMHNotice rồi xoá thư mục đã giải nén.

## Kiểm tra Windows

Chạy `bin\RoomieBashTray.exe /test | Out-String` trong PowerShell để xem kết quả nhận diện mà không gửi thao tác. Kiểm tra với chế độ tắt trước khi sử dụng.

Giấy phép MIT. Dự án độc lập, không kèm mã nguồn RoomieHome.
