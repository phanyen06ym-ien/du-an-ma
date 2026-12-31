# Đặc tả yêu cầu phần mềm

Tài liệu nêu những gì game phải làm được, viết sao cho mỗi yêu cầu đều kiểm tra được đạt hay không đạt. Bố cục dựa theo ISO/IEC/IEEE 29148:2018, rút gọn cho nhóm 3 người.

- **Người phụ trách:** Yến (Product Owner)
- **Issue:** #25

## 1. Giới thiệu

### 1.1 Mục đích

Dùng để lập trình, viết ca kiểm thử và nghiệm thu từng mốc. Người đọc là ba thành viên trong nhóm và giảng viên.

### 1.2 Phạm vi

Game đối kháng vật lý 3D trên Android, màn hình ngang. Bản đầu là trận offline giữa 1 người chơi và 1 máy. Chơi online không thuộc tài liệu này.

### 1.3 Thuật ngữ

| Từ | Nghĩa |
|---|---|
| Mạng | Số lần một bên được phép rơi sân hoặc hết HP, bắt đầu là 3 |
| HP | Máu của nhân vật trong một mạng, tối đa 100 |
| KillZone | Vùng dưới sàn, nhân vật chạm vào thì tính là rơi khỏi sân |
| HUD | Thông tin hiện trên màn hình trong trận |
| TBD | Chưa chốt, xem mục 7 |

### 1.4 Tài liệu liên quan

- [GAME-RULES.md](GAME-RULES.md): luật trận. Nếu hai tài liệu khác nhau thì theo file này.
- [GDD.md](GDD.md): thiết kế game.
- [TEST-CASES.md](../04-testing/TEST-CASES.md): ca kiểm thử.

## 2. Tổng quan sản phẩm

### 2.1 Bối cảnh

Game chạy độc lập trên điện thoại, không cần máy chủ hay tài khoản.

### 2.2 Chức năng chính

Điều khiển nhân vật, đẩy đối thủ, tính mạng và thời gian, báo kết quả, chơi lại.

### 2.3 Người dùng

Người chơi điện thoại, không cần kỹ năng đặc biệt, điều khiển bằng cảm ứng.

### 2.4 Giả định và phụ thuộc

- Điện thoại có màn hình cảm ứng và chạy được Unity 6.3.
- Yêu cầu FR03 đến FR12 chỉ có hiệu lực khi luật ở Issue #23 được duyệt.

## 3. Yêu cầu chức năng

**Ưu tiên:** Cao là bắt buộc để qua mốc. Vừa là nên có, thiếu vẫn qua mốc được.

**Cách kiểm:** T là chạy thử, D là trình diễn, I là xem xét.

### 3.1 Điều khiển và di chuyển

| Mã | Yêu cầu | Mốc | Ưu tiên | Cách kiểm | Ca |
|---|---|---|---|---|---|
| FR01 | Kéo joystick ảo thì nhân vật di chuyển theo đúng hướng kéo | M1 | Cao | T | TC01 |
| FR02 | Hai nhân vật va vào nhau thì đẩy được nhau, không xuyên qua nhau hay xuyên sàn | M1 | Cao | T | TC02 |
| FR13 | Camera bám theo người chơi từ trên cao, nhìn chéo | M1 | Cao | D | TC12 |
| FR14 | Thả joystick hoặc chuyển sang ứng dụng khác thì lệnh di chuyển về 0 | M1 | Cao | T | TC01, TC13 |

### 3.2 Luật trận

