# Lưu dữ liệu

Phần này làm ở M3 theo FR22 trong [SRS](SRS.md). M1 không lưu gì giữa hai lần mở game.

## Chọn cách lưu

Bài 07 môn Phát triển ứng dụng di động so sánh ba nhóm lưu trữ. Cột cuối là lựa chọn đề xuất trong Unity.

| Loại dữ liệu | Cách trong bài giảng | Đề xuất cho dự án |
|---|---|---|
| Cài đặt nhỏ, không nhạy cảm | AsyncStorage, khóa và giá trị, không mã hóa | PlayerPrefs lưu âm lượng và độ nhạy |
| Dữ liệu có cấu trúc | SQLite | Tệp JSON cho lịch sử trận nếu được duyệt. Chưa cần cơ sở dữ liệu |
| Dữ liệu nhạy cảm | Encrypted Storage | Không có trong phạm vi bản đầu |

PlayerPrefs không mã hóa. Không lưu mật khẩu, token hoặc thông tin cá nhân.

## Kiểm tra

| Tình huống | Kết quả mong đợi |
|---|---|
| Mở lần đầu | Dùng giá trị mặc định |
| Đổi cài đặt, đóng hẳn rồi mở lại | Giữ giá trị đã chọn |
| Dữ liệu thiếu hoặc hỏng | Về mặc định, không thoát game |
| Cập nhật APK mới | Giữ cài đặt cũ |
