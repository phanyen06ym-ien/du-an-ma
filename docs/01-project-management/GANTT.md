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
| 1.5.1 | 28/12 → 03/01 | 28/12 | 29/12 | 29/12 | 1 | -5 |
| 1.5.2 | 28/12 → 03/01 | 28/12 | 28/12 | 29/12 | 2 | -5 |
| 1.5.3 | 28/12 → 03/01 | 28/12 | 29/12 | 29/12 | 1 | -5 |
| 1.5.4 | 28/12 → 03/01 | 28/12 | 29/12 | 29/12 | 1 | -5 |
| 1.5.5 | 28/12 → 03/01 | 28/12 | 30/12 | 30/12 | 1 | -4 |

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

**Cập nhật cuối ngày 29/12/2026.** #54, #55, #56 và #57 đã gộp. Ba công việc kiểm tra #49, #51, #52 kết thúc sớm 5 ngày so với cuối Sprint. [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52) yêu cầu tối thiểu một người chơi trên điện thoại. Phản hồi giả lập được ghi riêng.

| Việc còn lại | Điều kiện | Dự kiến | Người chốt |
|---|---|---|---|
| [#53](https://github.com/phanyen06ym-ien/du-an-ma/issues/53) · WBS 1.5.5 | #42 và #49–52 đã đóng. Đối chiếu mã nguồn với APK, kết quả kiểm tra, nhận xét và phần hoãn | 1 ngày làm việc nếu đủ bằng chứng | Yến |

**Cập nhật 30/12/2026.** Yến đã nghiệm thu M1 đạt, không còn việc nào của M1. Đoạn dưới là dự báo lập ngày 29/12.

Trong mạng công việc còn lại chỉ có #53. Nếu có đủ minh chứng và nhóm làm ngày 30/12 thì có thể ra quyết định cuối ngày đó, còn 4 ngày lịch đến 03/01. Đây là kịch bản dự kiến. Nếu phải dựng APK mới, Hậu xếp lại lịch cài, đo và thử lại phần bị ảnh hưởng trước khi tính ngày hoàn tất. Nếu thiếu bằng chứng, ghi rõ ở #53 và xử lý theo [quy trình thay đổi](CHANGE-MANAGEMENT.md).

## 6. Đường găng và thời gian dự trữ

Cách tính theo chương III môn Quản lý dự án. Tính xuôi EF = ES + thời lượng, tính ngược LS = LF − thời lượng, dự trữ = LS − ES. Ngày kết thúc tính cả ngày cuối. Tuần nghỉ Tết không tính vào thời lượng.

| Sprint | Số ngày | ES sớm nhất | EF sớm nhất | LS muộn nhất | LF muộn nhất | Dự trữ (ngày) |
|---|---:|---|---|---|---|---:|
| 1 | 14 | 14/12 | 27/12 | 18/12 | 31/12 | 4 |
| 2 | 7 | 28/12 | 03/01 | 01/01 | 07/01 | 4 |
| 3 | 14 | 04/01 | 17/01 | 08/01 | 21/01 | 4 |
| 4 | 7 | 18/01 | 24/01 | 22/01 | 28/01 | 4 |
| 5 | 7 | 25/01 | 31/01 | 29/01 | 11/02 | 4 |
| 6 | 14 | 08/02 | 21/02 | 12/02 | 25/02 | 4 |
| 7 | 7 | 22/02 | 28/02 | 26/02 | 04/03 | 4 |
| 8 | 7 | 01/03 | 07/03 | 05/03 | 11/03 | 4 |
| 9 | 7 | 08/03 | 14/03 | 12/03 | 18/03 | 4 |

Chín Sprint nối tiếp theo quan hệ kết thúc rồi mới bắt đầu, nên cả chuỗi là đường găng. **4 ngày dự trữ là phần dùng chung của cả dự án**, không phải mỗi Sprint có riêng 4 ngày. Sprint nào trễ 1 ngày thì các Sprint sau còn 3 ngày.

Trong M1, sơ đồ ở mục 5 đã có thứ tự nhưng 16 gói chưa có ước lượng thời lượng. Vì vậy chưa kết luận được đường găng ở mức gói việc.

### Ước lượng trước Sprint 3

Mỗi người nhận gói ghi ba số giờ gồm lạc quan (O), khả năng cao nhất (M) và bi quan (P). Giờ dự kiến theo PERT là (O + 4M + P) / 6. Nhóm điền tại Sprint Planning ngày 04/01, không suy từ ngày mở issue của M1.

| WBS | Người ước lượng | Cần xong trước | O | M | P | Dự kiến |
|---|---|---|---|---|---|---|
| 2.1 Nhân vật | — | — | — | — | — | — |
| 2.2 Thử nghiệm ragdoll | — | — | — | — | — | — |
| 2.3 HP và đấm | — | — | — | — | — | — |
| 2.4 Máy đối thủ | — | — | — | — | — | — |
| 2.5 Âm thanh | — | — | — | — | — | — |
| 2.6 Giao diện trận | — | — | — | — | — | — |
| 2.7 Tích hợp và nghiệm thu | — | 2.1 đến 2.6 | — | — | — | — |

### Khi cần rút ngắn lịch

| Cách | Áp dụng cho nhóm | Đánh đổi |
|---|---|---|
| Giảm phạm vi | Bỏ bớt gói ưu tiên Vừa của mốc đó | Phải qua [quản lý thay đổi](CHANGE-MANAGEMENT.md) |
| Dồn lực (crashing) | Người đang rảnh hỗ trợ gói trên đường găng, tối đa 2 người mỗi issue | Tăng giờ công, cập nhật [dự toán](COST-PLAN.md) |
| Làm song song (fast tracking) | Bắt đầu gói sau trên bản ứng viên khi gói trước chưa gộp | Có thể phải làm lại, ghi vào [sổ rủi ro](RISK-REGISTER.md) |

Rút ngắn gói ngoài đường găng không làm dự án xong sớm hơn.

## Lịch thực hiện M2 · #67

Ngày trong tháng 01/2027, tính cả hai đầu. Đây là lịch đề xuất theo [STT trong WBS](WBS.md), chưa phải số giờ PERT đã xác nhận. Các gói có thể chạy song song, từng đầu ra vẫn phải đủ phụ thuộc trước khi bàn giao.

| Gói | 04–10/01 | 11–17/01 | 18–24/01 | Mốc kiểm tra |
|---|---|---|---|---|
| 2.0 | 04–05 | | | Khóa phạm vi FR21 |
| 2.1 | 05–10 | 11–12 | | Prefab và sân dùng được |
| 2.2 | 06–10 | 11–14 | | So lực và chọn cấu hình |
| 2.3 | 06–10 | 11–14 | | Kiểm tra trừ mạng một lần |
| 2.4 | 09–10 | 11–16 | | Máy tránh mép và đánh |
| 2.5, 2.6 | | 11–17 | | Nghe và thấy phản hồi khi đánh |
| 2.7 | | 15–17 | 18–24 | Unit test → tích hợp 18 → APK 19 → A23 20–21 → sửa và thử lại 22 → quyết định M3 ngày 23 → nghiệm thu 24 |

Nếu thử nghiệm 2.2 trễ ngày 14, dùng thân đơn để tích hợp và tiếp tục đo riêng. Nếu ca mất mạng hoặc kết thúc sai, hoãn tag và báo Yến đánh giá lại lịch.
