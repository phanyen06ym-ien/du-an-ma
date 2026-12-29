# Sprint 01 · Sân, joystick và camera

**14–27/12/2026 · M1 Prototype · chốt 23:59 ngày 27/12, UTC+7.** Báo cáo lập lại ngày 29/12 theo lịch sử GitHub. Nhóm gộp được 5 trong 6 gói dự kiến và hoàn thành sớm 3 gói Sprint 02. Mục tiêu camera chuyển tiếp. Chưa nghiệm thu M1.

## Mục tiêu và tổ chức

Người chơi điều khiển khối trên sân bằng joystick, camera bám theo và nhìn thấy mép sân. [Lịch cơ sở](../../01-project-management/GANTT.md) còn dành Sprint này cho việc bỏ lệnh cũ và đồng hồ. Yến quản lý phạm vi và tích hợp, Hậu điều phối và làm scene, Trung làm sàn và camera. Xem [RACI](../../01-project-management/RACI.md).

## Kế hoạch và kết quả

Ngày hoàn tất lấy theo merge vào develop. Một gói chỉ tính một lần. Phân loại theo [WBS](../../01-project-management/WBS.md), không cộng PR hạ tầng vào số gói sản phẩm.

| WBS | Bàn giao | Issue | PR | Ngày gộp | So với kế hoạch |
|---|---|---|---|---|---|
| 1.1.1 | Sàn đấu | [#12](https://github.com/phanyen06ym-ien/du-an-ma/issues/12) | [#17](https://github.com/phanyen06ym-ien/du-an-ma/pull/17) | 22/12 | Trong Sprint |
| 1.2.1 | Nhân vật và joystick | [#9](https://github.com/phanyen06ym-ien/du-an-ma/issues/9) | [#22](https://github.com/phanyen06ym-ien/du-an-ma/pull/22) | 23/12 | Trong Sprint |
| 1.1.2 | Sân chính | [#11](https://github.com/phanyen06ym-ien/du-an-ma/issues/11) | [#16](https://github.com/phanyen06ym-ien/du-an-ma/pull/16) | 24/12 | Trong Sprint |
| 1.3.2 | Lực đẩy | [#34](https://github.com/phanyen06ym-ien/du-an-ma/issues/34) | [#36](https://github.com/phanyen06ym-ien/du-an-ma/pull/36) | 24/12 | Làm sớm |
| 1.4.2 | Đồng hồ | [#37](https://github.com/phanyen06ym-ien/du-an-ma/issues/37) | [#39](https://github.com/phanyen06ym-ien/du-an-ma/pull/39) | 25/12 | Trong Sprint |
| 1.2.2 | Hủy lệnh cũ | [#42](https://github.com/phanyen06ym-ien/du-an-ma/issues/42) | [#43](https://github.com/phanyen06ym-ien/du-an-ma/pull/43) | 26/12 | Trong Sprint |
| 1.4.1 | Mạng và hồi sinh | [#35](https://github.com/phanyen06ym-ien/du-an-ma/issues/35) | [#40](https://github.com/phanyen06ym-ien/du-an-ma/pull/40) | 26/12 | Làm sớm |
| 1.4.3 | Kết quả | [#38](https://github.com/phanyen06ym-ien/du-an-ma/issues/38) | [#41](https://github.com/phanyen06ym-ien/du-an-ma/pull/41) | 26/12 | Làm sớm |
| 1.3.1 | Camera | [#33](https://github.com/phanyen06ym-ien/du-an-ma/issues/33) | [#48](https://github.com/phanyen06ym-ien/du-an-ma/pull/48) | Sau kỳ | Chuyển Sprint 02 |

Hồ sơ hỗ trợ gồm [khung tài liệu #21](https://github.com/phanyen06ym-ien/du-an-ma/pull/21), [luật #26](https://github.com/phanyen06ym-ien/du-an-ma/pull/26), [GDD #27](https://github.com/phanyen06ym-ien/du-an-ma/pull/27), [SRS #28](https://github.com/phanyen06ym-ien/du-an-ma/pull/28), [WBS và lịch #31](https://github.com/phanyen06ym-ien/du-an-ma/pull/31), [UML #32](https://github.com/phanyen06ym-ien/du-an-ma/pull/32). [#10](https://github.com/phanyen06ym-ien/du-an-ma/pull/10) bổ sung kiểm tra PR.

## Bằng chứng kiểm thử và bàn giao

| Nguồn trong kỳ | Bằng chứng | Giới hạn |
|---|---|---|
| #22 và #36 | Điều khiển Android và va chạm trên máy thật | Các phần riêng lẻ, chưa chứng minh APK tích hợp |
| #39 và #41 | 11/11 ca đồng hồ tại #39. Đến #41 có 75/75 EditMode gồm 19 ca MatchRules, 14 ca MatchManager và 42 ca khác | Không cộng hai lần các bộ test có phần trùng |
| #43 | TC13 phần FR14 trên A23 Android 12, SC_JoystickTest, bản 4ace332 | Bỏ lệnh cũ. Chưa xác nhận FR15 tại mốc này |

**Chuyển tiếp.** Hai PR [#46](https://github.com/phanyen06ym-ien/du-an-ma/pull/46) và [#47](https://github.com/phanyen06ym-ien/du-an-ma/pull/47) đã mở ngày 27/12, chưa gộp khi chốt. Cả hai cùng #48 gộp ngày 28/12. Không tính HUD, tạm dừng, APK #54 hay số test của bản tích hợp vào Sprint 01.

## Sprint Review và cải tiến

Đây là tổng hợp từ PR, chưa có biên bản họp xác nhận ý kiến từng người. Khi review, nhóm trình diễn một lần kéo, thả, đẩy rơi và hồi sinh. Yến đối chiếu với tiêu chí, Hậu ghi điểm chưa đạt, Trung lưu thiết bị và bằng chứng. Việc cần xác nhận là nguyên nhân camera qua mốc và mức độ sẵn sàng của bản tích hợp.

| Quan sát | Bài học và hành động đề xuất cho Sprint 02 | Chủ trì và cách kiểm tra |
|---|---|---|
| PR đã mở nhưng chưa merge khi hết Sprint | Tách cột chờ duyệt, dành thời gian review trước khi chốt | Hậu so ngày merge với lịch hằng ngày |
| Kiểm thử scene riêng chưa bảo đảm chạy cả trận | Kiểm tra từ scene khởi động đến Chơi lại trên APK | Yến ghi máy và bản cài ở [#50](https://github.com/phanyen06ym-ien/du-an-ma/issues/50) |
| Số ca thay đổi theo nhánh | Ghi commit, môi trường và tập test cùng kết quả | Trung đối chiếu [#49](https://github.com/phanyen06ym-ien/du-an-ma/issues/49) với phiên bản tích hợp |

**Kế hoạch tới 03/01.** Xác nhận cùng bản APK, rà báo cáo kiểm thử, FPS và phản hồi của ba người theo kế hoạch ban đầu. Sau Sprint, [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52) đã chốt tối thiểu một người chơi trên điện thoại. [#57](https://github.com/phanyen06ym-ien/du-an-ma/pull/57) ghi nhận kết quả ngày 29/12, thuộc Sprint 02. Đối chiếu [rủi ro](../../01-project-management/RISK-REGISTER.md) trước [quyết định M1](https://github.com/phanyen06ym-ien/du-an-ma/issues/53). Chưa tạo tag khi thiếu minh chứng.

## Đối chiếu ba học phần · bổ sung ngày 29/12

| Học phần và tài liệu gốc | Cách áp dụng | Giới hạn minh chứng |
|---|---|---|
| Quản lý dự án CNTT INFO3009, Lê Kiên, chương I–VIII | Vòng đời dự án, [WBS](../../01-project-management/WBS.md), [đường găng](../../01-project-management/GANTT.md), [dự toán và giá trị thu được](../../01-project-management/COST-PLAN.md), [RACI](../../01-project-management/RACI.md), [ứng phó rủi ro](../../01-project-management/RISK-REGISTER.md), [chất lượng](../../01-project-management/QUALITY-PLAN.md), [tích hợp thay đổi](../../01-project-management/CHANGE-MANAGEMENT.md) | Chương 0 ghi điểm từ chuyên cần, bài tập tuần, trắc nghiệm giữa kỳ và cuối kỳ. Không thấy mục bài tập lớn, cần hỏi giảng viên hồ sơ này có được tính điểm không |
| Phát triển ứng dụng di động PROG3002, Cù Việt Dũng, bài 00 và 02–07 | Quy trình phát triển và các loại kiểm thử (00), trạng thái và dọn dẹp tài nguyên (02), bố cục và sự kiện chạm (03–04) trong [điều khiển](../../02-mobile-development/MOBILE-INPUT.md) và [vòng đời](../../02-mobile-development/APP-LIFECYCLE.md). Điều hướng (05–06) và lưu trữ (07) dùng khi làm M3 | Bài tập lớn chiếm 25% giữa kỳ và 50% cuối kỳ. Đề cương ghi bài tập lớn là Mini App và bài giảng dùng React Native. Cần xác nhận Unity được chấp nhận trước khi bắt đầu M2 |
| Triển khai phần mềm INFO3004, EduX → Học liệu gốc → Bài tập lớn, trang 1–2 | Truy vết mã nguồn, kiểm tra PR, phiên bản APK và bằng chứng chạy Android | Còn thiếu các sản phẩm web và vận hành bên dưới |

### Khoảng cách với đề INFO3004

Các yêu cầu dưới đây thuộc đề học phần. Việc đưa thêm vào phạm vi game phải đi qua [quản lý thay đổi](../../01-project-management/CHANGE-MANAGEMENT.md).

| Mốc | Minh chứng đề bài yêu cầu | Hiện trạng và bước cần xác nhận |
|---|---|---|
| Ứng dụng | Web frontend gọi backend riêng, API CRUD cho ít nhất một đối tượng, kiểm tra sức khỏe, Git và README ghi phần tái sử dụng | M1 là client Unity offline. Yến hỏi giảng viên về phương án ứng dụng web bổ trợ trước khi chia việc |
| Giữa kỳ | Dockerfile từng dịch vụ, .dockerignore, Compose khởi động bằng `docker compose up --build`, mạng, volume cho dữ liệu, .env.example, image registry và README chạy lại | Chưa có bộ triển khai này. Kiểm tra từ máy sạch, không đưa .env thật lên Git |
| Cuối kỳ | Pipeline khi nhánh chính thay đổi, kiểm tra mã và test, build và đẩy image có tag, triển khai cloud, dừng và báo lỗi khi thất bại | [Workflow hiện tại](../../../.github/workflows/pr-title.yml) kiểm tra quy ước PR. Cần URL chạy thật, cấu hình pipeline, lịch sử chạy thành công, sơ đồ và README. Chỉ mở cổng cần thiết |
| Giám sát | Prometheus thu /metrics và số liệu máy hoặc container, Grafana có số request, tỷ lệ lỗi, độ trễ, CPU và RAM, tối thiểu một cảnh báo | FPS và Logcat không đo dịch vụ. Cần đổi mật khẩu Grafana mặc định, thử cảnh báo khi backend dừng và lưu ảnh dashboard trong báo cáo |
