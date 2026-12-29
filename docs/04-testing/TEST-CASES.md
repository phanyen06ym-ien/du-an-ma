# Ca kiểm thử M1

Dùng cùng bản build khi so sánh thiết bị. Kỳ vọng về luật lấy từ [GAME-RULES.md](../02-mobile-development/GAME-RULES.md), mã yêu cầu lấy từ [SRS.md](../02-mobile-development/SRS.md).

Cột cuối ghi mức minh chứng trên Android theo [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54) và [báo cáo máy thật](DEVICE-TEST.md). “Chưa xác nhận” nghĩa là thiếu kết quả riêng cho kịch bản. Xem [test tự động](UNIT-TEST.md) để đối chiếu phần logic.

Gắn ảnh hoặc video và mã lỗi nếu kết quả khác kỳ vọng.

| Mã | Yêu cầu | Thao tác | Kỳ vọng | Trạng thái |
|---|---|---|---|---|
| TC01 | FR01, FR14 | Kéo joystick 4 hướng và chéo rồi thả | Đúng hướng, thả thì ngừng lệnh | Một phần · đã kéo, thiếu đủ hướng |
| TC02 | FR02 | Đẩy khối thứ hai | Khối dịch chuyển, không xuyên sàn | Một phần · đã đẩy, cần xác nhận không xuyên sàn |
| TC03 | FR03 | Rơi khỏi sân một lần | Mất đúng 1 mạng | Một phần · đã thấy mất mạng, cần đối chiếu từng lần |
| TC04 | FR04 | Rơi khỏi sân khi còn từ 2 mạng | Nhân vật xuất hiện lại trên sân và điều khiển được | Một phần · đã thấy hồi sinh |
| TC05 | FR05 | Bắt đầu trận mới | Hai bên đều có 3 mạng | Đạt khi chơi lại · 3–3 |
| TC06 | FR06 | Để đồng hồ chạy từ đầu tới hết | Bắt đầu ở 600 giây, dừng ở 0, không âm | Chưa xác nhận đủ 600 giây trên máy |
| TC07 | FR07, FR10 | Cho một bên rơi đủ 3 lần | Trận kết thúc, bên còn lại thắng | Có kết quả thắng 1–0, thiếu chuỗi ba lần rơi |
| TC08 | FR08, FR10 | Để hết giờ hai lần: khác số mạng và bằng số mạng | Lần đầu bên nhiều mạng thắng, lần sau hòa | Chưa xác nhận hai kịch bản trên máy |
| TC09 | FR09 | Quan sát HUD trong lúc chơi và khi mất mạng | Số mạng và thời gian luôn hiện, cập nhật đúng | Một phần · có ảnh HUD |
| TC10 | FR11 | Bấm chơi lại sau khi có kết quả | 3 mạng, 600 giây, hai bên về điểm xuất hiện | Đã về 3–3, 10:00, cần đối chiếu hai vị trí |
| TC11 | FR12 | Cho nhân vật rơi sau khi trận đã kết thúc | Số mạng, đồng hồ và kết quả không đổi | Chưa xác nhận trên máy |
| TC12 | FR13 | Di chuyển ra 4 góc sân | Camera bám theo, luôn thấy nhân vật và mép sân gần nhất | Chưa xác nhận đủ bốn góc |
| TC13 | FR14, FR15 | Đang kéo joystick thì chuyển ứng dụng, rồi quay lại | Nhân vật không tự chạy, đồng hồ tạm dừng, game hỏi trước khi chơi tiếp | Đạt trên A23 · dừng ở 09:25, tiếp tục và kéo mới |

Muốn thử nhanh TC06 và TC08, dùng bản build có thời gian trận ngắn hơn và ghi rõ trong kết quả. Vẫn phải chạy đủ 600 giây ít nhất một lần.
