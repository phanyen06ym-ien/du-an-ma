# Ca kiểm thử trận đấu

## M1

Dùng cùng bản build khi so sánh thiết bị. Kỳ vọng về luật lấy từ [GAME-RULES.md](../02-mobile-development/GAME-RULES.md), mã yêu cầu lấy từ [SRS.md](../02-mobile-development/SRS.md).

Cột cuối ghi kết quả trên Galaxy A23, bản 0.1.0 (2), ngày 29/12/2026, đã đối chiếu với video quay màn hình. Xem [cấu hình bản thử](DEVICE-TEST.md). Xem [test tự động](UNIT-TEST.md) để đối chiếu phần logic.

Gắn ảnh hoặc video và mã lỗi nếu kết quả khác kỳ vọng.

| Mã | Yêu cầu | Thao tác | Kỳ vọng | Trạng thái |
|---|---|---|---|---|
| TC01 | FR01, FR14 | Kéo joystick 4 hướng và chéo rồi thả | Đúng hướng, thả thì ngừng lệnh | Đạt · đủ 8 hướng, thả thì dừng |
| TC02 | FR02 | Đẩy khối thứ hai | Khối dịch chuyển, không xuyên sàn | Đạt · đẩy được, không xuyên sàn |
| TC03 | FR03 | Rơi khỏi sân một lần | Mất đúng 1 mạng | Đạt · cả hai bên, mỗi lần đúng 1 mạng |
| TC04 | FR04 | Rơi khỏi sân khi còn từ 2 mạng | Nhân vật xuất hiện lại trên sân và điều khiển được | Đạt · trở lại sân, điều khiển được |
| TC05 | FR05 | Bắt đầu trận mới | Hai bên đều có 3 mạng | Đạt · 3–3 khi mở game và khi chơi lại |
| TC06 | FR06 | Để đồng hồ chạy từ đầu tới hết | Bắt đầu ở 600 giây, dừng ở 0, không âm | Đạt · chạy tới 00:00 rồi dừng |
| TC07 | FR07, FR10 | Cho một bên rơi đủ 3 lần | Trận kết thúc, bên còn lại thắng | Đạt · Thắng 3–0 và Thua 0–3 |
| TC08 | FR08, FR10 | Để hết giờ hai lần: khác số mạng và bằng số mạng | Lần đầu bên nhiều mạng thắng, lần sau hòa | Đạt · hết giờ 3–2 hiện Thắng, hết giờ 2–2 hiện Hòa |
| TC09 | FR09 | Quan sát HUD trong lúc chơi và khi mất mạng | Số mạng và thời gian luôn hiện, cập nhật đúng | Đạt · hiện suốt trận, cập nhật khi mất mạng |
| TC10 | FR11 | Bấm chơi lại sau khi có kết quả | 3 mạng, 600 giây, hai bên về điểm xuất hiện | Đạt · 3–3, 10:00, đúng hai vị trí |
| TC11 | FR12 | Cho nhân vật rơi sau khi trận đã kết thúc | Số mạng, đồng hồ và kết quả không đổi | Đạt · người chơi rơi sau khi hiện Thắng, vẫn 2–0 và 08:52 |
| TC12 | FR13 | Di chuyển ra 4 góc sân | Camera bám theo, luôn thấy nhân vật và mép sân gần nhất | Đạt · luôn thấy nhân vật và mép sân gần nhất ở 4 phía, gồm góc dưới trái |
| TC13 | FR14, FR15 | Đang kéo joystick thì chuyển ứng dụng, rồi quay lại | Nhân vật không tự chạy, đồng hồ tạm dừng, game hỏi trước khi chơi tiếp | Đạt · rời game khi đang giữ cần, dừng ở 09:07, không tự chạy. Khóa máy cũng dừng |

Muốn thử nhanh TC06 và TC08, dùng bản build có thời gian trận ngắn hơn và ghi rõ trong kết quả. Vẫn phải chạy đủ 600 giây ít nhất một lần.

## M2 · Hết giờ khi chờ hồi sinh (M2-19a)

Dùng bản thử có thời gian chờ hồi sinh lớn hơn 0. Cho B mất hai mạng và hồi sinh xong, A còn đủ 3 mạng. Cho A rơi khi thời gian trận còn ngắn hơn thời gian chờ. Xác nhận A đã mất đúng một mạng và đang chờ trước khi đồng hồ về 0.

| Lượt | Tại thời điểm hết giờ | Kết quả mong đợi | Trạng thái |
|---|---|---|---|
| 1 | A là người chơi, còn 2 mạng và đang chờ. Máy B còn 1 mạng trên sân | HUD người chơi hiện Thắng | Chưa chạy |
| 2 | A là máy, còn 2 mạng và đang chờ. Người chơi B còn 1 mạng trên sân | HUD người chơi hiện Thua | Chưa chạy |
| 3 | Lặp lượt 1, đặt thời điểm hết chờ trùng bước hết giờ | A thắng, không xuất hiện lại | Chưa chạy |

Quay HUD từ trước lúc rơi đến sau thời gian chờ. Kiểm tra đồng hồ dừng ở 0, mạng giữ nguyên 2–1, chỉ hiện kết quả một lần. Bấm chơi lại và kiểm tra cả hai có 3 mạng, không còn lệnh hồi sinh cũ. Ghi mã build, thiết bị và video vào [báo cáo](TEST-REPORT.md).
