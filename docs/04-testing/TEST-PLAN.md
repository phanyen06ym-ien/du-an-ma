# Kế hoạch kiểm thử

## Cấp độ kiểm thử

Phân loại theo chương VII môn Quản lý dự án và bài 00 môn Phát triển ứng dụng di động.

| Loại | Dự án dùng gì | Khi nào | Tình trạng M1 |
|---|---|---|---|
| Đơn vị | EditMode cho luật trận, mạng, đồng hồ | Trước mỗi PR sửa mã | 86/86 |
| Tích hợp | PlayMode cho joystick, HUD, scene | Trước mỗi PR sửa mã hoặc scene | 9/9 |
| Chức năng | [TC01–TC13](TEST-CASES.md) | Trên bản ứng viên của mốc | 13/13 trên Galaxy A23 |
| Hệ thống | Trọn trận từ APK, đủ 600 giây một lần | Trước nghiệm thu mốc | Đạt, hai trận đủ 600 giây |
| Hiệu năng | [Đo FPS](PERFORMANCE-TEST.md) ba lượt 60 giây | Mỗi mốc, sau tối ưu | Đã đo trên A23 |
| Nhiều thiết bị | [Thử thiết bị](DEVICE-TEST.md) | Mỗi mốc | Một máy thật, một giả lập |
| Giao diện, trải nghiệm | Hai tỷ lệ màn hình, phản hồi người chơi | Mỗi mốc | Một người trên điện thoại |
| Bảo mật | Không lưu bí mật trong app, kiểm tra quyền Android của APK | Trước M5 | Chưa làm |
| Chấp nhận | Yến đối chiếu tiêu chí và ký biên bản | Cuối mốc | M1 đạt ngày 30/12/2026 |

## Quy tắc

- Ghi commit, bản build, thiết bị, kết quả từng ca và issue lỗi.
- Chưa có bằng chứng thì ghi chưa xác nhận. Kết quả trên Editor không thay kết quả trên điện thoại.
- Đổi bản build thì xác định các ca bị ảnh hưởng và chạy lại.
- M2 bổ sung ca cho HP, hồi chiêu, máy đối thủ và đa chạm khi vừa kéo cần vừa bấm đấm.
