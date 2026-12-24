# Phân rã công việc

Danh sách việc phải làm để ra được game, chia theo sản phẩm bàn giao. Cách chia theo cấu trúc phân rã công việc (WBS) của PMI: các gói con cộng lại phải đủ 100% việc của gói cha, không thừa không thiếu.

- **Người phụ trách:** Yến (Product Owner)
- **Issue:** #29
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

Việc nào chưa có Issue thì Yến tạo trước khi nhóm nhận việc.

| Mã | Gói việc | Đầu ra kiểm tra được | Cần xong trước | Yêu cầu | Issue |
|---|---|---|---|---|---|
| 1.1.1 | Sàn đấu | Prefab `PF_ArenaFloor` 12 × 12 m | | | #12 |
| 1.1.2 | Scene chính, KillZone, điểm xuất hiện | Scene mở được, khối rơi chạm KillZone | 1.1.1 | | #11 |
| 1.2.1 | Khối nhân vật và joystick ảo | Khối đi đúng hướng kéo trên điện thoại | | FR01 | #9 |
| 1.2.2 | Bỏ lệnh di chuyển khi rời ứng dụng | Quay lại game, khối không tự chạy | 1.2.1 | FR14 | Chưa có |
| 1.3.1 | Camera bám theo người chơi | Đi ra 4 góc sân vẫn thấy nhân vật | 1.1.2, 1.2.1 | FR13 | Chưa có |
| 1.3.2 | Đẩy nhau bằng va chạm | Đẩy được khối thứ hai rơi khỏi sân | 1.1.2, 1.2.1 | FR02 | Chưa có |
| 1.4.1 | Mất mạng và hồi sinh | Rơi một lần mất đúng 1 mạng rồi về sân | 1.1.2 | FR03, FR04, FR05 | Chưa có |
| 1.4.2 | Đồng hồ trận | Đếm từ 600 giây về 0, không âm | | FR06 | Chưa có |
| 1.4.3 | Kết thúc trận và tính thắng thua | Đúng bảng kết quả trong `GAME-RULES.md` | 1.4.1, 1.4.2 | FR07, FR08, FR12 | Chưa có |
| 1.4.4 | HUD, màn kết quả, chơi lại | Hiện số mạng, đồng hồ, kết quả và nút chơi lại | 1.4.3 | FR09, FR10, FR11 | Chưa có |
| 1.4.5 | Tạm dừng khi rời ứng dụng | Đồng hồ dừng, hỏi trước khi chơi tiếp | 1.4.2, 1.4.4 | FR15 (ưu tiên Vừa) | Chưa có |
| 1.5.1 | Test tự động cho luật trận | Test EditMode của số mạng, đồng hồ, thắng thua đều đạt | 1.4.3 | NFR07 | Chưa có |
| 1.5.2 | Build APK bản M1 | APK cài và chạy trọn một trận trên điện thoại | 1.3.1, 1.3.2, 1.4.4 | NFR04, NFR05, NFR06 | Chưa có |
| 1.5.3 | Đo FPS | Kết quả đo ghi vào `TEST-REPORT.md` | 1.5.2 | NFR01 | Chưa có |
| 1.5.4 | Chơi thử | Cả nhóm trả lời: đẩy nhau cho rơi có vui không? | 1.5.2 | | Chưa có |
| 1.5.5 | Nghiệm thu M1 | Biên bản mốc, tag `v0.1.0` | 1.2.2, 1.5.1, 1.5.3, 1.5.4 | | Chưa có |

Mã yêu cầu lấy từ [SRS.md](../02-mobile-development/SRS.md). Ca kiểm thử nằm ở [TEST-CASES.md](../04-testing/TEST-CASES.md).

### Chuỗi việc quyết định ngày xong M1

```mermaid
flowchart LR
    A[1.1.2 Scene chính] --> B[1.4.1 Mất mạng] --> C[1.4.3 Kết thúc trận] --> D[1.4.4 HUD, kết quả] --> E[1.5.2 Build APK] --> F[1.5.3 Đo FPS<br/>1.5.4 Chơi thử] --> G[1.5.5 Nghiệm thu]
```

Đây là chuỗi có nhiều bước nối tiếp nhất. Việc nào trong chuỗi trễ thì M1 trễ theo. Nhóm chưa ước lượng giờ cho từng gói nên chưa tính được đường găng chính xác.

**Làm được ngay, không phải chờ ai:** 1.4.2 đồng hồ trận.

## 3. M2 đến M5

| Mã | Gói việc | Đầu ra |
|---|---|---|
| **2** | **M2 Vertical slice** | **Một trận hoàn chỉnh, tag `v0.2.0`** |
| 2.1 | Nhân vật | Model của Yến chạy được trong Unity |
| 2.2 | Thử nghiệm ragdoll | Kết quả đo và quyết định dùng hay không |
| 2.3 | HP và đấm | FR16 đến FR19 đạt |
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

## 5. Quy tắc cập nhật

- Mỗi gói việc của M1 thành 1 Issue, tối đa 2 người làm. Tiêu đề Issue theo [CONTRIBUTING.md](../../CONTRIBUTING.md).
- Người làm và trạng thái xem trên GitHub, không ghi lại ở đây.
- Thêm hoặc bỏ gói việc thì mở Issue `change-request` theo [CHANGE-MANAGEMENT.md](CHANGE-MANAGEMENT.md). Mã đã bỏ không dùng lại.
