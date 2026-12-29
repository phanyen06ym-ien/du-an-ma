# Ca kiểm thử M1

Dùng cùng bản build khi so sánh thiết bị. Kỳ vọng về luật lấy từ [GAME-RULES.md](../02-mobile-development/GAME-RULES.md), mã yêu cầu lấy từ [SRS.md](../02-mobile-development/SRS.md).

Cột cuối ghi kết quả trên Galaxy A23, bản 0.1.0 (2), ngày 29/12/2026, đã đối chiếu với video quay màn hình. Xem [cấu hình bản thử](DEVICE-TEST.md). “Một phần” nghĩa là video còn thiếu một bước của ca. Xem [test tự động](UNIT-TEST.md) để đối chiếu phần logic.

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
| TC08 | FR08, FR10 | Để hết giờ hai lần: khác số mạng và bằng số mạng | Lần đầu bên nhiều mạng thắng, lần sau hòa | Một phần · hết giờ 2–2 hiện Hòa. Chưa có lượt hết giờ khác số mạng |
| TC09 | FR09 | Quan sát HUD trong lúc chơi và khi mất mạng | Số mạng và thời gian luôn hiện, cập nhật đúng | Đạt · hiện suốt trận, cập nhật khi mất mạng |
| TC10 | FR11 | Bấm chơi lại sau khi có kết quả | 3 mạng, 600 giây, hai bên về điểm xuất hiện | Đạt · 3–3, 10:00, đúng hai vị trí |
| TC11 | FR12 | Cho nhân vật rơi sau khi trận đã kết thúc | Số mạng, đồng hồ và kết quả không đổi | Một phần · sau khi thắng, số liệu đứng yên khoảng 5 giây. Chưa có cú rơi sau kết thúc |
| TC12 | FR13 | Di chuyển ra 4 góc sân | Camera bám theo, luôn thấy nhân vật và mép sân gần nhất | Một phần · tốt ở cả 4 cạnh. Chưa thấy rõ góc dưới trái |
| TC13 | FR14, FR15 | Đang kéo joystick thì chuyển ứng dụng, rồi quay lại | Nhân vật không tự chạy, đồng hồ tạm dừng, game hỏi trước khi chơi tiếp | Một phần · tạm dừng và khóa máy đúng, nhưng đã thả cần trước khi rời game. Bản 0.1.0 (1) từng đạt đủ khi đang kéo |

## Phần chưa thử đủ

Ngày 29/12/2026 Yến quyết định không quay bù bốn ca “Một phần” trước khi mở PR. Phần thiếu đã có test tự động đạt trên cùng commit, nhưng test trong Editor không thay thế kết quả trên điện thoại.

| Ca | Thiếu trên máy | Test tự động liên quan |
|---|---|---|
| TC08 | Hết giờ khi 3–2 | HetGio_BenNhieuMangHonThang |
| TC11 | Rơi sau khi trận kết thúc | HetMang_DungDongHoVaKhongTruMangSauKetThuc |
| TC12 | Góc dưới trái | Không có, cần xem bằng mắt |
| TC13 | Rời game khi đang giữ cần | MatTieuDiem_BoDragCuVaNhanLanChamMoi, TamNgung_BoDragCuVaNhanLanChamMoi |

Muốn thử nhanh TC06 và TC08, dùng bản build có thời gian trận ngắn hơn và ghi rõ trong kết quả. Vẫn phải chạy đủ 600 giây ít nhất một lần.
