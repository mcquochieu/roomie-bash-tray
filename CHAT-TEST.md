# RMH 1.4.9 Windows · Thử nghiệm trên máy tính cây

Thoát RMH cũ bằng Tắt và thoát. Mở bộ cài, sau đó mở RMH trên Desktop và kiểm tra phiên bản 1.4.9. Nếu dùng bản chạy trực tiếp cũ, bộ cài không tự chuyển cài đặt từ thư mục khác. Nếu đã có RMH từ bản 1.3.0, chọn Kiểm tra cập nhật → Cập nhật ngay để giữ vị trí cài đặt.

## Kiểm tra trước khi bật
Chọn Tắt tất cả. Để RoomieHome ở phía trước, mở cuộc trò chuyện không có nút duyệt và để cuộc trò chuyện có chấm cam hiện ở thanh bên. Trong khay hệ thống, chọn Kiểm tra nhận diện (không bấm). Nếu thấy hàng xanh bằng 1 và chấm cam ít nhất 1, RMH đã đọc được hai dấu hiệu. Nếu dòng báo không có nút và số hàng bằng 0 thì bản giao diện có thể không cung cấp cấu trúc hàng dự kiến. Chỉ cần gửi dòng kết quả để chẩn đoán, không gửi nội dung lệnh.
 
## Thử trong dự án an toàn
Chỉ bật chế độ cần thử, sau đó chọn Tùy chọn → Chuyển chat có chấm cam (thử nghiệm). Tùy chọn này không nằm trong Bật tất cả và không lưu khi thoát. Không dùng khi có dự án không tin cậy vì có thể cho phép lệnh ghi, xóa, gửi dữ liệu.
Giữ RoomieHome phía trước và ngừng thao tác ít nhất 1 giây theo mặc định. Vào Tùy chọn → Thời gian chờ chuyển chat để chọn 0,5 / 1 / 3 / 5 giây. Lựa chọn được lưu cạnh tệp EXE. Việc chuyển chat còn phụ thuộc lượt quét và thời gian phản hồi. RMH tìm một hàng đang chọn và hàng chờ khác có dấu cam. Sau khi chuyển nó kiểm tra lại hàng đang chọn và từng thẻ yêu cầu. Chỉ bấm một nút mỗi lượt quét. Không dùng màu để xác định nút Cho phép. Khi các nút biến mất, RMH thử quay về dòng ban đầu. Thao tác của người dùng có thể hủy việc quay lại. Tắt tất cả dừng các chế độ.
 
## Giới hạn
Chuyển chat chỉ khi nhìn thấy hàng chat, không áp dụng khi bị che, thu nhỏ, khóa máy hoặc danh sách bị gấp. Màu tùy biến, tỷ lệ hiển thị, dòng bị đổi mã hoặc nút tùy chọn bị ẩn có thể khiến RMH bỏ qua. Nếu chat hiện tại đã có nút thì xử lý tại đó trước. Cửa sổ có thể nhận tiêu điểm khi bấm qua Windows UI Automation. Chưa kiểm chứng trên RoomieHome của máy tính cây.
Bản 1.4.9 nhận thêm nhãn + Chat mới, điều chỉnh tọa độ khi Windows phóng to. Chọn Tắt tất cả rồi Kiểm tra nhận diện sau 3 giây, mở lại RoomieHome. Tiện ích RMH-KiemTraChat.exe riêng chờ 6 giây sau khi bấm OK, không cần cài. Chuyển chat cần bật riêng sau khi mở lại RMH.
