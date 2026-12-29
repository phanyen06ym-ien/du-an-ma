# Kế hoạch thực hiện 12 tuần

Nhóm làm việc từ 14/12/2026, nghỉ Tết 01–07/02/2027, dự kiến xong 14/03 để còn 4 ngày trước hạn 18/03. [Gantt](GANTT.md) quản lý ngày và phụ thuộc, [WBS](WBS.md) quản lý sản phẩm bàn giao, [RACI](RACI.md) phân công trách nhiệm.

## Nhịp làm việc

| Thời điểm | Công việc | Minh chứng |
|---|---|---|
| Lập kế hoạch Sprint | Yến sắp thứ tự backlog. Cả nhóm chọn gói có đầu ra kiểm tra được, tối đa hai người nhận mỗi issue | Mã WBS, tiêu chí, người nhận, phụ thuộc, mốc |
| Hằng ngày | Hậu điều phối 15 phút trên Zalo. Mỗi người báo kết quả, việc kế tiếp và trở ngại | Cập nhật thẻ GitHub Project, ghi quyết định quan trọng vào issue |
| Trước khi gộp | Tạo nhánh riêng, mở PR tới develop, ghi cách kiểm tra và nhờ thành viên khác review | PR, kết quả test, ảnh hoặc video nếu liên quan |
| Cuối Sprint | Demo, so kế hoạch với thực tế, ghi việc chuyển tiếp và một cải tiến có người phụ trách | Báo cáo Sprint, ví dụ [Sprint 01](../05-sprint-reports/Sprint-01/README.md) |
| Qua mốc | Đối chiếu đầu ra với [điều kiện nghiệm thu](MILESTONES.md). Yến ghi đạt hoặc chưa đạt | Biên bản, bản build và tag khi đạt |

## Từ bản tích hợp đến nghiệm thu M1

Ngày 29/12/2026, các PR #54–57 đã gộp. Yến thử trên Galaxy A23, Trung tổng hợp kết quả luật trận, hiệu năng và ý kiến chơi thử. [Báo cáo kiểm thử](../04-testing/TEST-REPORT.md) giữ cả phần luật trận lẫn số đo FPS. Theo [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52), một người chơi trên điện thoại đã đủ cho bước thu phản hồi. Ở #53, Yến đối chiếu bản cài với mã nguồn, quyết định cách xử lý các ca thiếu bằng chứng và phản hồi về lực đẩy.

## Theo dõi và xử lý chậm

- Ghi ngày mở issue, ngày mở PR và ngày gộp riêng. Thời gian review khác giờ công. Mỗi thành viên ghi giờ thực tế theo gói để so với [dự toán](COST-PLAN.md).
- Hậu rà [rủi ro](RISK-REGISTER.md) và công việc bị chặn mỗi ngày. Khi cùng người nhận nhiều việc, lập thêm phương án tuần tự trước khi hứa ngày giao.
- Nếu dự báo trễ, Yến đưa phương án giảm phạm vi ra nhóm duyệt. Giữ các bước kiểm thử và ghi rõ việc hoãn. Không tự đổi hạn nộp.
- Tuân thủ [quy trình Git](../../CONTRIBUTING.md). Nếu bản build thay đổi sau khi thử, xác định các ca chịu ảnh hưởng và chạy lại trước khi ký nhận.

## Các bên liên quan

Mức ảnh hưởng và quan tâm là đánh giá đề xuất, nhóm xác nhận.

| Bên | Ảnh hưởng | Quan tâm | Cách làm việc |
|---|---|---|---|
| Giảng viên các môn | Cao | Chưa rõ | Gửi câu hỏi về yêu cầu và công nghệ trước M2, lưu câu trả lời vào issue `decision` |
| Ba thành viên | Cao | Cao | Họp 15 phút hằng ngày trên Zalo, review chéo |
| Người chơi thử | Thấp | Cao | Ghi phản hồi theo thiết bị và phiên bản |

## Kết thúc mốc và rút kinh nghiệm

Cuối mỗi mốc họp một buổi ngắn. Phân tích cách làm việc, không đánh giá cá nhân.

1. Trước buổi họp, Hậu gom số gói xong, ngày lệch, giờ công, số thay đổi yêu cầu và lỗi.
2. Mỗi người nêu một việc nên giữ, một việc nên đổi.
3. Chọn tối đa hai cải tiến, giao người và hạn, ghi vào báo cáo Sprint cuối của mốc.

Khi kết thúc M5, bàn giao APK, mã nguồn, hướng dẫn cài và hướng dẫn chơi. Đối chiếu lại ba tiêu chí thành công trong [điều lệ](PROJECT-CHARTER.md).
