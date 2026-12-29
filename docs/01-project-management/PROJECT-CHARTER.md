# Điều lệ Dự án Ma

**Bản dự thảo để nhóm duyệt** · Android · Unity 6000.3.30f1 · 14/12/2026 đến 14/03/2027. Hạn nộp theo [lịch nhóm](GANTT.md) là trước 18/03/2027. Hạn và quy cách nộp riêng từng môn cần đối chiếu với giảng viên.

## Mục đích và cách đánh giá

Nhóm Yến, Hậu và Tiến Trung phát triển game đối kháng vật lý 3D. Câu hỏi của M1 là người chơi có muốn chơi lại sau khi dùng joystick để đẩy đối thủ khỏi sân hay không. Theo [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52), cần ít nhất một người chơi trọn một trận trên điện thoại và ghi cảm nhận. Ghi riêng phản hồi giả lập. Nếu lực đẩy khiến trận kết thúc quá nhanh, ghi tình huống, đề xuất điều chỉnh và quyết định có cần thử lại.

Bản phát hành đầu tiên cho phép một người chơi đấu với máy trên Android. Nhóm bàn giao APK đã ký, hướng dẫn cài đặt, mã nguồn có tag, kết quả kiểm thử và các giới hạn đã biết. Xem [phạm vi](PROJECT-SCOPE.md) và [các mốc](MILESTONES.md).

### Tiêu chí thành công

Chương I và VIII môn Quản lý dự án xét ba tiêu chí là đúng hạn, trong ngân sách và đúng yêu cầu.

| Tiêu chí | Cách đo | Nguồn |
|---|---|---|
| Đúng hạn | M5 xong ngày 14/03/2027, muộn nhất 18/03/2027 | [Gantt](GANTT.md) |
| Trong ngân sách | Giờ công thực tế so với 360 giờ, tiền thực chi ghi riêng | [Dự toán](COST-PLAN.md) |
| Đúng yêu cầu | Qua điều kiện từng mốc, ca kiểm thử có minh chứng | [Mốc](MILESTONES.md), [ca kiểm thử](../04-testing/TEST-CASES.md) |

## Ai chịu trách nhiệm

| Bên liên quan | Trách nhiệm và quyết định |
|---|---|
| Yến, Product Owner | Sắp xếp backlog, duyệt phạm vi và ghi quyết định phát hành sau khi xem minh chứng |
| Hậu | Điều phối trao đổi, đối chiếu tiến độ và báo sớm rủi ro |
| Tiến Trung | Tổng hợp kiểm thử luật trận, hiệu năng và phản hồi M1 |
| Cả nhóm | Phát triển, review chéo và đối chiếu phiên bản khi so sánh phản hồi |
| Giảng viên từng môn | Xác nhận yêu cầu học phần, nền tảng và hình thức đánh giá |

Dự án chưa xác định người bảo trợ. Đây là mục cần có trong điều lệ, nhóm hỏi giảng viên ai giữ vai trò này. Yến và Hậu chia nhau công việc của quản lý dự án. Yến giữ phạm vi và quyết định, Hậu giữ lịch, điều phối và rủi ro.

## Giới hạn và quyết định còn mở

- [Dự toán](COST-PLAN.md) giả định 360 giờ công, tương đương 18 triệu đồng quy đổi trước dự phòng. Ghi riêng chi phí thực chi và xin ý kiến nhóm trước khi dùng dịch vụ trả phí.
- Máy mục tiêu là Galaxy A23, trung bình ít nhất 30 FPS ở M4, Yến chốt ngày 29/12/2026. Máy này đã thử trong [PR #54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54).
- Xác nhận Unity/C# có đáp ứng bài tập lớn PROG3002 và cần trình diễn hệ thống nào cho INFO3004. Ghi quyết định online trước M3.
- Mỗi thay đổi ảnh hưởng phạm vi, lịch hoặc chi phí đi qua [quy trình thay đổi](CHANGE-MANAGEMENT.md). Lưu ngày, người duyệt và liên kết quyết định trên issue liên quan.
