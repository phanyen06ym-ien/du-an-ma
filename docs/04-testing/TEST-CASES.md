# Ca kiểm thử M1

Dùng cùng bản build khi so sánh thiết bị. Kỳ vọng về luật lấy từ [GAME-RULES.md](../02-mobile-development/GAME-RULES.md), mã yêu cầu lấy từ [SRS.md](../02-mobile-development/SRS.md).

Gắn ảnh hoặc video và mã lỗi nếu kết quả khác kỳ vọng.

| Mã | Yêu cầu | Thao tác | Kỳ vọng | Trạng thái |
|---|---|---|---|---|
| TC01 | FR01, FR14 | Kéo joystick 4 hướng và chéo rồi thả | Đúng hướng, thả thì ngừng lệnh | Chưa chạy |
| TC02 | FR02 | Đẩy khối thứ hai | Khối dịch chuyển, không xuyên sàn | Chưa chạy |
| TC03 | FR03 | Rơi khỏi sân một lần | Mất đúng 1 mạng | Chưa chạy |
| TC04 | FR04 | Rơi khỏi sân khi còn từ 2 mạng | Nhân vật xuất hiện lại trên sân và điều khiển được | Chưa chạy |
| TC05 | FR05 | Bắt đầu trận mới | Hai bên đều có 3 mạng | Chưa chạy |
| TC06 | FR06 | Để đồng hồ chạy từ đầu tới hết | Bắt đầu ở 600 giây, dừng ở 0, không âm | Chưa chạy |
| TC07 | FR07, FR10 | Cho một bên rơi đủ 3 lần | Trận kết thúc, bên còn lại thắng | Chưa chạy |
| TC08 | FR08, FR10 | Để hết giờ hai lần: khác số mạng và bằng số mạng | Lần đầu bên nhiều mạng thắng, lần sau hòa | Chưa chạy |
| TC09 | FR09 | Quan sát HUD trong lúc chơi và khi mất mạng | Số mạng và thời gian luôn hiện, cập nhật đúng | Chưa chạy |
| TC10 | FR11 | Bấm chơi lại sau khi có kết quả | 3 mạng, 600 giây, hai bên về điểm xuất hiện | Chưa chạy |
| TC11 | FR12 | Cho nhân vật rơi sau khi trận đã kết thúc | Số mạng, đồng hồ và kết quả không đổi | Chưa chạy |
| TC12 | FR13 | Di chuyển ra 4 góc sân | Camera bám theo, luôn thấy nhân vật và mép sân gần nhất | Chưa chạy |
| TC13 | FR14, FR15 | Đang kéo joystick thì chuyển ứng dụng, rồi quay lại | Nhân vật không tự chạy, đồng hồ tạm dừng, game hỏi trước khi chơi tiếp | Chưa chạy |

Muốn thử nhanh TC06 và TC08, dùng bản build có thời gian trận ngắn hơn và ghi rõ trong kết quả. Vẫn phải chạy đủ 600 giây ít nhất một lần.
