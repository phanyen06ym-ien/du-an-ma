# Sổ rủi ro M1 · 29/12/2026

Hậu theo dõi ở buổi điều phối hằng ngày. Người phụ trách cập nhật bằng chứng khi tín hiệu xuất hiện. Yến quyết định thay đổi phạm vi theo [quy trình](CHANGE-MANAGEMENT.md). Xem [phân công](RACI.md) và [lịch xử lý](GANTT.md).

## Cách đọc

Đây là đánh giá định tính đề xuất, chờ Hậu và nhóm xác nhận. Xác suất P từ 1 đến 5 lần lượt là hiếm, ít khả năng, có thể, nhiều khả năng, gần chắc chắn. Tác động I từ 1 đến 5 là chỉnh nhỏ, làm lại trong ngày, chậm một gói, chặn nhiều gói, không thể nghiệm thu. Điểm P × I dùng để xếp ưu tiên, không phải xác suất thống kê.

Từ 15 điểm báo Yến trong ngày. Từ 8–14 kiểm tra mỗi ngày đến khi có bằng chứng. Dưới 8 rà soát cuối Sprint. Nếu sự cố đã xảy ra, mở issue lỗi hoặc ghi trở ngại vào issue liên quan ngay, không chờ tính lại điểm.

| Mã · WBS | Sự kiện và hệ quả | P × I | Chủ trì | Dấu hiệu | Phòng ngừa | Nếu xảy ra và điều kiện đóng |
|---|---|---|---|---|---|---|
| R01 · 1.5.2 | Gộp scene làm rơi tham chiếu, không thể chơi lại | 2 × 5 = 10 | Yến | Thiếu Fighter hoặc HUD, TC10 sai | Một người tích hợp, chạy PrototypeSceneTests ở [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54) | Khoanh vùng diff, nối lại tham chiếu, kiểm tra trọn trận và chơi lại trên Android |
| R02 · 1.5.2 | APK riêng tư hoặc khác commit khiến nhóm thử sai bản | 4 × 5 = 20 | Yến | Người thử không tải được hoặc SHA-256 khác | Xác minh quyền từng người, ghi SHA-256, Version Code và commit | Dừng so sánh, cấp quyền theo quyết định của chủ tệp hoặc phát lại đúng bản, xác nhận từng máy |
| R03 · 1.5.3 | Dùng FPS giả lập để chọn sai cấu hình máy thật | 4 × 4 = 16 | Trung | [#56](https://github.com/phanyen06ym-ien/du-an-ma/pull/56) ghi LDPlayer và Galaxy A23, cần giữ riêng hai kết quả | Tách nhãn thiết bị, lặp lại cùng APK và thao tác | Ghi riêng hai tập số liệu, chốt máy và mục tiêu ở #53. M1 đo, M4 đánh giá ngưỡng |
| R04 · 1.5.1–4 | Hai PR cùng sửa TEST-REPORT làm mất kết quả | 3 × 3 = 9 | Hậu | [#55](https://github.com/phanyen06ym-ien/du-an-ma/pull/55) và #56 chạm cùng mục | Thống nhất thứ tự gộp và chủ biên | Cập nhật nhánh sau PR đầu, rà lại đủ số ca, số đo và liên kết |
| R05 · 1.5.5 | Thiếu ngày review trước 03/01 | 3 × 5 = 15 | Hậu | Cuối 30/12 chưa thống nhất APK hoặc lịch trực | Chốt lịch và người thay thế, xử lý R02 trước | Báo Yến, xếp lại việc, ghi quyết định hoãn có lý do nếu chưa đạt |
| R06 · 1.5.4 | Khái quát trải nghiệm của một người cho cả nhóm | 3 × 4 = 12 | Trung | [#57](https://github.com/phanyen06ym-ien/du-an-ma/pull/57) có một người chơi trên máy thật | Ghi riêng kết quả theo môi trường | Trước khi đổi lực đẩy, thử so sánh hai mức trên cùng máy và ghi phản hồi |
| R07 · 1.4.5 | Trở lại ứng dụng làm trôi giờ hoặc chạy lệnh cũ | 2 × 4 = 8 | Yến | TC13 mất mạng, tự chạy hoặc có hai hộp thoại | Thử cả khóa máy và đổi ứng dụng khi kéo | Ghi thứ tự sự kiện, kiểm tra lại [cơ chế tạm dừng](../02-mobile-development/APP-LIFECYCLE.md) trên đúng bản |
| R08 · 6.1 | Nhầm bản Android với sản phẩm đủ chuẩn môn Triển khai | 4 × 5 = 20 | Yến | Thiếu web, API hoặc bằng chứng triển khai cloud | Đối chiếu [bảng INFO3004](../05-sprint-reports/Sprint-01/README.md) với giảng viên | Tách kế hoạch học phần, mở yêu cầu thay đổi nếu dùng chung dự án. Chỉ đóng khi rõ phạm vi và có bằng chứng tương ứng |
| R09 · 6.1 | Không ghi giờ công nên không biết dự án vượt hay dưới dự toán | 4 × 3 = 12 | Hậu | Hết Sprint 02 chưa có bảng giờ thực tế | Mỗi người ghi giờ theo mã WBS khi đóng issue | Ghi từ Sprint 3, không ước ngược số giờ M1. Đóng khi có đủ giờ của một Sprint và tính được chỉ số ở [dự toán](COST-PLAN.md) |

## Chiến lược ứng phó đề xuất

Theo chương VI môn Quản lý dự án, mỗi rủi ro chọn một trong bốn hướng là tránh, giảm nhẹ, chuyển giao hoặc chấp nhận. Rủi ro từ 15 điểm cần thêm phương án rút lui. Hậu và nhóm xác nhận bảng này.

| Mã | Nhóm rủi ro | Chiến lược | Phương án rút lui |
|---|---|---|---|
| R01 | Chất lượng | Giảm nhẹ | Không bắt buộc |
| R02 | Chất lượng | Giảm nhẹ | Dựng APK mới từ commit ứng viên, ghi mã băm mới và thử lại phần bị ảnh hưởng |
| R03 | Yêu cầu | Tránh, không dùng số giả lập để chốt mục tiêu | Lùi việc chốt ngưỡng FPS, chỉ công bố số đo của A23 |
| R04 | Chất lượng | Giảm nhẹ | Không bắt buộc |
| R05 | Tiến độ | Giảm nhẹ | Ghi M1 chưa đạt, nêu phần thiếu và ngày kiểm tra lại, không gắn tag |
| R06 | Yêu cầu | Chấp nhận ở M1, thu thêm phản hồi ở M2 | Không bắt buộc |
| R07 | Chất lượng | Giảm nhẹ | Không bắt buộc |
| R08 | Yêu cầu | Tránh, hỏi giảng viên trước khi làm thêm | Tách sản phẩm INFO3004 thành kế hoạch riêng, không ghép vào game |
| R09 | Chi phí | Giảm nhẹ | Không bắt buộc |

Sau khi xử lý, chấm lại P và I. Nếu điểm vẫn từ 15 thì chọn cách khác và lặp lại. Rà toàn bộ sổ ở đầu và cuối mỗi mốc, khi đổi yêu cầu, đổi người hoặc gặp lỗi kỹ thuật lớn. Việc giảm rủi ro cần nhiều công phải có issue và mã WBS.

## Theo dõi sau xử lý

Ngày 29/12, [báo cáo kiểm thử](../04-testing/TEST-REPORT.md) đã có cả kết quả luật trận và đo FPS. R04 không làm mất dữ liệu sau khi gộp. R03 đã có số đo máy thật, R06 vẫn giới hạn ở một người chơi trên điện thoại. Giữ điểm đánh giá ban đầu cho tới khi chủ trì xác nhận lại. R02 cần đối chiếu bản dựng trước commit với mã nguồn ứng viên.

Mỗi lần rà soát lưu ngày, mã, P và I mới, người xác nhận, liên kết bằng chứng và lần kiểm tra tiếp theo trong issue nhãn `risk`. Chưa giảm điểm nếu mới có phương án. Ngày 30/12 ưu tiên quyền truy cập APK, phạm vi INFO3004 và lịch review. Ngày 31/12 đối chiếu kết quả thực tế trước khi báo cáo #53.

Luật rơi đã thống nhất ở [#23](https://github.com/phanyen06ym-ien/du-an-ma/issues/23). Nếu kỳ vọng giữa hai test khác nhau, đối chiếu [GAME-RULES](../02-mobile-development/GAME-RULES.md) trước khi sửa code. Sang M2, Hậu rà lại tải vật lý khi thêm ragdoll và sai lệch trạng thái nếu cân nhắc online.

## Theo dõi M2 · #67

Đề xuất rà vào cuối mỗi tuần và ngay khi xuất hiện dấu hiệu dưới đây. Người theo dõi ghi mã build, bằng chứng và kết quả thử lại.

| Mã | Dấu hiệu | Ảnh hưởng | Theo dõi | Phòng ngừa và xử lý |
|---|---|---|---|---|
| M2-01 | Hai nhân vật rung hoặc FPS trung bình dưới 30 trên A23 | Khó điều khiển | Hậu | So cùng scene từ tuần đầu, giảm số khớp hoặc dùng thân đơn |
| M2-02 | HP bằng 0 và KillZone cùng trừ mạng | Sai kết quả | Yến | Dùng một cổng xử lý mất mạng, chặn phát hành đến khi ca hồi quy đạt |
| M2-03 | Máy tự lao khỏi mép trên sân trống | Không thử được trận đầy đủ | Hậu | Thử bốn cạnh, ưu tiên hướng về tâm rồi kiểm tra lại |
| M2-04 | Giữ joystick làm mất lần chạm nút đấm | Không thể vừa đi vừa đánh | Trung | Tách mã ngón tay, kiểm tra cả hai thứ tự chạm trên A23 |
| M2-05 | Prefab chưa có ngày 12/01 | Chậm tích hợp | Yến | Thử luật bằng khối M1, chạy lại với prefab thật trước nghiệm thu |
