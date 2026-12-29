# Đo hiệu năng Android · M1

**Mục đích** · Lấy số liệu nền cho NFR01. M1 cần đo. Mức trung bình ít nhất 30 FPS là mục tiêu đề xuất cho M4.

| Môi trường | Mẫu | FPS | Cách sử dụng |
|---|---|---:|---|
| Galaxy A23, Android 12, Vulkan 1.1, 2408 × 1080 | 3 lượt × 60 giây, di chuyển và va chạm | 29,93 | Số đo tham chiếu máy thật |
| LDPlayer 14, Android 14, OpenGL ES 3.1, 1600 × 900 | 16,07 giây | 28,01 | Tham khảo riêng. Log gfxinfo không đủ để tính lại chuỗi thời gian |

Ở A23, 5.385 khoảng khung hình hợp lệ chia cho 179,9312 giây cho khoảng 29,93 FPS. Không làm tròn lên để kết luận đạt 30 FPS. p95 từng lượt từ 44,36 đến 44,46 ms. Lượt đầu có một khoảng 77,83 ms. Nhiệt độ pin từ 34,0 xuống 31,6 °C trong đợt đo. Các số này chưa đánh giá tải kéo dài.

## Quy trình lặp lại

1. Đối chiếu SHA-256 của APK với [báo cáo #51](TEST-REPORT.md). Ghi loại build, Unity, cấu hình đồ họa, độ phân giải, RAM và trạng thái máy trước khi đo.
2. Đợi máy ổn định, chạy cùng tình huống di chuyển và va chạm ba lượt liên tiếp, mỗi lượt 60 giây. Lưu dữ liệu SurfaceFlinger, nhiệt độ pin đầu và cuối, nhận xét về khựng hình.
3. Loại mốc lặp hoặc không hợp lệ. Tính FPS bằng tổng số khoảng hợp lệ chia tổng thời lượng tương ứng. Ghi p95 và giá trị lớn nhất theo lượt. Lưu log gốc, CSV và phiên bản chương trình tính.
4. Khi thử bản Release, ghi riêng kết quả và chỉ so sánh khi đã kiểm soát thiết bị, cấu hình và thao tác. Đề xuất Yến chốt máy tham chiếu và mục tiêu ở #53.

[Bảng theo lượt và liên kết dữ liệu gốc](TEST-REPORT.md) · [PR #56](https://github.com/phanyen06ym-ien/du-an-ma/pull/56).
