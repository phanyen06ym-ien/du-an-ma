# Lịch dự án

Lịch bắt đầu 14/12/2026 và phải xong trước hạn nộp **18/03/2027**. Việc của từng mốc xem ở [WBS.md](WBS.md).

- **Người phụ trách:** Yến lập, Hậu theo dõi mỗi Sprint
- **Issue:** #29

## 1. Thay đổi so với bản trước: 15 tuần còn 12 tuần

Bản trước dự kiến 15 tuần làm việc. Tính từ 14/12/2026 và nghỉ Tết 1 tuần thì tới 04/04/2027 mới xong, trễ hạn nộp 17 ngày. Bản này rút còn 12 tuần làm việc, xong ngày 14/03/2027 và còn 4 ngày dự phòng.

| Mốc | Bản trước | Bản này |
|---|---|---|
| M1 | 3 tuần | 3 tuần |
| M2 | 4 tuần | 3 tuần |
| M3 | 4 tuần | 3 tuần |
| M4 | 3 tuần | 2 tuần |
| M5 | 1 tuần | 1 tuần |

Lịch cơ sở theo [PR #31](https://github.com/phanyen06ym-ien/du-an-ma/pull/31). Giữ nguyên mốc gốc để so sánh.

## 2. Lịch theo Sprint

| Sprint | Tuần | Từ | Đến | Mục tiêu | Cuối Sprint |
|---|---|---|---|---|---|
| 1 | 1–2 | 14/12/2026 | 27/12/2026 | Sân, joystick và camera | |
| 2 | 3 | 28/12/2026 | 03/01/2027 | Va chạm, mạng và APK | **M1** |
| 3 | 4–5 | 04/01/2027 | 17/01/2027 | Model và thử nghiệm vật lý | |
| 4 | 6 | 18/01/2027 | 24/01/2027 | HP, đấm, máy đối thủ, quyết định online | **M2** |
| 5 | 7 | 25/01/2027 | 31/01/2027 | Menu và lưu dữ liệu | |
| Nghỉ Tết | | 01/02/2027 | 07/02/2027 | Không giao việc | |
| 6 | 8–9 | 08/02/2027 | 21/02/2027 | Tích hợp, khóa tính năng | **M3** |
| 7 | 10 | 22/02/2027 | 28/02/2027 | Nội dung và hiệu năng | |
| 8 | 11 | 01/03/2027 | 07/03/2027 | Kiểm thử hồi quy | **M4** |
| 9 | 12 | 08/03/2027 | 14/03/2027 | Ký APK và bàn giao | **M5** |
| Dự phòng | | 15/03/2027 | 18/03/2027 | Sửa lỗi cuối, nộp bài | **Hạn nộp** |

Tuần tính từ thứ Hai đến Chủ nhật. Tuần nghỉ Tết không đánh số.

## 3. Biểu đồ

```mermaid
gantt
    title Lịch Dự án ma
    dateFormat YYYY-MM-DD
    axisFormat %d/%m
    section M1 Prototype
    Sprint 1           :s1, 2026-12-14, 14d
    Sprint 2           :s2, after s1, 7d
    M1                 :milestone, after s2, 0d
    section M2 Vertical slice
    Sprint 3           :s3, after s2, 14d
    Sprint 4           :s4, after s3, 7d
    M2                 :milestone, after s4, 0d
    section M3 Alpha
    Sprint 5           :s5, after s4, 7d
    Nghỉ Tết           :done, tet, after s5, 7d
    Sprint 6           :s6, after tet, 14d
    M3                 :milestone, after s6, 0d
    section M4 Beta
    Sprint 7           :s7, after s6, 7d
    Sprint 8           :s8, after s7, 7d
    M4                 :milestone, after s8, 0d
    section M5 Gold
    Sprint 9           :s9, after s8, 7d
    M5                 :milestone, after s9, 0d
    Dự phòng           :crit, dp, after s9, 4d
```

## 4. Tiến độ M1 ngày 29/12/2026

Mốc M1 là cuối ngày 03/01/2027. Sau ngày 29/12 còn 5 ngày lịch, gồm ngày 01/01 và cuối tuần. Chỉ 30–31/12 là ngày trong tuần ngoài ngày lễ. Hậu cần xác nhận lịch trực trước khi dựa vào thời gian cuối tuần.

[Lịch gốc](https://github.com/phanyen06ym-ien/du-an-ma/pull/31) phân bổ theo Sprint. Bảng dùng cửa sổ kế hoạch chung của Sprint, chưa có ngày riêng từng gói. Ngày theo UTC+7. **Bắt đầu thực tế chưa được xác nhận** cho cả 16 gói. Ngày lập issue và mở PR là hai mốc quan sát riêng. Hoàn tất kỹ thuật tính khi merge. Khoảng review tính cả hai ngày đầu và cuối, không đo giờ lập trình. Độ lệch bằng ngày merge trừ ngày cuối Sprint theo ngày lịch. Dấu âm là sớm.

| WBS | Kế hoạch từ → đến | Mở issue | Mở PR | Hoàn tất | Review (ngày) | Lệch (ngày) |
|---|---|---|---|---|---|---|
| 1.1.1 | 14/12 → 27/12 | 16/12 | 19/12 | 22/12 | 4 | -5 |
| 1.1.2 | 14/12 → 27/12 | 16/12 | 18/12 | 24/12 | 7 | -3 |
| 1.2.1 | 14/12 → 27/12 | 16/12 | 22/12 | 23/12 | 2 | -4 |
| 1.2.2 | 14/12 → 27/12 | 26/12 | 26/12 | 26/12 | 1 | -1 |
| 1.3.1 | 14/12 → 27/12 | 23/12 | 28/12 | 28/12 | 1 | 1 |
| 1.3.2 | 28/12 → 03/01 | 23/12 | 24/12 | 24/12 | 1 | -10 |
| 1.4.1 | 28/12 → 03/01 | 23/12 | 26/12 | 26/12 | 1 | -8 |
| 1.4.2 | 14/12 → 27/12 | 24/12 | 24/12 | 25/12 | 2 | -2 |
| 1.4.3 | 28/12 → 03/01 | 24/12 | 26/12 | 26/12 | 1 | -8 |
| 1.4.4 | 28/12 → 03/01 | 26/12 | 27/12 | 28/12 | 2 | -6 |
| 1.4.5 | 28/12 → 03/01 | 26/12 | 27/12 | 28/12 | 2 | -6 |
| 1.5.1 | 28/12 → 03/01 | 28/12 | 29/12 | — | — | Chưa chốt |
| 1.5.2 | 28/12 → 03/01 | 28/12 | 28/12 | — | — | Chưa chốt |
| 1.5.3 | 28/12 → 03/01 | 28/12 | 29/12 | — | — | Chưa chốt |
| 1.5.4 | 28/12 → 03/01 | 28/12 | 29/12 | — | — | Chưa chốt |
| 1.5.5 | 28/12 → 03/01 | 28/12 | — | — | — | Chưa chốt |

Đối chiếu từng dòng với [issue và PR](WBS.md). Trong 6 gói Sprint 01, camera chậm 1 ngày. Va chạm, hồi sinh và kết quả được gộp sớm. [Báo cáo Sprint 01](../05-sprint-reports/Sprint-01/README.md) giữ nguyên mốc chốt 27/12.

## 5. Phụ thuộc và dự báo

```mermaid
flowchart LR
  A["1.1.1 Sàn"] --> B["1.1.2 Sân"]
  B --> C["1.3.1 Camera"]
  B --> D["1.3.2 Va chạm"]
  J["1.2.1 Joystick"] --> C
  J --> D
  J --> K["1.2.2 Xóa lệnh"]
  D --> E["1.4.1 Hồi sinh"]
  E --> F["1.4.3 Kết quả"]
  T["1.4.2 Đồng hồ"] --> F
  F --> H["1.4.4 HUD"]
  H --> P["1.4.5 Tạm dừng"]
  K --> P
  C --> X["1.5.2 APK"]
  P --> X
  F --> Q["1.5.1 Kiểm thử"]
  X --> Y["1.5.3 FPS"]
  X --> Z["1.5.4 Chơi thử"]
  Q --> M["1.5.5 Nghiệm thu"]
  Y --> M
  Z --> M
```

Sơ đồ rút gọn các phụ thuộc bắc cầu. Trước khi gộp hồi sinh còn cần luật #23. Đo FPS và chơi thử có thể bắt đầu trên bản ứng viên. Nếu bản đó đổi, phải xác định phép thử nào cần chạy lại.

**CPM cho phần còn lại, kịch bản đề xuất từ 30/12.** Một đơn vị là một ngày lịch có người làm. Giả định chốt APK và rà test độc lập mỗi việc 1 ngày, kiểm tra FPS và phản hồi mỗi việc 1 ngày sau khi xác nhận APK, nghiệm thu 1 ngày. Tính tiến từ 0 và tính lùi từ ngày hoàn tất sớm nhất.

| Issue | Trước | ES | EF | LS | LF | Dự trữ nội bộ |
|---|---|---:|---:|---:|---:|---:|
| #49 | — | 0 | 1 | 1 | 2 | 1 |
| #50 | — | 0 | 1 | 0 | 1 | 0 |
| #51 | #50 | 1 | 2 | 1 | 2 | 0 |
| #52 | #50 | 1 | 2 | 1 | 2 | 0 |
| #53 | #49–52 | 2 | 3 | 2 | 3 | 0 |

ES/EF là mốc bắt đầu/kết thúc sớm, LS/LF là mốc muộn. Hai đường găng giả định đi từ #50 qua #51 hoặc #52 đến #53. Tổng 3 ngày, dư 2 ngày lịch đến hạn nếu làm liên tục. Trung phụ trách cả hai nhánh. Nếu phải làm tuần tự, cần 4 ngày, dư 1 ngày. Với lịch chỉ làm 30–31/12, cả hai phương án đều thiếu thời gian.

**Hành động.** Ngày 30/12 Yến xác nhận quyền tải và bản dùng để đo, Trung đối chiếu #55. Ngày 31/12 cả nhóm đối chiếu #56, #57. Nếu thiếu người hoặc bản thay đổi, Hậu báo ngay cho Yến, xếp lại lịch kiểm tra và chốt người trực. Không bỏ kiểm thử hoặc gắn tag sớm. Nếu chưa đủ bằng chứng trước hạn, ghi chưa đạt ở #53 và mở [yêu cầu thay đổi](CHANGE-MANAGEMENT.md). Không tự dời hạn nộp.

Chưa có ba ước lượng lạc quan, khả dĩ nhất và bi quan cho từng việc. Khi người làm cung cấp, Hậu tính PERT bằng (O + 4M + P)/6 và cập nhật lại đường găng.
