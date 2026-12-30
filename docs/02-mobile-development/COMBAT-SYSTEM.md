# Hệ thống đối kháng

M1 thử đẩy bằng va chạm. M2 đề xuất thêm đấm, sát thương và hồi chiêu. Túm và ném chờ duyệt phạm vi.

Kiểm tra một đòn không gây sát thương lặp trên nhiều collider, HP không âm và không nhận đòn sau khi trận kết thúc.

## Đòn đánh M2 · #66

Người và máy dùng chung cấu hình tầm, sát thương, thời gian chuẩn bị, cửa sổ trúng và hồi chiêu. Chỉ nhận lệnh khi đang đấu và nhân vật sẵn sàng. Giữ joystick bằng một ngón, ngón khác bấm đấm. Lấy hướng nhìn khi bắt đầu đòn để tránh tự bám mục tiêu.

- Mỗi lần ra đòn cấp một mã mới. Trong cửa sổ trúng, bỏ qua chính mình và gom collider theo đấu sĩ. Chỉ xử lý cặp mã đòn và mục tiêu một lần.
- Chặn HP ở 0. Khi còn HP, đẩy theo hướng từ người đánh tới mục tiêu trên mặt sân. Nếu hai tâm trùng nhau, dùng hướng đánh. Va chạm thân thông thường chỉ đẩy.
- Hết HP và rơi cùng đi qua một thao tác mất mạng. Khóa lượt sống trước khi cập nhật mạng, bỏ sự kiện cũ kể cả khi vừa hồi sinh. Xóa lực dư và đóng hitbox khi hồi sinh hoặc kết thúc.

Độ lớn lực theo [phép thử vật lý](RAGDOLL.md). Sát thương mỗi đòn vẫn chờ cân chỉnh theo [luật trận](GAME-RULES.md).
