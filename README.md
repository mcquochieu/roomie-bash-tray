# RoomieBash Tray

**Windows 1.4.17** · Mở RMH → Kiểm tra cập nhật → Cập nhật ngay. Máy mới tải [RMH-Setup.exe](https://github.com/mcquochieu/roomie-bash-tray/releases/latest/download/RMH-Setup.exe).

- Thêm **Glob** để duyệt tìm tệp theo mẫu tên. Bật riêng trong **Tùy chọn → Bật tự duyệt Glob**, dùng **Bật tất cả** (8 công cụ) hoặc chọn Glob trong **Hẹn bật lại**. Tên và đường dẫn có thể chứa thông tin riêng tư. Chỉ bật trong dự án tin cậy.
- RMH nhắm đến nút **Cho phép** từng lần. Kiểm thử với hai thẻ Glob mô phỏng, thẻ có tên gần giống và thẻ Write đang tắt. Chưa thử trên RoomieHome thật. Gói macOS giữ nguyên.

- Trong **Hẹn tắt**, chọn 5 phút, đánh dấu **Tự bật lại sau khi tắt (phút)** và nhập 60. RMH chạy thêm 5 phút, nghỉ đủ 60 phút từ lúc tắt rồi bật lại các chế độ đang dùng ngay trước lúc tắt. Lịch chỉ chạy một lần. Có thể nhập hai khoảng thời gian khác. Tắt tất cả thủ công trước hạn hoặc thoát hẳn sẽ hủy lịch. Khi hết giờ nghỉ mà máy đang khóa, RMH chờ mở khóa.
- RMH kiểm tra GitHub khi khởi động, khi mở lại từ biểu tượng và mỗi 15 phút khi chạy nền. Khi có bản mới, RMH gửi thông báo Windows một lần cho mỗi phiên bản trong phiên chạy. Bấm thông báo để mở RMH. Nếu đang khóa máy, RMH đợi mở khóa.
- Windows có thể ẩn thông báo. Trong RMH, xem số phiên bản và nút **Cập nhật ngay** màu xanh hoặc chọn cập nhật gần đầu menu cạnh đồng hồ. Khi đã bật tự cài, RMH chờ ít nhất một phút từ lúc gửi thông báo và chỉ cài khi không còn lịch hẹn hoặc chế độ tự duyệt đang bật.
- Đã thử logic thông báo bằng phiên bản mô phỏng trên Windows. Gói macOS giữ nguyên.

- Trong **Hẹn bật lại**, bấm **Chọn tất cả** để đánh dấu cả 11 mục, gồm Codex Task liên tục, chuyển chat có chấm cam và duyệt khi thu nhỏ. Có thể **Bỏ chọn tất cả** hoặc chỉnh từng mục trước khi bấm **Đặt hẹn**. Chỉ chọn những quyền phù hợp với các dự án tin cậy.
- Đã thử chọn, bỏ chọn, chỉnh từng mục và xác nhận trên cửa sổ hẹn giờ Windows. Gói macOS giữ nguyên.

- Khi đang tự duyệt, chọn **Hẹn tắt**, nhập số phút hoặc chọn nhanh 5, 15, 30, 60 phút. Hết giờ RMH dừng mọi chế độ tự duyệt và tiếp tục chạy nền. Thao tác đã gửi trước đó vẫn có thể hoàn tất.
- **Hẹn bật lại** tạm dừng ngay và bật lại các chế độ đã chọn khi đến giờ và phiên Windows sẵn sàng.
- Xem đồng hồ giờ, phút, giây và giờ thực hiện trên cửa sổ chính. Khi chạy nền, xem thời gian còn lại ở biểu tượng cạnh đồng hồ. Có thể ghép hẹn tắt và bật lại trong cùng một lịch. Có thể đổi giờ hoặc hủy trực tiếp. Hủy hẹn tắt giữ nguyên chế độ đang bật. Hủy hẹn bật lại giữ tắt.
- Thoát hẳn sẽ hủy lịch. Trong khi hẹn tắt, Bash không tự bật lại sau khi thoát. Bản macOS giữ nguyên.

- RMH ghi nhớ mã giao diện của thẻ, tiêu đề và hai nút trong phiên. Nếu RoomieHome thay riêng nút Cho phép, RMH sẽ bỏ qua thẻ đã gửi. Không cần cài thêm, không lưu nội dung lệnh.
- Khi toàn bộ mã thay đổi hoặc RMH khởi động lại, cùng yêu cầu có thể được nhận diện là mới. Nếu một mã được dùng lại, thẻ mới có thể bị bỏ qua. Kiểm tra thủ công khi chưa rõ kết quả.
- Đã kiểm tra bằng thẻ mô phỏng trên Windows. Chưa thử trên RoomieHome thật. Bản macOS giữ nguyên.

- Chọn **Hẹn bật lại** ngay trên cửa sổ RMH hoặc menu cạnh đồng hồ. Chọn 5, 15, 30, 60 phút hoặc nhập số phút mong muốn từ 1 phút, kể cả 90, 120 hoặc 15.000 phút. Kiểm tra các chế độ rồi nhấn **Đặt hẹn** để tạm dừng ngay. Nếu vừa tắt tất cả, RMH gợi ý lại các công cụ trong phiên.
- Xem đếm ngược trong RMH. Mở **Tùy chọn RMH** để đổi giờ, bật lại ngay hoặc hủy hẹn và giữ tắt.
- Đóng cửa sổ vẫn chạy nền. Thoát hẳn hoặc khởi động lại sẽ hủy lịch. Nếu đến giờ khi đang khóa Windows, RMH chờ mở khóa. Các quyền bật lại chỉ áp dụng trong phiên này. Chỉ chọn công cụ cho dự án tin cậy vì lệnh có thể sửa, xóa hoặc gửi dữ liệu.
- Đã thử bằng đồng hồ mô phỏng. Gói macOS giữ nguyên, chưa có hẹn giờ.

- Thêm **WebFetch** vào **Bật tất cả** (8 chế độ). Có thể bật riêng trong Tùy chọn. WebFetch cho phép truy cập URL, kể cả địa chỉ có thông tin riêng tư. Chỉ bật trong dự án tin cậy.
- Đã kiểm thử hai thẻ WebFetch cùng lúc trên giao diện mô phỏng. RMH chọn Cho phép từng lần và bỏ qua WebSearch khi chế độ đó tắt.
- Chuyển chat vẫn là tính năng thử nghiệm, không có thay đổi trong bản này. Gói macOS giữ nguyên và cập nhật thủ công.

- Chẩn đoán ngay trong RMH. Chọn **Tắt tất cả → Kiểm tra nhận diện sau 3 giây (không bấm)**. Đưa RoomieHome lên trước, để hiện cả dòng đang chọn và dòng có chấm cam. Không cần tải tiện ích riêng. Bổ sung nhận diện + Chat mới và xử lý tỷ lệ hiển thị Windows.
- Thêm **Read** vào **Bật tất cả**. Trợ lý có thể đọc tệp riêng tư. Chỉ bật khi tin tưởng các dự án liên quan. Chuyển chat vẫn là tùy chọn thử nghiệm riêng.
- Giảm thời gian chờ chuyển chat mặc định từ 5 giây xuống 1 giây. Vào **Tùy chọn → Thời gian chờ chuyển chat** để chọn 0,5 / 1 / 3 / 5 giây. RMH ghi nhớ lựa chọn. Đây là thời gian ngừng thao tác tối thiểu, còn phụ thuộc vào lượt quét và tốc độ phản hồi.
- Cải thiện nhận diện chấm cam khi Windows không hiển thị nút tùy chọn bên cạnh dòng chat. Edit nằm trong Bật tất cả. Xử lý lần lượt các thẻ yêu cầu riêng biệt thuộc chế độ đã bật. Chỉ dùng với dự án tin cậy vì lệnh có thể sửa, xóa hoặc gửi dữ liệu.
- Thử nghiệm chuyển chat có chấm cam và duyệt khi thu nhỏ. Hai tùy chọn này mặc định tắt. Chuyển chat cần RoomieHome ở phía trước, nhìn thấy cả hai dòng chat và ngừng thao tác theo thời gian đã chọn. Không áp dụng khi khóa máy.
- Đã thử bằng giao diện mô phỏng. Chưa xác minh trên mọi phiên bản RoomieHome. Khi gửi thao tác, Windows có thể chuyển tiêu điểm bàn phím.
- Sửa lối tắt bị mất và cải thiện cài lại. Gói macOS giữ nguyên và cập nhật thủ công. Tệp chưa có chữ ký nhà phát hành thương mại.

[Hướng dẫn chuyển chat](CHAT-TEST.md) · [Hướng dẫn chạy nền](BACKGROUND.md)

**Từ 1.4.0** · Mở RMH trên Desktop để xem phiên bản và kiểm tra bản mới kể cả khi ứng dụng đang chạy nền. Bấm Cập nhật ngay để tải và mở lại. Đóng cửa sổ chính vẫn chạy nền. Các chế độ chỉ bật trong phiên sẽ tắt khi cập nhật. Nếu mất biểu tượng, chọn Tạo lại biểu tượng Desktop trong menu khay hệ thống.

Có thêm nhận diện nhãn Chờ duyệt ở đầu cửa sổ, đã thử trên cửa sổ mô phỏng. Chỉ bật tự duyệt với nguồn tin cậy vì lệnh có thể xóa hoặc gửi dữ liệu. Tệp chưa có chữ ký nhà phát hành thương mại. Gói macOS giữ nguyên và vẫn cập nhật thủ công.

[Tải macOS](https://github.com/mcquochieu/roomie-bash-tray/releases/latest/download/RMH-macOS.zip) · [Hướng dẫn](HUONG-DAN.txt)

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

## Kiểm tra trước phát hành

[Quy trình](QUY-TRINH.md). Chạy pwsh -File ./verify.ps1 trên Windows và xem bin/qa.txt.
