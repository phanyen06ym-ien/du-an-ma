# Phân rã công việc

Danh sách việc phải làm để ra được game, chia theo sản phẩm bàn giao. Cách chia theo cấu trúc phân rã công việc (WBS) của PMI: các gói con cộng lại phải đủ 100% việc của gói cha, không thừa không thiếu.

- **Người phụ trách:** Yến (Product Owner)
- **Lịch cơ sở** [#29](https://github.com/phanyen06ym-ien/du-an-ma/issues/29) · **Cập nhật** [#58](https://github.com/phanyen06ym-ien/du-an-ma/issues/58)
- **Lịch:** [GANTT.md](GANTT.md)

M1 chia tới gói việc để giao ngay. M2 đến M5 chia tới tầng 2, chia tiếp ở Sprint Planning đầu tiên của mốc đó.

## 1. Tổng quan

```mermaid
flowchart LR
    P[Dự án ma]
    P --> A[1. M1 Prototype]
    P --> B[2. M2 Vertical slice]
    P --> C[3. M3 Alpha]
    P --> D[4. M4 Beta]
    P --> E[5. M5 Gold]
    P --> F[6. Quản lý dự án]
    A --> A1[1.1 Sân đấu]
    A --> A2[1.2 Điều khiển]
    A --> A3[1.3 Camera và lực đẩy]
    A --> A4[1.4 Luật trận]
    A --> A5[1.5 Kiểm thử và build]
```

## 2. M1 Prototype

**Ngày 30/12/2026 · Hoàn thành 16/16 gói. Yến nghiệm thu M1 đạt.** Đây là số gói theo trạng thái, không phải phần trăm công sức. Tag [`v0.1.0`](https://github.com/phanyen06ym-ien/du-an-ma/tree/v0.1.0), xem [biên bản M1](../06-milestone-reports/M1-Prototype/README.md).

Đối chiếu [đặc tả](../02-mobile-development/SRS.md), [ca kiểm thử](../04-testing/TEST-CASES.md), [phân công](RACI.md) và [lịch](GANTT.md). Mỗi hàng có một đầu ra riêng. Ví dụ 1.4.3 quyết định kết quả, 1.4.4 hiển thị kết quả và 1.5.1 kiểm chứng độc lập. Có thể thử riêng trước khi đủ phụ thuộc, nhưng chỉ tính hoàn thành khi đầu ra đã được kiểm tra và gộp. Riêng 1.5.5 cần quyết định của Product Owner.

| WBS | Gói | Đầu ra và điều kiện kiểm tra | Phụ thuộc | SRS và kiểm thử | Issue | PR | 29/12 |
|---|---|---|---|---|---|---|---|
| 1.1.1 | Sàn đấu | PF_ArenaFloor rộng 12 × 12 m, có collider, đặt vào scene không mất vật liệu | — | Hỗ trợ FR02 · TC02 | [#12](https://github.com/phanyen06ym-ien/du-an-ma/issues/12) | [#17](https://github.com/phanyen06ym-ien/du-an-ma/pull/17) | Đã gộp |
| 1.1.2 | Sân chính | SC_Prototype có hai điểm xuất hiện và KillZone nhận vật rơi | 1.1.1 | Hỗ trợ FR03–05 · TC03–05 | [#11](https://github.com/phanyen06ym-ien/du-an-ma/issues/11) | [#16](https://github.com/phanyen06ym-ien/du-an-ma/pull/16) | Đã gộp |
| 1.2.1 | Nhân vật và joystick | PF_Player di chuyển theo hướng kéo trên Android | — | FR01 · TC01 | [#9](https://github.com/phanyen06ym-ien/du-an-ma/issues/9) | [#22](https://github.com/phanyen06ym-ien/du-an-ma/pull/22) | Đã gộp |
| 1.2.2 | Hủy lệnh cũ | Thả tay hoặc rời ứng dụng đưa cần về tâm, kéo mới được nhận | 1.2.1 | FR14 · TC01, TC13 | [#42](https://github.com/phanyen06ym-ien/du-an-ma/issues/42) | [#43](https://github.com/phanyen06ym-ien/du-an-ma/pull/43) | Đã gộp |
| 1.3.1 | Camera | PF_PlayerCamera bám người chơi, thấy nhân vật và mép sân ở cả bốn góc | 1.1.2, 1.2.1 | FR13 · TC12 | [#33](https://github.com/phanyen06ym-ien/du-an-ma/issues/33) | [#48](https://github.com/phanyen06ym-ien/du-an-ma/pull/48) | Đã gộp |
| 1.3.2 | Lực đẩy | PF_Opponent dịch chuyển khi va chạm và có thể bị đẩy khỏi sân | 1.1.2, 1.2.1 | FR02 · TC02 | [#34](https://github.com/phanyen06ym-ien/du-an-ma/issues/34) | [#36](https://github.com/phanyen06ym-ien/du-an-ma/pull/36) | Đã gộp |
| 1.4.1 | Mạng và hồi sinh | Mỗi bên có 3 mạng, rơi mất đúng 1, còn mạng thì trở về sân sau 2 giây | 1.1.2, 1.3.2, [#23](https://github.com/phanyen06ym-ien/du-an-ma/issues/23) | FR03–05 · TC03–05 | [#35](https://github.com/phanyen06ym-ien/du-an-ma/issues/35) | [#40](https://github.com/phanyen06ym-ien/du-an-ma/pull/40) | Đã gộp |
| 1.4.2 | Đồng hồ | MatchTimer đếm từ 600 về 0 giây, không âm | — | FR06 · TC06 | [#37](https://github.com/phanyen06ym-ien/du-an-ma/issues/37) | [#39](https://github.com/phanyen06ym-ien/du-an-ma/pull/39) | Đã gộp |
| 1.4.3 | Kết quả | MatchManager kết luận một lần, hết giờ so mạng, dừng cập nhật khi kết thúc | 1.4.1, 1.4.2 | FR07, FR08, FR12 · TC07–08, TC11 | [#38](https://github.com/phanyen06ym-ien/du-an-ma/issues/38) | [#41](https://github.com/phanyen06ym-ien/du-an-ma/pull/41) | Đã gộp |
| 1.4.4 | HUD và chơi lại | Hiện mạng, giờ và một kết quả. Chơi lại đặt lại vị trí, 3 mạng và 600 giây | 1.4.3 | FR09–11 · TC09–10 | [#44](https://github.com/phanyen06ym-ien/du-an-ma/issues/44) | [#46](https://github.com/phanyen06ym-ien/du-an-ma/pull/46) | Đã gộp |
| 1.4.5 | Tạm dừng | Đóng băng đồng hồ và hồi sinh, chỉ chạy khi người chơi xác nhận | 1.4.2, 1.4.4, 1.2.2 | FR15 · TC13 | [#45](https://github.com/phanyen06ym-ien/du-an-ma/issues/45) | [#47](https://github.com/phanyen06ym-ien/du-an-ma/pull/47) | Đã gộp |
| 1.5.1 | Kiểm thử luật | Báo cáo EditMode ghi commit, số đạt và trượt, kiểm tra không phát kết quả hai lần | 1.4.1, 1.4.2, 1.4.3 | NFR07 · TC03–08, TC11 | [#49](https://github.com/phanyen06ym-ien/du-an-ma/issues/49) | [#55](https://github.com/phanyen06ym-ien/du-an-ma/pull/55) | Đã gộp |
| 1.5.2 | APK M1 | APK ARM64 chơi trọn trận và chơi lại. Ghi phiên bản, mã nguồn, máy, ảnh hai tỷ lệ và nơi tải | 1.3.1, 1.3.2, 1.4.1–5 | NFR04–06 · TC01–13 | [#50](https://github.com/phanyen06ym-ien/du-an-ma/issues/50) | [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54) | Đã gộp |
| 1.5.3 | Hiệu năng | Bảng FPS khi di chuyển và va chạm ghi máy, cấu hình, bản build, thời lượng và giới hạn phép đo | 1.5.2 | NFR01 · đo M1 | [#51](https://github.com/phanyen06ym-ien/du-an-ma/issues/51) | [#56](https://github.com/phanyen06ym-ien/du-an-ma/pull/56) | Đã gộp |
| 1.5.4 | Chơi thử | Ít nhất một người chơi ít nhất một trận trên điện thoại, ghi thiết bị, bản build, cảm nhận lực đẩy và ý định chơi lại | 1.5.2 | Đánh giá FR01, FR02, FR13 | [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52) | [#57](https://github.com/phanyen06ym-ien/du-an-ma/pull/57) | Đã gộp |
| 1.5.5 | Nghiệm thu | Biên bản đối chiếu 16 gói, tồn đọng, quyết định của Yến và tag v0.1.0 nếu đạt | 1.2.2, 1.5.1–4 | Toàn bộ M1 | [#53](https://github.com/phanyen06ym-ien/du-an-ma/issues/53) | — | Đạt 30/12/2026 |

### Điều kiện chuyển sang nghiệm thu

- Bản #50 dùng cả tạm dừng và hủy input. Kiểm tra chung TC13 dù mỗi phần có PR riêng. [Điều khiển](../02-mobile-development/MOBILE-INPUT.md) và [vòng đời](../02-mobile-development/APP-LIFECYCLE.md) mô tả hai trách nhiệm này.
- [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52) đã điều chỉnh tiêu chí chơi thử. Yến chơi trên Galaxy A23, Trung thử thêm trên giả lập. [#56](https://github.com/phanyen06ym-ien/du-an-ma/pull/56) ghi riêng hai môi trường. Xem [rủi ro](RISK-REGISTER.md) trước khi kết luận về độ vui và máy mục tiêu.
- Yến ghi quyết định vào [biên bản M1](../06-milestone-reports/M1-Prototype/README.md). Chỉ tạo tag trên commit đã kiểm thử khi đạt. Xử lý thay đổi phạm vi theo mục 5.

## 3. M2 đến M5

| Mã | Gói việc | Đầu ra |
|---|---|---|
| **2** | **M2 Vertical slice** | **Một trận hoàn chỉnh, tag `v0.2.0`** |
| 2.1 | Nhân vật | Model của Yến chạy được trong Unity |
| 2.2 | Thử nghiệm ragdoll | Kết quả đo và quyết định dùng hay không |
| 2.3 | HP, đấm và cân chỉnh lực đẩy | FR16 đến FR19 đạt. So sánh ít nhất hai mức lực đẩy trên Galaxy A23, ghi phản hồi |
| 2.4 | Máy đối thủ | Máy tự tiến lại, đẩy và tránh mép sân (FR21) |
| 2.5 | Âm thanh | Tiếng va chạm, rơi, thắng thua |
| 2.6 | Giao diện trận | Thanh HP hai bên, nút đấm (FR20) |
| 2.7 | Tích hợp và nghiệm thu M2 | APK chơi trọn trận với máy, quyết định về online |
| **3** | **M3 Alpha** | **Đủ tính năng, tag `v0.3.0`** |
| 3.1 | Menu và cài đặt | Bắt đầu, âm lượng, độ nhạy |
| 3.2 | Lưu dữ liệu | Mở lại game vẫn còn cài đặt (FR22) |
| 3.3 | Tích hợp và nghiệm thu M3 | Biên bản khóa tính năng |
| **4** | **M4 Beta** | **Đủ nội dung, tag `v0.4.0`** |
| 4.1 | Hoàn thiện hình ảnh, âm thanh | Không còn tài nguyên tạm |
| 4.2 | Tối ưu hiệu năng | Đạt mức FPS nhóm đã chốt trên máy mục tiêu |
| 4.3 | Kiểm thử hồi quy và nghiệm thu M4 | Hết lỗi nghiêm trọng |
| **5** | **M5 Gold** | **Bản phát hành, tag `v1.0.0`** |
| 5.1 | Ký APK | APK đã ký cài được trên máy sạch |
| 5.2 | Phát hành | GitHub Release từ nhánh `main` |
| 5.3 | Bàn giao | Nộp game và tài liệu cho môn học |

Máy đối thủ làm ở M2 (Yến chọn ngày 23/12/2026, nhóm xác nhận khi review). Ở M1 dùng khối đứng yên để thử lực đẩy.

## 4. Quản lý dự án, làm suốt các mốc

| Mã | Gói việc | Đầu ra | Issue |
|---|---|---|---|
| 6.1 | Kế hoạch và theo dõi tiến độ | WBS, lịch, báo cáo từng Sprint và từng mốc | #20, #29 |
| 6.2 | Yêu cầu và thiết kế | Luật chơi, GDD, SRS, UML | #23, #24, #25, #30 |
| 6.3 | Cấu hình project và kiểm tra tự động | Project mở được trên máy cả nhóm, PR được kiểm tra | #18 |

### Kiểm tra gói việc trước khi giao

Chương II môn Quản lý dự án nêu sáu tiêu chí để biết một gói đã chia đủ nhỏ. Dùng danh sách này khi tách M2 đến M5.

| Tiêu chí | Câu hỏi | Tình trạng 16 gói M1 |
|---|---|---|
| Đo được trạng thái | Biết gói xong hay chưa? | Đạt, theo issue và PR |
| Có mốc đầu và cuối | Sự kiện nào mở và đóng gói? | Có mốc cuối. Chưa ghi ngày bắt đầu thực tế |
| Có đầu ra | Bàn giao tệp hoặc kết quả nào? | Đạt, ở cột đầu ra |
| Ước lượng được | Mất bao nhiêu giờ, bao nhiêu tiền? | **Chưa có** |
| Thời lượng hợp lý | Xong gọn trong một Sprint? | Có hạn theo Sprint, chưa có giờ riêng |
| Độc lập | Làm liền mạch, không chờ thêm thông tin? | Phụ thuộc đã ghi trong bảng mục 2 |

M2 bổ sung ước lượng và ngày bắt đầu thực tế theo [Gantt](GANTT.md).

## 5. Quy tắc cập nhật

- Mỗi gói việc của M1 thành 1 Issue, tối đa 2 người làm. Tiêu đề Issue theo [CONTRIBUTING.md](../../CONTRIBUTING.md).
- GitHub là nguồn trạng thái hiện tại. Khi chốt Sprint, cập nhật ngày đối chiếu, PR và số gói cùng lúc.
- Thêm hoặc bỏ gói việc thì mở Issue `change-request` theo [CHANGE-MANAGEMENT.md](CHANGE-MANAGEMENT.md). Mã đã bỏ không dùng lại.

## 4. Kế hoạch M2 · 04–24/01/2027

Mục tiêu là cài APK trên Galaxy A23 và chơi trọn một trận offline với máy. Cột trước ghi STT nội bộ, dấu # dành cho issue GitHub. 2.0 là phần quản lý và thiết kế dùng chung. Xem [lịch](GANTT.md), [phân công](RACI.md) và [rủi ro](RISK-REGISTER.md).

| STT | Gói | Đầu ra kiểm tra được | Cần xong trước |
|---|---|---|---|
| 1 | 2.0 | [#63](https://github.com/phanyen06ym-ien/du-an-ma/issues/63) · Phân rã WBS và điều kiện bàn giao | M1 đạt |
| 2 | 2.0 | [#64](https://github.com/phanyen06ym-ien/du-an-ma/issues/64) · GDD và SRS xác định FR21 | 1 |
| 3 | 2.0 | [#65](https://github.com/phanyen06ym-ien/du-an-ma/issues/65) · Ba sơ đồ UML và trách nhiệm lớp | 2 |
| 4 | 2.0 | [#66](https://github.com/phanyen06ym-ien/du-an-ma/issues/66) · Thiết kế di chuyển và phép thử ragdoll | 2 |
| 5 | 2.0 | [#67](https://github.com/phanyen06ym-ien/du-an-ma/issues/67) · Gantt, RACI, sổ rủi ro | 1 |
| 6 | 2.1 | Model Blender đúng tỉ lệ sân | 2 |
| 7 | 2.1 | Rig biến dạng được ở khuỷu và gối | 6 |
| 8 | 2.1 | Prefab dùng chung cho người và máy | 7 |
| 9 | 2.1 | Clip đứng, đi, chạy và đấm chuyển được trong Unity | 8 |
| 10 | 2.1 | Sân có collider, KillZone và hai điểm xuất hiện | 2 |
| 11 | 2.2 | Tăng tốc và hãm khi thả cần | 4 |
| 12 | 2.2 | Xoay theo hướng cần, không đổi hướng khi cần ở tâm | 11 |
| 13 | 2.2 | Lảo đảo rồi tự cân bằng sau va chạm | 11,12 |
| 14 | 2.2 | Bật ragdoll và lấy lại điều khiển | 8,13 |
| 15 | 2.2 | Bảng đo hai lực và hai cấu hình trên A23 | 10,14 |
| 16 | 2.2 | Biên bản chọn cấu hình kèm số đo | 15 |
| 17 | 2.3 | HP mỗi mạng đúng FR16 | 3 |
| 18 | 2.3 | Hitbox chỉ trừ một lần mỗi đòn | 17 |
| 19 | 2.3 | Đòn trúng đẩy đúng hướng, có phản ứng | 13,18 |
| 20 | 2.3 | Hết HP và rơi cùng lượt chỉ mất một mạng | 17,18 |
| 21 | 2.3 | Kết quả hết giờ theo FR19 | 20 |
| 22 | 2.4 | Máy thu hẹp khoảng cách trên sân trống | 10,12 |
| 23 | 2.4 | Máy đấm đúng tầm và đẩy bằng va chạm | 19,22 |
| 24 | 2.4 | Máy đổi hướng trước mép khi không bị đẩy | 22 |
| 25 | 2.5 | Tiếng bước chân và va chạm theo sự kiện | 9,13 |
| 26 | 2.5 | Tiếng đấm, rơi và kết quả phát một lần | 19,21 |
| 27 | 2.6 | Hai thanh HP khớp dữ liệu khi hồi sinh | 20 |
| 28 | 2.6 | Vừa giữ cần vừa bấm đấm trên Android | 18 |
| 29 | 2.6 | HUD ngang không che vùng điều khiển | 27,28 |
| 30 | 2.7 | Unit test HP, sát thương, mạng và hòa đạt | 21 |
| 31 | 2.7 | Chạy trọn trận với máy trên scene tích hợp | 9,16,21,23,24,25,26,29 |
| 32 | 2.7 | Ghi FPS và phản hồi đa chạm trên A23 với APK ứng viên | 31,33 |
| 33 | 2.7 | Xuất APK ứng viên cài được từ scene đã kiểm tra | 30,31 |
| 34 | 2.7 | Biên bản quyết định online M3 có lý do | 32 |
| 35 | 2.7 | PO nghiệm thu APK, báo cáo và gắn tag v0.2.0 khi đạt | 5,32,34 |

Chỉ đề nghị phát hành khi có kết quả FR16–FR21, bằng chứng đo trên máy thật, quyết định vật lý và quyết định phạm vi M3. Nếu APK thay đổi sau kiểm thử, ghi lại mã bản dựng và chạy lại các ca bị ảnh hưởng.
