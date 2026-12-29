# Báo cáo kiểm thử

**Rà soát sau merge ngày 29/12/2026** · Mã nguồn `4b23ae4`, Unity 6000.3.30f1 trên Windows. [Hai bộ test](UNIT-TEST.md) đạt 86/86 EditMode và 9/9 PlayMode, không trượt hoặc bỏ qua. Kết quả chạy trên Editor tách riêng khỏi APK 0.1.0 (1), được dựng trước commit tích hợp.

**Bản ứng viên 0.1.0 (2)** · Dựng từ `88f2554`, hai bộ test vẫn đạt 95/95. Trên Galaxy A23 có 9/13 ca đạt, 4 ca đạt một phần. Xem [chi tiết](DEVICE-TEST.md). Số đo FPS bên dưới thuộc bản 0.1.0 (1).

[Thiết bị](DEVICE-TEST.md) · [Phương pháp đo](PERFORMANCE-TEST.md) · [Đối chiếu ca thủ công](TEST-CASES.md) · [Biên bản chờ duyệt](../06-milestone-reports/M1-Prototype/README.md). Phần dưới giữ nguyên số liệu của #55 và #56.

## M1 – Kiểm thử luật trận (#49, NFR07)

- **Trước khi bổ sung kiểm tra đồng hồ** — Theo [xác nhận của Yến trên PR #55](https://github.com/phanyen06ym-ien/du-an-ma/pull/55#discussion_r5083622609), ngày 29/12/2026, Unity 6000.3.30f1 chạy EditMode trên commit `2faf7f768b53c7945770fd2444c3db87616891bf` đạt **86/86**, 0 thất bại, 0 bỏ qua.
- **Sau khi bổ sung kiểm tra đồng hồ** — Commit test `dc06168baf73e6c290dc5a7d602910ba2172db2e`, 2026-12-29 12:21:43Z (UTC), Unity 6000.3.30f1 trên Windows, EditMode đạt **86/86**, 0 thất bại, 0 bỏ qua. Khi người chơi hoặc đối thủ mất mạng cuối sát hạn, thời gian còn lại giữ nguyên sau cả hai lần cập nhật 0,02 giây và 600 giây.

Xem [danh sách kết quả](M1-evidence/EDITMODE-49.md) và [mã kiểm thử](../../Assets/_Project/Tests/EditMode/MatchManagerTests.cs).

Bổ sung 11 ca cho MatchManager so với bộ gốc. Năm ca kiểm tra ba kết quả khi hết giờ và mất mạng cuối sát hạn. Sáu ca còn lại kiểm tra hồi sinh trùng thời điểm hết giờ, chơi lại khi đang chờ hồi sinh, chạy đủ 600 giây theo bước 0,02 giây và hai bên cùng mất cả ba mạng. Trong các tình huống kết thúc, MatchEnded chỉ phát một lần cho mỗi trận dù tiếp tục cập nhật đồng hồ.

## M1 – Đo FPS trên Android (#51, NFR01)

Trung thử `DuAnMa-M1-0.1.0-ARM64-61a8e35a.apk`, Development Build IL2CPP ARM64, Unity 6000.3.30f1. SHA-256 của APK là `61a8e35abb8315d9c780ac6db01b5b89ab7959801a5b4171e343a7514e16c923`. Theo [PR #54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54), APK được build trên nền `e64a9b3` cùng thay đổi #50 trước khi tạo commit tích hợp `6145b6c`.

### LDPlayer 14

| Môi trường | Đồ họa | Kịch bản | Thời lượng | FPS trung bình |
|---|---|---|---:|---:|
| LDPlayer 14, 2210132C, Android 14, RAM khoảng 6 GB | OpenGL ES 3.1, Adreno 750 giả lập, 1600 × 900 | Di chuyển và va chạm | 16,07 giây | 28,01 |

Báo cáo đo bằng SurfaceFlinger ghi 451 khung hình, thời gian trung bình 35,70 ms, tối đa 200 ms và có lúc khựng. [Log gfxinfo](M1-evidence/gfxinfo-51.txt) ghi nhận ứng dụng, không chứa chuỗi thời gian SurfaceFlinger để tính lại FPS. Không dùng giả lập để đánh giá nhiệt độ điện thoại.

### Galaxy A23 · 29/12/2026

Yến đo trên Samsung Galaxy A23 (SM-A235F), Android 12, RAM hệ thống báo 5,45 GiB, Adreno 610, Vulkan 1.1, màn hình ngang 2408 × 1080. SHA-256 của APK trên máy khớp với bản nêu trên. Khi di chuyển và va chạm với đối thủ, Yến không thấy giật hay nóng máy.

| Lượt | FPS | Trung bình (ms) | p95 (ms) | Tối đa (ms) | Nhiệt độ pin (°C) |
|---|---:|---:|---:|---:|---|
| 1 | 29,92 | 33,42 | 44,46 | 77,83 | 34,0 → 33,0 |
| 2 | 29,93 | 33,41 | 44,36 | 45,14 | 33,0 → 32,3 |
| 3 | 29,93 | 33,41 | 44,42 | 45,10 | 32,3 → 31,6 |

Ba lượt liên tiếp, mỗi lượt 60 giây. Sau khi loại mốc lặp và mốc không hợp lệ của SurfaceFlinger, 5.385 khoảng khung hình trong 179,9312 giây cho kết quả **29,93 FPS**. Lượt đầu có một khoảng trên 50 ms. Nhiệt độ ghi trong bảng là nhiệt độ pin.

[Log gốc A23, CSV và chương trình tính lại](https://github.com/user-attachments/files/36968519/A23-M1-FPS.zip) · [Ảnh sau khi đo](https://github.com/phanyen06ym-ien/du-an-ma/pull/56#issuecomment-8186787511)

### Đề xuất cho mốc tiếp theo

Giữ Galaxy A23 làm máy tham chiếu. Kết quả M1 còn thấp hơn mục tiêu 30 FPS của M4. Đề xuất thử bản Release trên Android ARM64 từ 4 GB RAM, Android 11 trở lên. Mục tiêu trung bình ít nhất 30 FPS. Đo lại ba lượt 60 giây, lưu dữ liệu gốc, p95 và nhận xét về giật, nóng máy.
