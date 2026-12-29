# Sổ rủi ro M1 · 29/12/2026

Hậu theo dõi ở buổi điều phối hằng ngày. Người phụ trách cập nhật bằng chứng khi tín hiệu xuất hiện. Yến quyết định thay đổi phạm vi theo [quy trình](CHANGE-MANAGEMENT.md). Xem [phân công](RACI.md) và [lịch xử lý](GANTT.md).

## Cách đọc

Đây là đánh giá định tính đề xuất, chờ Hậu và nhóm xác nhận. Xác suất P từ 1 đến 5 lần lượt là hiếm, ít khả năng, có thể, nhiều khả năng, gần chắc chắn. Tác động I từ 1 đến 5 là chỉnh nhỏ, làm lại trong ngày, chậm một gói, chặn nhiều gói, không thể nghiệm thu. Điểm P × I dùng để xếp ưu tiên, không phải xác suất thống kê.

Từ 15 điểm báo Yến trong ngày. Từ 8–14 kiểm tra mỗi ngày đến khi có bằng chứng. Dưới 8 rà soát cuối Sprint. Nếu sự cố đã xảy ra, mở issue lỗi hoặc ghi trở ngại vào issue liên quan ngay, không chờ tính lại điểm.

| Mã · WBS | Sự kiện và hệ quả | P × I | Chủ trì | Dấu hiệu | Phòng ngừa | Nếu xảy ra và điều kiện đóng |
|---|---|---|---|---|---|---|
| R01 · 1.5.2 | Gộp scene làm rơi tham chiếu, không thể chơi lại | 2 × 5 = 10 | Yến | Thiếu Fighter hoặc HUD, TC10 sai | Một người tích hợp, chạy PrototypeSceneTests ở [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54) | Khoanh vùng diff, nối lại tham chiếu, kiểm tra trọn trận và chơi lại trên Android |
| R02 · 1.5.2 | APK riêng tư hoặc khác commit khiến nhóm thử sai bản | 4 × 5 = 20 | Yến | Người thử không tải được hoặc SHA-256 khác | Xác minh quyền từng người, ghi SHA-256, Version Code và commit | Dừng so sánh, cấp quyền theo quyết định của chủ tệp hoặc phát lại đúng bản, xác nhận từng máy |
| R03 · 1.5.3 | Dùng FPS giả lập để chọn sai cấu hình máy thật | 4 × 4 = 16 | Trung | [#56](https://github.com/phanyen06ym-ien/du-an-ma/pull/56) đo LDPlayer, chưa có đối chứng máy mục tiêu | Tách nhãn thiết bị, lặp lại cùng APK và thao tác | Ghi riêng hai tập số liệu, chốt máy và mục tiêu ở #53. M1 đo, M4 đánh giá ngưỡng |
| R04 · 1.5.1–4 | Hai PR cùng sửa TEST-REPORT làm mất kết quả | 3 × 3 = 9 | Hậu | [#55](https://github.com/phanyen06ym-ien/du-an-ma/pull/55) và #56 chạm cùng mục | Thống nhất thứ tự gộp và chủ biên | Cập nhật nhánh sau PR đầu, rà lại đủ số ca, số đo và liên kết |
| R05 · 1.5.5 | Thiếu ngày review trước 03/01 | 3 × 5 = 15 | Hậu | Cuối 30/12 chưa thống nhất APK hoặc lịch trực | Chốt lịch và người thay thế, xử lý R02 trước | Báo Yến, xếp lại việc, ghi quyết định hoãn có lý do nếu chưa đạt |
| R06 · 1.5.4 | Phản hồi thiếu người hoặc lệch thiết bị khiến kết luận thiếu cơ sở | 3 × 4 = 12 | Trung | [#57](https://github.com/phanyen06ym-ien/du-an-ma/pull/57) thiếu một trong ba người, máy hoặc bản | Mỗi người tự chơi một trận, trả lời cùng bộ câu hỏi | Thu bổ sung, ghi cả ý kiến khác nhau, tạo việc M2 nếu lực đẩy cần chỉnh |
| R07 · 1.4.5 | Trở lại ứng dụng làm trôi giờ hoặc chạy lệnh cũ | 2 × 4 = 8 | Yến | TC13 mất mạng, tự chạy hoặc có hai hộp thoại | Thử cả khóa máy và đổi ứng dụng khi kéo | Ghi thứ tự sự kiện, kiểm tra lại [cơ chế tạm dừng](../02-mobile-development/APP-LIFECYCLE.md) trên đúng bản |
| R08 · 6.1 | Nhầm bản Android với sản phẩm đủ chuẩn môn Triển khai | 4 × 5 = 20 | Yến | Thiếu web, API hoặc bằng chứng triển khai cloud | Đối chiếu [bảng INFO3004](../05-sprint-reports/Sprint-01/README.md) với giảng viên | Tách kế hoạch học phần, mở yêu cầu thay đổi nếu dùng chung dự án. Chỉ đóng khi rõ phạm vi và có bằng chứng tương ứng |

## Theo dõi sau xử lý

Mỗi lần rà soát lưu ngày, mã, P và I mới, người xác nhận, liên kết bằng chứng và lần kiểm tra tiếp theo trong issue nhãn `risk`. Chưa giảm điểm nếu mới có phương án. Ngày 30/12 ưu tiên quyền truy cập APK, phạm vi INFO3004 và lịch review. Ngày 31/12 đối chiếu kết quả thực tế trước khi báo cáo #53.

Luật rơi đã thống nhất ở [#23](https://github.com/phanyen06ym-ien/du-an-ma/issues/23). Nếu kỳ vọng giữa hai test khác nhau, đối chiếu [GAME-RULES](../02-mobile-development/GAME-RULES.md) trước khi sửa code. Sang M2, Hậu rà lại tải vật lý khi thêm ragdoll và sai lệch trạng thái nếu cân nhắc online.
