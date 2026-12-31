# Đo hiệu năng Android

## Số liệu nền M1

**Mục đích** · Lấy số liệu nền cho NFR01. M1 cần đo. Mục tiêu M4 là trung bình ít nhất 30 FPS trên Galaxy A23.

| Môi trường | Mẫu | FPS | Cách sử dụng |
|---|---|---:|---|
| Galaxy A23, Android 12, Vulkan 1.1, 2408 × 1080 | 3 lượt × 60 giây, di chuyển và va chạm | 29,93 | Số đo tham chiếu máy thật |
| LDPlayer 14, Android 14, OpenGL ES 3.1, 1600 × 900 | 16,07 giây | 28,01 | Tham khảo riêng. Log gfxinfo không đủ để tính lại chuỗi thời gian |

Ở A23, 5.385 khoảng khung hình hợp lệ chia cho 179,9312 giây cho khoảng 29,93 FPS. Không làm tròn lên để kết luận đạt 30 FPS. p95 từng lượt từ 44,36 đến 44,46 ms. Lượt đầu có một khoảng 77,83 ms. Nhiệt độ pin từ 34,0 xuống 31,6 °C trong đợt đo. Các số này chưa đánh giá tải kéo dài.

Bản M1 chưa đặt `Application.targetFrameRate`. Giữ nguyên kết quả M1 để tham chiếu, không dùng số đo này để kết luận về cấu hình M2.

## M2 · Giới hạn thử nghiệm và ngưỡng đánh giá

Trên bản Android thử nghiệm, đặt `Application.targetFrameRate = 60` trước khi đo. Ghi giá trị cấu hình, tần số quét thực tế của màn hình và FPS đo được riêng biệt. Kiểm tra [cách Unity áp dụng giới hạn khung hình](https://docs.unity3d.com/6000.1/Documentation/ScriptReference/Application-targetFrameRate.html) khi tốc độ thực tế thấp hơn dự kiến.

| FPS trung bình mỗi lượt trên Galaxy A23 | Đánh giá |
|---|---|
| Dưới 30 | Chưa đạt. Không làm tròn 29,93 lên 30 |
| Từ 30 đến dưới 45 | Đạt tối thiểu, tiếp tục tối ưu |
| Từ 45 trở lên | Đạt mục tiêu tối ưu |

**60 FPS là giới hạn cài đặt khi thử**, không bắt buộc máy duy trì 60 FPS. Giữ cùng giới hạn khi so sánh các cấu hình. Nếu số đo vượt giới hạn, kiểm tra lại cấu hình và cách lấy mẫu trước khi kết luận. Đánh giá ba lượt riêng để phát hiện lượt chậm, báo cáo thêm trung bình chung theo tổng số khoảng khung hình chia tổng thời gian. Mốc nghiệm thu NFR01 vẫn ở M4.

## Quy trình lặp lại

1. Ghi SHA-256 của APK vào [báo cáo](TEST-REPORT.md). Chỉ đối chiếu với #51 khi đo lại đúng bản M1. Ghi loại build, Unity, cấu hình đồ họa, độ phân giải, RAM và trạng thái máy trước khi đo.
2. Đợi máy ổn định, chạy cùng tình huống di chuyển và va chạm ba lượt liên tiếp, mỗi lượt 60 giây. Lưu dữ liệu SurfaceFlinger, nhiệt độ pin đầu và cuối, nhận xét về khựng hình.
3. Loại mốc lặp hoặc không hợp lệ. Tính FPS bằng tổng số khoảng hợp lệ chia tổng thời lượng tương ứng. Ghi p95 và giá trị lớn nhất theo lượt. Lưu log gốc, CSV và phiên bản chương trình tính.
4. Khi thử bản Release, ghi riêng kết quả và chỉ so sánh khi đã kiểm soát thiết bị, cấu hình và thao tác. Máy tham chiếu là Galaxy A23.

[Bảng theo lượt và liên kết dữ liệu gốc](TEST-REPORT.md) · [PR #56](https://github.com/phanyen06ym-ien/du-an-ma/pull/56).
