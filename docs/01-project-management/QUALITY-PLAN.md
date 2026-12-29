# Kế hoạch chất lượng

Chất lượng là mức đáp ứng [yêu cầu đã thống nhất](../02-mobile-development/SRS.md). Chương VII môn Quản lý dự án chia thành ba việc.

| Việc | Nhóm làm gì | Ai | Minh chứng |
|---|---|---|---|
| Lập kế hoạch | Chốt tiêu chí chấp nhận trước khi nhận issue | Yến | Tiêu chí trong issue |
| Đảm bảo | Review chéo, kiểm tra quy cách PR, rà quy trình cuối Sprint | Người review, Hậu | Approve, kết quả kiểm tra PR |
| Kiểm soát | Chạy test, thử trên máy, đo FPS, quyết định nhận hay làm lại | Trung, Yến | [Báo cáo kiểm thử](../04-testing/TEST-REPORT.md) |

Robot trên PR chỉ kiểm tra tiêu đề, tên nhánh, nhánh đích và liên kết issue. Kết quả xanh không chứng minh game chạy đúng.

## Tiêu chuẩn cần đạt

| Tiêu chuẩn | Mức | Tình trạng |
|---|---|---|
| Test tự động | Không có ca trượt trước khi gộp | 95/95 trên `4b23ae4`, xem [chi tiết](../04-testing/UNIT-TEST.md) |
| Ca thủ công của mốc | Có kết quả riêng cho từng ca, hoặc quyết định hoãn | M1 còn thiếu, xem [TC01–TC13](../04-testing/TEST-CASES.md) |
| FPS | Đề xuất trung bình từ 30 trên máy mục tiêu, đạt ở M4 | A23 đo 29,93 ở M1. Chưa chốt mục tiêu |
| Độ ổn định | Đề xuất 10 trận liên tiếp không thoát game, đạt ở M4 | Chưa đo |

## Khi không đạt

1. Mở issue `bug`, ghi bước tái hiện, kỳ vọng và thực tế.
2. Tìm nguyên nhân gốc trước khi sửa. Lỗi khó thì xét lần lượt mã nguồn, scene và prefab, cấu hình build, thiết bị, thao tác thử.
3. Sửa, chạy lại ca lỗi và các ca liên quan.
4. Từ M2, cuối Sprint đếm lỗi theo nhóm nguyên nhân. Ưu tiên nhóm chiếm nhiều lỗi nhất (nguyên tắc Pareto).

Yến ký nhận kết quả cuối cùng của mỗi mốc tại biên bản mốc.
