# Điều kiện nghiệm thu M0–M5

Ngày dưới đây là hạn theo [Gantt](GANTT.md). Các tag là mục tiêu theo [quy tắc phiên bản](../03-software-deployment/VERSIONING.md). Việc gộp PR xác nhận thay đổi mã nguồn. Quyết định qua mốc còn cần minh chứng sản phẩm.

| Mốc | Hạn và tag dự kiến | Điều kiện qua mốc | Hồ sơ cần lưu |
|---|---|---|---|
| [M0 · Chuẩn bị](../06-milestone-reports/M0-PreProduction/README.md) | Trước Sprint 1, không gắn tag | Cả nhóm mở được project đúng phiên bản, thống nhất luật, cấu trúc và quy trình review | [Nền tảng dự án](../PROJECT-FOUNDATION.md), kiểm tra môi trường |
| [M1 · Prototype](../06-milestone-reports/M1-Prototype/README.md) | 03/01/2027 · `v0.1.0` | Trọn một trận trên Android với joystick, camera, lực đẩy, 3 mạng, 600 giây, kết quả và chơi lại. Ít nhất một người chơi trọn một trận trên điện thoại và đánh giá độ vui theo #52 | APK, nguồn build, kiểm thử luật, FPS máy thật, phản hồi theo thiết bị và quyết định #53 |
| [M2 · Vertical Slice](../06-milestone-reports/M2-VerticalSlice/README.md) | 24/01/2027 · `v0.2.0` | Một sân và một nhân vật gần chất lượng cuối. Chơi trọn trận có HP, đối thủ máy, hoạt ảnh, âm thanh và HUD. Đối chiếu mục tiêu FPS đã chốt | Video, số đo trên máy mục tiêu, quyết định giữ hoặc bỏ online |
| [M3 · Alpha](../06-milestone-reports/M3-Alpha/README.md) | 21/02/2027 · `v0.3.0` | Đi từ menu qua cài đặt, vào trận, kết thúc và quay lại. Các chế độ đã duyệt chơi được, dữ liệu cần lưu còn sau khi mở lại | Danh sách tính năng đã khóa, lỗi và nội dung còn thiếu |
| [M4 · Beta](../06-milestone-reports/M4-Beta/README.md) | 07/03/2027 · `v0.4.0` | Đủ nội dung, không còn lỗi nghiêm trọng, qua hồi quy và ngưỡng ổn định đã thống nhất trên máy thử | Báo cáo thiết bị, hiệu năng, lỗi đã sửa và giới hạn còn lại |
| [M5 · Gold](../06-milestone-reports/M5-Gold/README.md) | 14/03/2027 · `v1.0.0` | APK ký phát hành cài và chạy được. Gộp develop vào main bằng merge commit theo quy trình nhóm | GitHub Release, APK, ghi chú phiên bản, hướng dẫn cài và khôi phục |

## Quyết định M1 sau khi tích hợp

- [#50](https://github.com/phanyen06ym-ien/du-an-ma/issues/50) hoàn thành qua [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54). APK thử được dựng trước commit tích hợp. Ghi rõ mã nền, thay đổi đi kèm và SHA-256 của tệp đã thử. Nếu dựng lại từ commit ứng viên, kiểm tra lại trên bản đó.
- Đã gộp báo cáo cho [#49](https://github.com/phanyen06ym-ien/du-an-ma/issues/49), [#51](https://github.com/phanyen06ym-ien/du-an-ma/issues/51) và [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52). Tách kết quả giả lập khỏi điện thoại thật.
- Ở [#53](https://github.com/phanyen06ym-ien/du-an-ma/issues/53), Yến ghi ngày, người duyệt, bằng chứng, lỗi tồn và kết luận. Nếu chưa đạt, giao người xử lý và ngày kiểm tra lại. Chỉ tạo tag trên commit đã xác minh khi đạt.
