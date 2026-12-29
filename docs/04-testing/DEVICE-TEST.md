# Kiểm thử thiết bị Android · M1

## Bản 0.1.0 (2) · 29/12/2026

| Mục | Giá trị |
|---|---|
| Tệp | `DuAnMa-M1-0.1.0-2-88f2554.apk`, 45.846.968 byte |
| SHA-256 | `d6cc27f1676ddc57dbc4ba5b67cee351ca66a42b27213b409ee68782906ba1a6`, tệp đang cài trên máy có cùng mã |
| Nguồn | [Commit 88f2554](https://github.com/phanyen06ym-ien/du-an-ma/commit/88f2554ec6f46e48cfe08fc9b145e8cad49a5581), không có thay đổi chưa commit trước khi build |
| Máy | Galaxy A23 SM-A235F, Android 12, 1080 × 2408 |
| Người thử | Yến |

Sáu phiên thử, có quay màn hình và đối chiếu lại. 13/13 ca đạt. Xem [từng ca](TEST-CASES.md). Nhật ký của Unity không có dòng lỗi.

- Khóa màn hình ở 09:39 rồi mở lại, đồng hồ vẫn 09:39 và game hỏi trước khi chơi tiếp.
- Yến xác nhận game vẫn nằm ngang khi cầm dọc máy (NFR05). Video không thể hiện cách cầm máy.
- Chưa thử trên Android 7.1 (NFR04) vì nhóm chỉ có Galaxy A23. Yến đồng ý hoãn sang M4. Chưa đo lại FPS trên bản này.
- Video gốc do Yến giữ, không đăng công khai vì có thông báo và màn hình khóa của điện thoại.

## Bản 0.1.0 (1)

**Bản cài** · 0.1.0 (1), Development IL2CPP ARM64, mã ứng dụng `com.duanma.prototype`. Xem [quy trình build](../03-software-deployment/ANDROID-BUILD.md) và [SHA-256 trong báo cáo](TEST-REPORT.md). Bảng tổng hợp từ minh chứng đã có của nhóm.

| Môi trường | Quan sát | Giới hạn |
|---|---|---|
| Galaxy A23 SM-A235F, Android 12, 5,45 GiB RAM, 2408 × 1080 | Yến đẩy đối thủ, thấy hồi sinh, thắng 1–0 và chơi lại về 3–3, 10:00 | Một thiết bị thật, chưa xác nhận Android 7.1 |
| Cùng Galaxy A23, 1920 × 1080 mô phỏng qua ADB | Thanh mạng, đồng hồ và joystick nằm trong vùng an toàn. Đã trả lại độ phân giải gốc | Hai tỷ lệ trên cùng máy |
| Galaxy A23 khi chuyển ứng dụng | Đang kéo cần thì rời ứng dụng. Đồng hồ dừng ở 09:25, bấm Tiếp tục mới chạy, cần nhận thao tác kéo mới | Khóa màn hình được thử ở bản 0.1.0 (2) |
| LDPlayer 14, Android 14, 1600 × 900 | Trung thử joystick, camera và va chạm | Giả lập, chỉ tham khảo |

Nguồn gồm [#54 và ảnh](https://github.com/phanyen06ym-ien/du-an-ma/pull/54), [đo trên A23](https://github.com/phanyen06ym-ien/du-an-ma/pull/56#issuecomment-8186787511) và [phản hồi #52](../06-milestone-reports/M1-Prototype/README.md).

## Khi thử lại

Ghi phiên bản, SHA-256, tên máy, hệ điều hành, RAM, hướng ngang, độ phân giải và cách cài. Đối chiếu [TC01–TC13](TEST-CASES.md). Ưu tiên quay đủ 600 giây, tình huống hết giờ bằng và khác mạng, đưa ứng dụng vào nền khi đang kéo, thử khóa màn hình rồi quay lại. Nếu phát hiện lỗi, ghi bước tái hiện, kỳ vọng, thực tế, Logcat và liên kết issue.