| Mã | Yêu cầu | Mốc | Ưu tiên | Cách kiểm | Ca |
|---|---|---|---|---|---|
| FR03 | Nhân vật chạm KillZone thì bên đó mất đúng 1 mạng | M1 | Cao | T | TC03 |
| FR04 | Mất mạng mà còn mạng thì nhân vật hồi sinh trên sân | M1 | Cao | T | TC04 |
| FR05 | Bắt đầu trận, mỗi bên có 3 mạng | M1 | Cao | T | TC05 |
| FR06 | Đồng hồ đếm ngược từ 600 giây và không xuống dưới 0 | M1 | Cao | T | TC06 |
| FR07 | Một bên hết mạng thì trận kết thúc, bên còn lại thắng | M1 | Cao | T | TC07 |
| FR08 | Hết giờ thì so số mạng còn lại kể cả bên đang chờ hồi sinh. Bên nhiều mạng hơn thắng, bằng mạng thì hòa ở M1 | M1 | Cao | T | TC08 |
| FR12 | Trận đã kết thúc thì không trừ thêm mạng và đồng hồ dừng | M1 | Cao | T | TC11 |
| FR16 | Mỗi mạng bắt đầu với 100 HP, HP không xuống dưới 0 | M2 | Cao | T | M2-16 |
| FR17 | HP về 0 thì mất đúng 1 mạng, còn mạng thì hồi sinh với 100 HP | M2 | Cao | T | M2-17 |
| FR18 | Một đòn đánh chỉ trừ HP một lần | M2 | Cao | T | M2-18 |
| FR19 | Hết giờ mà bằng mạng thì bên nhiều HP hơn thắng, bằng HP thì hòa | M2 | Cao | T | M2-19 |

Từ M2, FR19 thay phần "bằng mạng thì hòa" của FR08.

### 3.3 Giao diện

| Mã | Yêu cầu | Mốc | Ưu tiên | Cách kiểm | Ca |
|---|---|---|---|---|---|
| FR09 | Trong trận luôn hiện số mạng của hai bên và thời gian còn lại | M1 | Cao | D | TC09 |
| FR10 | Hết trận hiện đúng một kết quả: thắng, thua hoặc hòa | M1 | Cao | T | TC07, TC08 |
| FR11 | Bấm chơi lại thì mạng, đồng hồ và vị trí trở về như đầu trận | M1 | Cao | T | TC10 |
| FR20 | Trong trận hiện HP của hai bên | M2 | Cao | D | M2-20 |

### 3.4 Đối thủ và ứng dụng

| Mã | Yêu cầu | Mốc | Ưu tiên | Cách kiểm | Ca |
|---|---|---|---|---|---|
| FR15 | Rời ứng dụng giữa trận thì đồng hồ tạm dừng, quay lại thì hỏi trước khi chơi tiếp | M1 | Vừa | T | TC13 |
| FR21 | Máy tiếp cận, đấm trong tầm, đẩy và tránh mép theo cùng luật với người chơi | M2 | Cao | D | M2-21 |
| FR22 | Lưu âm lượng và độ nhạy, mở lại game vẫn còn | M3 | Vừa | T | Viết ở M3 |

## 4. Yêu cầu phi chức năng

Nhóm theo các đặc tính chất lượng của ISO/IEC 25010:2023. Số có ghi "đề xuất" lấy từ [QUALITY-PLAN.md](../01-project-management/QUALITY-PLAN.md) và chưa được nhóm chốt.

| Mã | Đặc tính | Yêu cầu | Mốc | Cách kiểm |
|---|---|---|---|---|
| NFR01 | Hiệu năng | Galaxy A23 cần trung bình ít nhất 30 FPS. Mục tiêu tối ưu là 45 FPS. Giới hạn bản thử là 60 FPS | M1 đo, M4 đạt | T, theo [PERFORMANCE-TEST.md](../04-testing/PERFORMANCE-TEST.md) |
| NFR02 | Hiệu năng | Giới hạn RAM và dung lượng APK: TBD | M4 | T |
| NFR03 | Độ tin cậy | Chơi 10 trận liên tiếp không bị thoát game (đề xuất) | M4 | T |
| NFR04 | Tương thích | Cài và chạy được trên Android 7.1 (API 25) trở lên, chip ARM64 | M1 trên Android 12, M4 trên Android 7.1 | T |
| NFR05 | Khả năng tương tác | Game luôn nằm ngang, kể cả khi cầm dọc điện thoại | M1 | T |
| NFR06 | Khả năng tương tác | Joystick, số mạng, đồng hồ nằm trong vùng an toàn trên ít nhất 2 tỷ lệ màn hình | M1 | D |
| NFR07 | Bảo trì | Phần tính mạng và thời gian kiểm thử được bằng EditMode, không cần mở scene | M1 | T |
| NFR08 | Bảo mật | Không thu thập dữ liệu cá nhân, không để khóa hay mật khẩu trong repo | Mọi mốc | I |

