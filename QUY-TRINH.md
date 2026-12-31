# Quy trình sản xuất và bảo trì ứng dụng

Dùng từ lúc nhận yêu cầu đến sau khi người dùng đã nâng cấp. Mỗi mục ghi một trong bốn trạng thái **Đạt**, **Lỗi**, **Chưa thử**, **Không áp dụng**. Với hai trạng thái cuối ghi lý do. Người phát triển chuẩn bị bằng chứng, người duyệt đối chiếu cả hành trình. Nếu chỉ có một người, thực hiện lượt rà soát riêng từ bản đóng gói sạch, không dựa vào môi trường lập trình.

## 1. Chốt kết quả trước khi viết mã
Ghi ai sử dụng, thiết bị, phiên bản cũ, dữ liệu phải giữ, thao tác tối đa, điều gì tuyệt đối không được xảy ra. Mỗi yêu cầu có một phép thử. Ví dụ với RMH, từ Desktop người dùng mở lại được đúng phiên đang chạy và chỉ cần một lần nhấn để cập nhật khi đã thấy bản mới. Không chuyển cửa sổ, không gửi lệnh thật trong phép thử. Chốt phạm vi từng hệ điều hành, chi phí và điều kiện ngoại tuyến.

## 2. Tái hiện và thiết kế
Thử trên bản cũ, xác định bước hỏng và lưu đầu ra đã bỏ thông tin cá nhân. Xem lại lỗi từng xảy ra. Xác định dữ liệu, quyền và tình huống có thể làm mất tệp hoặc thực hiện trùng. Ghi trước cách quay lại. Mỗi lỗi sửa xong bổ sung một kiểm tra lâu dài.

## 3. Phát triển và rà soát
Giữ thay đổi nhỏ, kiểm tra khác biệt trước khi ghép. Kiểm tra tên và phiên bản ở giao diện, tệp thực thi, bộ cài, hướng dẫn và kênh cập nhật. Kiểm tra chạy hai bản, quyền ghi, mất mạng, thông báo bị tắt, dữ liệu cũ và chế độ người dùng đã chủ động tắt. Không ghi nội dung lệnh hay thông tin đăng nhập vào nhật ký. Không gửi lại giao dịch chưa rõ kết quả.

## 4. Kiểm thử từ bản sạch
Trên Windows dùng PowerShell 7 chạy `pwsh -File ./verify.ps1`. Xem `bin/qa.txt` và mã thoát. Mỗi bộ phải kết thúc thành công. Workflow quality.yml chạy lại trên push và pull request khi được đưa lên GitHub. Kiểm tra giao diện cần phiên desktop hỗ trợ UI Automation. Lỗi môi trường phải ghi là chưa xác minh, không tự bỏ qua. Trên Mac dùng quy trình macos.yml và kiểm tra thủ công trên hệ điều hành đã cam kết.

| Hành trình | Điều kiện để đánh dấu đạt |
|---|---|
| Máy mới | Tài khoản thường, đường dẫn có dấu, cài từ tệp phát hành, mở từ Desktop và Start sau khi xóa tệp tải về |
| Mở lần hai | Hiện đúng cửa sổ, không tạo thêm phiên chính, đóng cửa sổ vẫn chạy nền, thoát thật không tự bật lại |
| Công việc thật | Tạo dữ liệu thử vô hại. Kiểm tra kết quả ở nơi nhận khi chuyển cửa sổ, nhiều dự án, thu nhỏ, khóa và mở khóa. Ghi rõ giới hạn |
| Không có việc | Không báo giả, không chiếm chuột. Đo CPU, RAM và thời gian đáp ứng cùng kịch bản với bản trước. Theo dõi cả phiên dài |
| Lỗi | Mất mạng, thiếu quyền ghi, thông báo bị chặn, ứng dụng treo hoặc thoát. Có hướng xử lý, giới hạn thử lại và nhật ký |
| Nâng cấp | Từ bản ổn định gần nhất bằng đúng kênh thật, giữ dữ liệu và lối tắt, kiểm tra phiên bản sau mở lại, tệp hỏng phải bị từ chối |
| Khôi phục và gỡ | Thử cập nhật hỏng và quay lại, xác nhận không mất dữ liệu. Gỡ sạch tiến trình, khởi động cùng máy và lối tắt. Nêu rõ dữ liệu nào được giữ |

## 5. Quyết định phát hành
Dừng nếu sai quyền, sai đích, mất dữ liệu, lỗi cài đặt, không khôi phục được hoặc thiếu bằng chứng cho tính năng chính. Không đưa bản chưa kiểm tra lên kênh cập nhật ổn định. Có thể chia sẻ bản thử riêng với danh sách giới hạn. Cập nhật hướng dẫn và ghi rõ điều thay đổi. Người duyệt ghi phiên bản, commit, kết quả, vấn đề còn mở và quyết định.

## 6. Phát hành và hậu kiểm
Đóng gói một lần và phát hành đúng tệp đã kiểm thử. Xác minh chữ ký nếu có, mã SHA-256 và phiên bản. Tải thử từ liên kết công khai, kiểm tra bằng bộ cập nhật cũ, sau đó thử trên một máy trước khi phổ biến. Theo dõi lỗi ngày đầu và tuần đầu. Nếu có sự cố nghiêm trọng, ngừng phân phối bản lỗi, hướng dẫn khôi phục và phát hành bản sửa có số phiên bản cao hơn. Đổi liên kết về bản cũ không tự hạ phiên bản đã cài.

## Phiếu nghiệm thu tái sử dụng
- Ứng dụng, phiên bản, commit, ngày, người kiểm tra, môi trường
- Tình huống, bước thực hiện, kết quả mong đợi, thực tế, trạng thái, tệp bằng chứng
- Lỗi còn lại, người xử lý, điều kiện kiểm tra lại và phương án quay về
- Quyết định phát hành, phạm vi người dùng, lịch hậu kiểm

## Hoàn tất thay đổi RMH
Sau mỗi lần hoàn tất thay đổi RMH, chủ động đẩy mã nguồn liên quan lên GitHub. Với thay đổi ứng dụng đã qua kiểm thử, tăng phiên bản, phát hành GitHub Release mới nhất kèm bộ cài, tệp cập nhật và mã SHA-256. Kiểm tra lại đường tải công khai bằng trình cập nhật phiên bản trước rồi báo kết quả. Nếu có lỗi chặn phát hành, báo rõ tình trạng và giữ kênh ổn định ở phiên bản hoạt động.
