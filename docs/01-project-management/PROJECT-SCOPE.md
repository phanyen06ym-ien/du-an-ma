# Phạm vi sản phẩm

Mục tiêu của bản đầu là game đối kháng vật lý 3D trên Android, một người đấu với máy khi ngoại tuyến. [Luật chơi](../02-mobile-development/GAME-RULES.md) và [SRS](../02-mobile-development/SRS.md) là căn cứ khi kiểm tra yêu cầu.

## Giới hạn từng mốc

| Mốc | Đầu ra trong phạm vi | Ranh giới |
|---|---|---|
| M1 | Sân nổi, hai khối, camera, joystick, va chạm, hồi sinh, thời gian, kết quả và chơi lại trên Android | Khối đối thủ dùng để thử lực đẩy. AI, HP và đồ họa hoàn chỉnh thuộc mốc sau |
| M2 | Một sân, một nhân vật hoàn chỉnh, âm thanh, hoạt ảnh, 100 HP mỗi mạng, đấm và đối thủ máy | Thử trọn một trận trước khi nhân rộng nội dung |
| M3 | Menu, cài đặt, lưu dữ liệu và các chế độ đã duyệt | Khóa tính năng cuối M3 |
| M4–M5 | Hoàn thiện nội dung, hồi quy, tối ưu, ký và phát hành | Sau khi khóa, ưu tiên sửa lỗi và ổn định bản bàn giao |

## Điều kiện nhận M1

1. Từ APK mở thẳng vào sân, hiển thị hai bên 3 mạng và 10:00. Kéo joystick, camera bám người chơi. Rơi trừ đúng một mạng, còn mạng thì hồi sinh.
2. Kiểm tra hết mạng, hết giờ, hòa và chơi lại theo [TC01–TC13](../04-testing/TEST-CASES.md). Chạy ít nhất một trận đủ 600 giây. Rời ứng dụng khi đang kéo phải xóa lệnh cũ và chờ xác nhận tiếp tục.
3. Kiểm tra bố cục ngang ở hai tỷ lệ, ghi thiết bị, phiên bản và kết quả đo FPS trên điện thoại. M1 thu số đo để chốt mục tiêu. Mức trung bình 30 FPS đang là đề xuất cho M4.
4. Theo [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52), ghi nhận ít nhất một trận của một người trên điện thoại. Nêu rõ thiết bị, phiên bản, cảm nhận và ý định chơi lại. Yến đối chiếu [16 gói WBS](WBS.md), lỗi còn mở, mã nguồn và APK trong [biên bản M1](../06-milestone-reports/M1-Prototype/README.md) trước khi quyết định.

## Ràng buộc và giả định

| Loại | Nội dung | Nếu không đúng |
|---|---|---|
| Ràng buộc | Hạn nộp 18/03/2027, nghỉ Tết 01–07/02/2027 | Không dời hạn. Giảm phạm vi |
| Ràng buộc | Ba thành viên, Unity 6000.3.30f1, Android 7.1 trở lên, chip ARM64 | Đổi công cụ hoặc nền tảng phải mở `change-request` |
| Giả định | Mỗi người làm được 10 giờ mỗi tuần | Tính lại [dự toán](COST-PLAN.md) và [lịch](GANTT.md) |
| Giả định | Giảng viên PROG3002 chấp nhận Unity cho bài tập lớn | Phải làm thêm sản phẩm khác, ảnh hưởng toàn bộ lịch |
| Giả định | Galaxy A23 đủ đại diện cho máy mục tiêu | Thêm máy thử và đo lại FPS |

Yến xác nhận hai giả định về giảng viên và thời gian trước khi bắt đầu M2.

## Ngoài phạm vi và kiểm soát thay đổi

Thế giới mở và cửa hàng nằm ngoài bản đầu. Online, máy chủ, bảng xếp hạng và hạ tầng cloud chưa được cam kết. Cuối M2, nếu đề xuất thêm online, nhóm ghi lợi ích, công sức, chi phí, rủi ro, phần phải cắt và quyết định vào issue `change-request`. Khi duyệt mới cập nhật SRS, WBS và Gantt. Tách yêu cầu thực hành DevOps khỏi tính năng game cho đến khi thống nhất với giảng viên.
