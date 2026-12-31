# Luật trận đấu

Đây là nơi duy nhất ghi luật trận. Tài liệu khác chỉ dẫn link về đây. Muốn đổi luật thì mở Issue `change-request` theo [CHANGE-MANAGEMENT.md](../01-project-management/CHANGE-MANAGEMENT.md).

Quyết định ghi tại Issue #23, có hiệu lực khi PR của Issue này được merge.

## 1. Thông số

| Thông số | Giá trị | Áp dụng từ |
|---|---|---|
| Số bên trong trận | 2: một người chơi và một máy, chơi offline | Bản đầu |
| Số mạng mỗi bên | 3 | M1 |
| Thời gian tối đa | 600 giây | M1 |
| HP mỗi mạng | 100 | M2 |

## 2. Mất mạng

Một bên mất đúng 1 mạng khi:

- **Rơi khỏi sân:** nhân vật chạm vùng KillZone dưới sàn (M1).
- **HP về 0** (M2).

Sau khi mất mạng:

- Còn mạng: hồi sinh trên sân. Từ M2, hồi sinh với 100 HP.
- Hết mạng: trận kết thúc.

Mỗi lần mất mạng chỉ tính một lần. Nhân vật hết HP rồi rơi khỏi sân trước khi hồi sinh vẫn chỉ mất 1 mạng.

## 3. Kết thúc trận

| Tình huống | Kết quả |
|---|---|
| Một bên hết mạng | Bên còn lại thắng |
| Hết 600 giây, số mạng khác nhau | Bên nhiều mạng hơn thắng |
| Hết 600 giây, bằng mạng, HP khác nhau (M2) | Bên nhiều HP hơn thắng |
| Hết 600 giây, bằng mạng, bằng HP | Hòa |
| Hai bên mất mạng cuối cùng lúc | Hòa (đề xuất, nhóm xác nhận khi review) |

**Hết giờ trong lúc chờ hồi sinh.** Đồng hồ trận vẫn chạy. Khi về 0, tính các lần mất mạng hợp lệ của bước hiện tại đúng một lần rồi so số mạng còn lại của cả hai bên. Nhân vật đang chờ vẫn được tính đủ mạng còn lại. Việc có mặt trên sân không quyết định thắng thua. Chỉ so HP khi bằng mạng từ M2. Nếu đồng hồ trận và thời gian chờ cùng hết, chốt kết quả trước khi hồi sinh. Hủy hồi sinh đang chờ và không phát kết quả lần hai.

Ví dụ, A vừa rơi từ 3 xuống 2 mạng và đang chờ trở lại sân. B còn 1 mạng và vẫn đứng trên sân. Khi hết giờ, **A thắng 2–1**, bất kể HP của B.

Ở M1 chưa có HP nên hết giờ mà bằng mạng là hòa.

Khi trận đã kết thúc, không trừ thêm mạng, không trừ HP và đồng hồ dừng.

## 4. Các trạng thái của trận

```mermaid
stateDiagram-v2
    [*] --> DangDau: Bắt đầu, mỗi bên 3 mạng
    DangDau --> HoiSinh: Rơi sân hoặc hết HP, còn mạng
    HoiSinh --> DangDau: Về điểm xuất hiện
    DangDau --> KetThuc: Một bên hết mạng
    DangDau --> KetThuc: Hết 600 giây
    HoiSinh --> KetThuc: Hết 600 giây
    KetThuc --> DangDau: Chơi lại
    KetThuc --> [*]: Thoát
```

## 5. Chưa chốt

| Câu hỏi | Cần chốt trước |
|---|---|
| Chờ bao lâu thì hồi sinh? | Khi làm phần mất mạng của M1 |
| Vừa hồi sinh có được miễn sát thương hay miễn bị đẩy không, bao lâu? | Khi làm phần mất mạng của M1 |
| Hồi sinh ở điểm nào nếu đối thủ đang đứng gần đó? | Khi làm phần mất mạng của M1 |
| Mỗi đòn đánh trừ bao nhiêu HP? | M2 |
| Luật mất kết nối khi chơi online | Khi quyết định làm online, trước M3 |
