# M1 · Prototype · Biên bản nghiệm thu

**Đạt. Yến nghiệm thu ngày 30/12/2026 tại [#53](https://github.com/phanyen06ym-ien/du-an-ma/issues/53)**, sớm 4 ngày so với hạn 03/01/2027. Hoàn thành 16/16 gói WBS. Tag [`v0.1.0`](https://github.com/phanyen06ym-ien/du-an-ma/tree/v0.1.0) gắn trên commit [`a6aa23a`](https://github.com/phanyen06ym-ien/du-an-ma/commit/a6aa23aaec6ccd5724c0a87146d5a261cb94181b).

## Bản thử và minh chứng

- [APK 0.1.0 (1) trên Drive](https://drive.google.com/file/d/1LCYsWjfXzFkHS6jz4m9bKKUC_t7efLVJ/view) cần quyền xem. Unity 6000.3.30f1, IL2CPP ARM64, Development Build. Tên và SHA-256 nằm ở phần phản hồi dưới đây.
- [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54) ghi APK dựng trên nền `e64a9b3` với thay đổi #50 trước khi tạo commit `6145b6c`. Mã tích hợp vào develop là `3154232`. Không ghi APK này được dựng từ `4b23ae4`.
- [Kiểm thử sau merge](../../04-testing/UNIT-TEST.md) trên `4b23ae4` đạt 86/86 EditMode và 9/9 PlayMode. [Galaxy A23](../../04-testing/DEVICE-TEST.md) đã thử một trận và chơi lại. [Đo hiệu năng](../../04-testing/TEST-REPORT.md) cho 29,93 FPS trên A23 và 28,01 FPS trên giả lập. Mục tiêu 30 FPS cho M4 đã chốt ngày 29/12/2026.

## Bản ứng viên 0.1.0 (2)

- Dựng ngày 29/12/2026 từ commit sạch `88f2554` bằng [lệnh build](../../03-software-deployment/ANDROID-BUILD.md). SHA-256 `d6cc27f1676ddc57dbc4ba5b67cee351ca66a42b27213b409ee68782906ba1a6`. Yến đang giữ APK, chưa phân phối cho nhóm.
- So với `develop` tại `8243f9c`, phần `Assets`, `Packages` và `ProjectSettings` chỉ thêm lệnh build trong Editor và tăng Version Code từ 1 lên 2. Mã chạy trong game không đổi.
- Trong lúc build, URP tự cập nhật ba tệp cấu hình đồ họa. Không commit các thay đổi này.
- Trên Galaxy A23, [13/13 ca đạt](../../04-testing/TEST-CASES.md). Hai bộ test đạt 95/95.
- FPS chưa đo lại. Số 29,93 thuộc bản 0.1.0 (1).

## Đối chiếu nguồn và bản cài cho #53

| Nội dung | Kết quả kiểm tra | Giới hạn |
|---|---|---|
| APK trên Drive | Tệp 45.846.964 byte. SHA-256 do Drive trả về khớp toàn bộ 64 ký tự trong [báo cáo #51](../../04-testing/TEST-REPORT.md) và phản hồi #52 | Xác nhận đúng tệp nhóm đã ghi nhận, chưa chứng minh tệp được dựng từ một commit sạch |
| Mã tích hợp | So sánh `Assets`, `Packages` và `ProjectSettings` giữa [đầu PR #54](https://github.com/phanyen06ym-ien/du-an-ma/commit/6145b6c799d0de9ef8c14676cdcf24fcce5dcd30) và [bản squash](https://github.com/phanyen06ym-ien/du-an-ma/commit/3154232b726ac63d5cf286ed94c8d9769c359f62) không có khác biệt | APK được tạo trước khi commit |
| Mã sau kiểm thử | [Từ #54 đến #57](https://github.com/phanyen06ym-ien/du-an-ma/compare/3154232...4b23ae4), trong ba thư mục trên chỉ thay đổi `Assets/_Project/Tests/EditMode/MatchManagerTests.cs` | Kết quả Editor không thay thế kiểm thử APK |
| Phạm vi chơi thử | [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52) được điều chỉnh còn tối thiểu một người chơi trên điện thoại. Yến đã thực hiện. Trung bổ sung nhận xét giả lập | Đủ số người theo tiêu chí mới, chưa thể suy rộng mức độ yêu thích |

Đã đối chiếu 15 issue hoàn thành với 15 PR đã merge bên dưới. Các phụ thuộc #42, #49, #50, #51 và #52 đều đã đóng. Gói 1.5.5 hoàn thành khi Yến ghi quyết định tại #53. Hai việc được hoãn nằm ở cuối phần xác nhận.

## Đối chiếu 16 gói

| WBS | Đầu ra | Issue | PR | Trạng thái |
|---|---|---|---|---|
| 1.1.1 | Sàn đấu | [#12](https://github.com/phanyen06ym-ien/du-an-ma/issues/12) | [#17](https://github.com/phanyen06ym-ien/du-an-ma/pull/17) | Đã gộp |
| 1.1.2 | Sân chính | [#11](https://github.com/phanyen06ym-ien/du-an-ma/issues/11) | [#16](https://github.com/phanyen06ym-ien/du-an-ma/pull/16) | Đã gộp |
| 1.2.1 | Nhân vật và joystick | [#9](https://github.com/phanyen06ym-ien/du-an-ma/issues/9) | [#22](https://github.com/phanyen06ym-ien/du-an-ma/pull/22) | Đã gộp |
| 1.2.2 | Hủy lệnh cũ | [#42](https://github.com/phanyen06ym-ien/du-an-ma/issues/42) | [#43](https://github.com/phanyen06ym-ien/du-an-ma/pull/43) | Đã gộp |
| 1.3.1 | Camera | [#33](https://github.com/phanyen06ym-ien/du-an-ma/issues/33) | [#48](https://github.com/phanyen06ym-ien/du-an-ma/pull/48) | Đã gộp |
| 1.3.2 | Lực đẩy | [#34](https://github.com/phanyen06ym-ien/du-an-ma/issues/34) | [#36](https://github.com/phanyen06ym-ien/du-an-ma/pull/36) | Đã gộp |
| 1.4.1 | Mạng và hồi sinh | [#35](https://github.com/phanyen06ym-ien/du-an-ma/issues/35) | [#40](https://github.com/phanyen06ym-ien/du-an-ma/pull/40) | Đã gộp |
| 1.4.2 | Đồng hồ | [#37](https://github.com/phanyen06ym-ien/du-an-ma/issues/37) | [#39](https://github.com/phanyen06ym-ien/du-an-ma/pull/39) | Đã gộp |
| 1.4.3 | Kết quả | [#38](https://github.com/phanyen06ym-ien/du-an-ma/issues/38) | [#41](https://github.com/phanyen06ym-ien/du-an-ma/pull/41) | Đã gộp |
| 1.4.4 | HUD và chơi lại | [#44](https://github.com/phanyen06ym-ien/du-an-ma/issues/44) | [#46](https://github.com/phanyen06ym-ien/du-an-ma/pull/46) | Đã gộp |
| 1.4.5 | Tạm dừng | [#45](https://github.com/phanyen06ym-ien/du-an-ma/issues/45) | [#47](https://github.com/phanyen06ym-ien/du-an-ma/pull/47) | Đã gộp |
| 1.5.1 | Kiểm thử luật | [#49](https://github.com/phanyen06ym-ien/du-an-ma/issues/49) | [#55](https://github.com/phanyen06ym-ien/du-an-ma/pull/55) | Đã gộp |
| 1.5.2 | APK M1 | [#50](https://github.com/phanyen06ym-ien/du-an-ma/issues/50) | [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54) | Đã gộp |
| 1.5.3 | Hiệu năng | [#51](https://github.com/phanyen06ym-ien/du-an-ma/issues/51) | [#56](https://github.com/phanyen06ym-ien/du-an-ma/pull/56) | Đã gộp |
| 1.5.4 | Chơi thử | [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52) | [#57](https://github.com/phanyen06ym-ien/du-an-ma/pull/57) | Đã gộp |
| 1.5.5 | Nghiệm thu | [#53](https://github.com/phanyen06ym-ien/du-an-ma/issues/53) | — | Đạt 30/12/2026 |

## Điều kiện Yến đã xác nhận

- [x] Commit gắn tag là [`a6aa23a`](https://github.com/phanyen06ym-ien/du-an-ma/commit/a6aa23aaec6ccd5724c0a87146d5a261cb94181b) trên `develop`. Đã so `Assets`, `Packages` và `ProjectSettings` với `88f2554`, commit dựng APK thử, không có khác biệt.
- [x] Thử [TC01–TC13](../../04-testing/TEST-CASES.md) trên Galaxy A23, gồm hai trận đủ 600 giây. Yến thực hiện ngày 29/12/2026.
- [x] NFR05 trong [SRS](../../02-mobile-development/SRS.md). Yến xác nhận game nằm ngang khi cầm dọc máy.
- [x] NFR04. Đã chạy trên Android 12, chip ARM64. Nhóm không có máy Android 7.1. Ngày 30/12/2026 Yến đồng ý hoãn phần Android 7.1 sang kiểm thử thiết bị ở M4.
- [x] Lực đẩy làm trận kết thúc nhanh. Ngày 29/12/2026 Yến quyết định chuyển việc cân chỉnh sang M2, WBS 2.3.
- [x] Ngày 29/12/2026 Yến chốt Galaxy A23 là máy mục tiêu, trung bình ít nhất 30 FPS ở M4. Xem [giới hạn 30 FPS cần gỡ trước khi đo](../../04-testing/PERFORMANCE-TEST.md).
- [x] Ghi ngày duyệt, quyết định và lý do tại #53, cập nhật liên kết tag ở đầu biên bản.

**Người duyệt** · Yến (Product Owner). **Ngày duyệt** · 30/12/2026. **Kết luận** · Đạt. 13/13 ca trên Galaxy A23 đều đạt.

**Việc hoãn** · Cân chỉnh lực đẩy sang M2, gói 2.3. Thử trên Android 7.1 sang M4.

## M1 – Phản hồi chơi thử (#52)

Tiêu chí M1 là một người chơi ít nhất một trận trên điện thoại. Yến đã hoàn thành lượt chơi này. Phản hồi của Trung trên giả lập dùng để tham khảo.

Trung tổng hợp trên APK `DuAnMa-M1-0.1.0-ARM64-61a8e35a.apk`, SHA-256 `61a8e35abb8315d9c780ac6db01b5b89ab7959801a5b4171e343a7514e16c923`. Yến đã chơi bản M1 0.1.0 ARM64 có cùng SHA-256 trên [Galaxy A23](https://github.com/phanyen06ym-ien/du-an-ma/pull/56#issuecomment-8186787511).

| Người chơi | Thiết bị và số trận | Joystick | Camera | Lực đẩy | Có muốn chơi lại? |
|---|---|---|---|---|---|
| Trung | LDPlayer 14, Android 14 (giả lập) | Ổn | Ổn | Hơi mạnh | Có |
| Yến | Samsung Galaxy A23 (SM-A235F), Android 12, ít nhất 1 trận | Dễ điều khiển, phản hồi tốt, không giữ lệnh cũ khi chuyển ứng dụng | Dễ quan sát cả nhân vật và đối thủ | Cần chỉnh để người chơi có thêm thời gian phản ứng | Có |

**Đẩy đối thủ rơi khỏi sân có vui không?** Trung thấy chưa thật sự vui vì lực đẩy làm nhân vật dễ rơi ngay, ít thời gian né hoặc giằng co. Va chạm thiếu hiệu ứng và hoạt ảnh. Trung vẫn muốn chơi lại.

Yến thấy việc đẩy đối thủ rơi khỏi sân chưa vui vì cách chơi còn đơn giản, thiếu tính cạnh tranh. Yến đề xuất cân chỉnh lực đẩy, thêm hiệu ứng và âm thanh khi va chạm, cùng hoạt ảnh khi nhân vật rơi khỏi sân.

Nhận xét trên điện thoại phản ánh trải nghiệm của riêng Yến.

Trung chưa ghi nhận lỗi nghiêm trọng. Chưa có liên kết lỗi. Đề xuất thử giảm nhẹ lực đẩy và so sánh với mức hiện tại. Sau đó thử thêm hiệu ứng va chạm, hỏi lại từng người về độ vui và ý định chơi tiếp.

Khi phát hiện lỗi, ghi bước tái hiện, tên máy và liên kết issue.