## 5. Ràng buộc

- Unity 6000.3.30f1, URP 17.3.0, Input System 1.20.1, giữ nguyên `manifest.json` và `packages-lock.json`.
- Code, asset và nhánh Git theo [CONTRIBUTING.md](../../CONTRIBUTING.md).
- Asset bên ngoài phải có giấy phép cho dùng và phân phối.

## 6. Kiểm chứng

- Một yêu cầu đạt khi mọi ca kiểm thử nối với nó đều đạt trên bản build Android của mốc đó.
- Kết quả ghi vào [TEST-REPORT.md](../04-testing/TEST-REPORT.md), kèm commit, thiết bị và minh chứng.
- Qua mốc khi mọi yêu cầu ưu tiên Cao của mốc đó đều đạt.
- Thêm, bỏ hoặc đổi yêu cầu thì mở Issue `change-request`. Mã đã bỏ không dùng lại.

## 7. Danh sách TBD

| Mã | Còn thiếu | Cần trước |
|---|---|---|
| FR04 | Thời gian chờ và bảo vệ khi hồi sinh | Khi làm phần mất mạng của M1 |
| NFR02 | Giới hạn RAM và dung lượng APK | Bắt đầu M4 |
| NFR03 | Có giữ mức 10 trận không | Bắt đầu M4 |

## 8. Kiểm chứng M2 · #64

Áp dụng [luật trận](GAME-RULES.md) cho cả hai bên. Đây là ca thiết kế, chưa có kết quả chạy. Đối chiếu số liệu HUD với trạng thái trận và lưu video trên Android.

| Ca | Yêu cầu | Thao tác | Kết quả mong đợi |
|---|---|---|---|
| M2-16 | FR16 | Bắt đầu, gây sát thương vượt HP còn lại | Ban đầu 100 HP, giá trị nhỏ nhất là 0 |
| M2-17 | FR17 | Cho bên còn 2 mạng hết HP rồi chạm KillZone trước hồi sinh | Còn 1 mạng, xuất hiện lại với 100 HP. Lặp lại ở mạng cuối thì kết thúc |
| M2-18 | FR18 | Một cú đấm chạm hai collider trong nhiều bước vật lý | Chỉ một lần trừ sát thương, đòn kế tiếp được tính riêng |
| M2-19 | FR19 | Hết 600 giây ở 2–1 mạng, rồi 2–2 với HP 40–60 và 60–60 | Bên thứ nhất thắng, bên thứ hai thắng, hòa theo thứ tự |
| M2-19a | FR08, FR10, FR19 | A vừa mất một mạng, còn 2 và đang chờ hồi sinh. B còn 1 mạng, đang trên sân. Để đồng hồ về 0 rồi đảo vai | Bên còn 2 mạng thắng ngay trong cả hai lượt. Không hồi sinh muộn hay đổi kết quả. Xem [ca kiểm thử](../04-testing/TEST-CASES.md) |
| M2-20 | FR20 | Lần lượt đánh mỗi bên, sau đó hồi sinh | Chỉ thanh bên trúng giảm, thanh của bên hồi sinh trở về đầy |
| M2-21 | FR21 | Đứng yên giữa sân, cho máy từ xa tới gần. Đặt máy hướng ra từng cạnh, không tác động lực ngoài | Khoảng cách giảm, máy đấm trong tầm và đẩy khi va chạm. Ở cả bốn cạnh máy đổi hướng trước khi rơi. Lặp M2-16 đến M2-19 cho máy |
