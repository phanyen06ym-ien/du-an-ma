# Phân công M1 · 29/12/2026

Yến quản lý phạm vi và quyết định nghiệm thu. Hậu điều phối công việc hằng ngày, theo dõi tiến độ và rủi ro. Tiến Trung phụ trách đo lường và tổng hợp kiểm thử. Cả ba cùng lập trình và review chéo theo [quy trình nhóm](../../CONTRIBUTING.md).

**R** thực hiện, **A** chịu trách nhiệm cuối cho đầu ra, **C** được hỏi trước quyết định, **I** nhận kết quả. A/R kiêm hai vai trò. Mỗi hàng có một A và ít nhất một R. Người nhận issue theo [WBS](WBS.md) là đầu mối. Các vai trò hỗ trợ và trách nhiệm đề xuất cần nhóm xác nhận, đặc biệt phần điều phối của Hậu.

| WBS | Đầu ra | Yến | Hậu | Trung |
|---|---|---|---|---|
| 1.1.1 | [Sàn đấu #12](https://github.com/phanyen06ym-ien/du-an-ma/issues/12) | C | I | A/R |
| 1.1.2 | [Sân chính #11](https://github.com/phanyen06ym-ien/du-an-ma/issues/11) | C | A/R | C |
| 1.2.1 | [Nhân vật và joystick #9](https://github.com/phanyen06ym-ien/du-an-ma/issues/9) | A/R | C | I |
| 1.2.2 | [Hủy lệnh cũ #42](https://github.com/phanyen06ym-ien/du-an-ma/issues/42) | A/R | I | C |
| 1.3.1 | [Camera #33](https://github.com/phanyen06ym-ien/du-an-ma/issues/33) | C | C | A/R |
| 1.3.2 | [Lực đẩy #34](https://github.com/phanyen06ym-ien/du-an-ma/issues/34) | A/R | C | C |
| 1.4.1 | [Mạng và hồi sinh #35](https://github.com/phanyen06ym-ien/du-an-ma/issues/35) | C | A/R | C |
| 1.4.2 | [Đồng hồ #37](https://github.com/phanyen06ym-ien/du-an-ma/issues/37) | A/R | I | C |
| 1.4.3 | [Kết quả #38](https://github.com/phanyen06ym-ien/du-an-ma/issues/38) | A/R | C | C |
| 1.4.4 | [HUD và chơi lại #44](https://github.com/phanyen06ym-ien/du-an-ma/issues/44) | A/R | C | C |
| 1.4.5 | [Tạm dừng #45](https://github.com/phanyen06ym-ien/du-an-ma/issues/45) | A/R | C | C |
| 1.5.1 | [Kiểm thử luật #49](https://github.com/phanyen06ym-ien/du-an-ma/issues/49) | A | C | R |
| 1.5.2 | [APK M1 #50](https://github.com/phanyen06ym-ien/du-an-ma/issues/50) | A/R | C | C |
| 1.5.3 | [Hiệu năng #51](https://github.com/phanyen06ym-ien/du-an-ma/issues/51) | A | C | R |
| 1.5.4 | [Chơi thử #52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52) | A/R | C | R |
| 1.5.5 | [Nghiệm thu #53](https://github.com/phanyen06ym-ien/du-an-ma/issues/53) | A/R | C | C |

### Điều phối và bàn giao

| Công việc xuyên suốt | Yến | Hậu | Trung | Dấu hiệu hoàn thành |
|---|---|---|---|---|
| Phạm vi và ưu tiên | A/R | C | C | Mọi thay đổi có quyết định và mã WBS |
| Cập nhật tiến độ | A | R | I | [Lịch](GANTT.md) ghi lệch, nguyên nhân đã xác nhận và hành động |
| Quản lý rủi ro | C | A/R | C | [Sổ rủi ro](RISK-REGISTER.md) có người xử lý từng dòng |
| Tổng kết Sprint | A | R | C | [Báo cáo](../05-sprint-reports/Sprint-01/README.md) phân biệt số liệu và nhận xét |
| Đối chiếu bản cài, mã nguồn và kết quả | A/R | C | R | Yến cấp quyền bản thử, Trung ghi đúng tệp và máy trong báo cáo |

- Theo [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52), Yến chơi ít nhất một trận trên Galaxy A23, Trung tổng hợp và bổ sung nhận xét giả lập. Hậu tham vấn khi nhóm đánh giá lực đẩy.
- Trước review, tác giả gửi PR và cách kiểm tra cho hai người còn lại theo [CODEOWNERS](../../.github/CODEOWNERS). Người khác tác giả kiểm tra và phê duyệt. A/R không cho phép tự duyệt PR.
- Nếu thiếu bằng chứng, Trung ghi phần chưa đo, Hậu cập nhật ảnh hưởng đến lịch, Yến quyết định kiểm tra lại hoặc mở yêu cầu thay đổi. Chỉ Yến chốt #53 sau khi tham vấn hai thành viên.

### Kiểm tra tải công việc

Đếm trên 16 gói M1 trong bảng đầu.

| Thành viên | Số gói giữ A | Số gói giữ R |
|---|---:|---:|
| Yến | 12 | 10 |
| Hậu | 2 | 2 |
| Trung | 2 | 5 |

Yến giữ A ở 12/16 gói và còn quyết định nghiệm thu. Đây là số gói, chưa phải số giờ, nên chưa đủ để kết luận quá tải. Tuy vậy một người vắng có thể chặn nhiều gói. Đề xuất ở Sprint 3 chuyển bớt A của gói kỹ thuật cho người trực tiếp làm. Yến giữ A cho phạm vi và nghiệm thu.

### Ma trận kỹ năng cho M2

Chương V môn Quản lý dự án dùng ma trận này để giao đúng người và lập kế hoạch học. Mỗi người tự điền mức 0 chưa biết, 1 cần hỗ trợ, 2 tự làm được, 3 hướng dẫn được người khác.

| Kỹ năng | Gói cần dùng | Yến | Hậu | Trung |
|---|---|---|---|---|
| Dựng model Blender | 2.1 | — | — | — |
| Hoạt ảnh trong Unity | 2.1 | — | — | — |
| Vật lý và ragdoll | 2.2 | — | — | — |
| Lập trình luật trận C# | 2.3 | — | — | — |
| Hành vi máy đối thủ | 2.4 | — | — | — |
| Âm thanh | 2.5 | — | — | — |
| Giao diện Unity UI | 2.6 | — | — | — |
| Kiểm thử trên Android | 2.7 | — | — | — |

Gói nào không ai đạt mức 2 thì thêm việc học hoặc thử nghiệm trước khi cam kết ngày. Khi lập lịch, mỗi người ghi ngày bận để tránh giao trùng.

## M2 · #67

Yến nhận toàn bộ nhóm A. Vai trò các gói còn lại là đề xuất cho Sprint Planning, chưa giao issue.

| WBS | Đầu ra | Yến | Hậu | Trung |
|---|---|---|---|---|
| 2.0 | #63 WBS, #67 lịch và rủi ro | A/R | C | C |
| 2.0 | #64 luật, #65 UML, #66 vật lý | A/R | C | C |
| 2.1 | Nhân vật và sân | A/R | C | R |
| 2.2 | Thử nghiệm vật lý | C | A/R | R |
| 2.3 | HP và chiến đấu | A/R | R | C |
| 2.4 | Đối thủ máy | C | A/R | I |
| 2.5 | Âm thanh | I | C | A/R |
| 2.6 | HUD và điều khiển | A/R | I | C |
| 2.7 | Kiểm thử và đo máy | C | R | A/R |
| 2.7 | APK, quyết định M3 và nghiệm thu | A/R | C | C |
