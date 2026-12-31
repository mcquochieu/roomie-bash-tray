# Windows · chống bấm lặp

Trên 1.4.11 từng ghi nhận EE ngay sau một vòng quét và AAB sau hai vòng. Cần tách số lần gọi Invoke khỏi số Click. Thử thêm khi tên nút tạm biến mất rồi trở lại. Mỗi nút chỉ được gửi một lần trong phiên kể cả nếu bị mất khỏi một lượt quét. Năm thẻ khác nhau phải vẫn nhận đủ năm lượt. Không thử với yêu cầu thật.

## Bằng chứng trên Windows 10.0.26300

- Bản cũ 235cb67, thử mất nhãn trong một lượt dò. Hai lần SEND, kết quả EE. Vết gọi đi qua IAccessible.accDoDefaultAction (bin/before.txt).
- Kịch bản ban đầu không đổi nhãn. Một lần SEND rồi E, sau đó DUP E từ Form.ProcessDialogKey và Button.PerformClick trước SEND tiếp theo (bin/old1.txt). Không xác định nguồn phím. Chỉ cửa sổ thử tách Enter và Space, vẫn đếm mọi Click thực tế và đối chiếu với số lượt gửi.
- 1.4.12 giữ lại mã tiến trình và RuntimeId trong bộ nhớ phiên, ghi nhận nguyên tử trước khi gọi. Không lưu nội dung hay tự thử lại sau lỗi mơ hồ. Khi nhãn biến mất, lượt dò không xóa lịch sử.
- Bộ verify.ps1 đạt (bin/qa.txt). Năm thẻ Edit, Bash, WebSearch, Write, Codex Task ghi nhận EBSWT. Hai vòng quét cuối không gửi thêm. Cửa sổ mô phỏng có lúc nhận tiêu điểm. Chưa kiểm chứng trên máy đích, RoomieHome thật hay macOS.
- Không đảm bảo chống trùng qua khởi động lại hoặc khi giao diện tạo mã mới cho yêu cầu cũ. Nếu Windows tái sử dụng mã thì có thể bỏ qua thẻ mới. Bộ nhớ tăng theo số nút đã gửi trong phiên. Nếu có sự cố hãy tắt tự duyệt và kiểm tra thủ công. Khi cần quay lại 1.4.11, tắt cập nhật tự động và dùng gói từ bản phát hành trước, lưu ý lỗi mất nhãn ở bản đó.
- Ba lượt kiểm tra bổ sung đều đạt 5 lượt gửi cho 5 thẻ, không lặp (bin/recheck1.txt đến bin/recheck3.txt).

## Thay nút trong cùng thẻ

Thay riêng nút Cho phép sau lượt A. Yêu cầu vẫn là A, kết quả phải là ABC, kể cả khi ba thẻ có tiêu đề và nội dung giống nhau.

Windows 10.0.26300, 1.4.12 (a79107c) cho kết quả ABCA trong bin/before-replace.txt. 1.4.13 cho ABC ở cả bốn lượt (bin/qa.txt và bin/replace1.txt đến bin/replace3.txt). Toàn bộ verify.ps1 đạt, vẫn có cảnh báo tiêu điểm bàn phím trên thẻ mô phỏng. Chưa thử trên RoomieHome thật. Khi cần quay lại, dùng phiên bản 1.4.12 với tự duyệt tắt vì bản đó có thể gửi lại khi thay nút. Lịch sử chỉ trong phiên và chỉ hiệu lực khi còn ít nhất một mã giao diện được giữ lại.
