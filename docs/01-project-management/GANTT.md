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

Nhóm duyệt cách rút này khi review PR của Issue #29.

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

## 4. Lịch chi tiết M1

| Sprint | Gói việc |
|---|---|
| 1 | 1.1.1, 1.1.2, 1.2.1, 1.2.2, 1.3.1, 1.4.2 |
| 2 | 1.3.2, 1.4.1, 1.4.3, 1.4.4, 1.4.5, 1.5.1 đến 1.5.5 |

**Sprint 2 chỉ có 1 tuần, có ngày nghỉ 01/01, mà phải làm phần lớn luật trận.** Để kịp:

- Merge #11 và #9 trước 27/12, vì hầu hết việc của Sprint 2 cần hai phần này.
- Làm 1.4.2 (đồng hồ) ngay trong Sprint 1 vì không phụ thuộc việc nào.
- Nếu ngày 31/12 vẫn chưa có APK chơi trọn trận, dời 1.4.5 (ưu tiên Vừa) sang M2.

## 5. Khi bị trễ (đề xuất)

1. Hậu ghi tuần thực tế và lý do vào bảng dưới ở cuối mỗi Sprint.
2. Trễ dưới 1 tuần: bỏ bớt việc ưu tiên Vừa của mốc đó.
3. Trễ từ 1 tuần: họp cả nhóm, bớt tính năng. Không dời hạn nộp, không bỏ kiểm thử.

Lịch này không có thời gian cho chơi online. Muốn làm online thì phải bỏ bớt việc khác.

| Sprint | Ngày xong thực tế | Lệch | Lý do và cách xử lý |
|---|---|---|---|
| | | | |
