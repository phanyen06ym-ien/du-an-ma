# Thử nghiệm nhân vật vật lý

Dùng scene riêng so sánh thân đơn giản với mô hình có Rigidbody và Configurable Joint. Thử đứng yên, va chạm và đứng dậy.

Đo cùng thiết bị với một rồi hai nhân vật. Ghi FPS, độ rung và lỗi xuyên sàn để quyết định giải pháp M2.

## Phương án M2 · #66

### Điều khiển

Chuẩn hóa độ dài đầu vào tối đa 1 để đi chéo không nhanh hơn. Chiếu hướng cần lên mặt sân theo camera. Mỗi bước vật lý, tiến vận tốc chủ động về vận tốc đích tối đa gia tốc nhân bước thời gian. Khi thả cần, dùng tốc độ hãm riêng và giữ hướng nhìn cuối. Giới hạn góc xoay mỗi bước để đổi hướng không giật. Giữ thành phần vận tốc dọc và xung lực từ đòn đánh.

| Phương án | Cách giữ thăng bằng | Điểm cần kiểm chứng |
|---|---|---|
| Thân đơn | Collider gốc chịu lực, nghiêng phần hiển thị theo gia tốc rồi kéo về thẳng | Dễ tinh chỉnh, có thể thiếu phản ứng ở tay và vai |
| Hybrid | Gốc điều khiển khi bước đi, khớp thân trên giảm độ cứng lúc trúng đòn | Chuyển quyền điều khiển có thể gây giật và tăng tải |

Khi trúng đòn, tạm giảm điều khiển và cho thân nghiêng theo xung lực. Khi còn trên sàn và tốc độ góc xuống dưới ngưỡng thử, căn gốc theo hông, tăng dần độ cứng rồi trả điều khiển. Mỗi xương chỉ do một nguồn điều khiển tại một thời điểm. Nếu chạm KillZone, hủy phục hồi và chuyển sang mất mạng.

### Phép thử trên Galaxy A23

1. Giữ nguyên scene, vị trí, khối lượng, bước vật lý và cấu hình đồ họa. Lấy J là xung lực chuẩn của bản thử, ghi giá trị thực và đơn vị N·s trước khi chạy.
2. Với mỗi phương án, thử 1 và 2 nhân vật ở J và 1,5J. Lặp mỗi tổ hợp 3 lần, mỗi lần 60 giây gồm đứng yên, đổi hướng, va chạm và phục hồi. Với một nhân vật, phát xung lực từ bộ thử tại cùng điểm.
3. Ghi mã build, FPS trung bình, quãng trượt, thời gian lấy lại điều khiển, số lần rung kéo dài, xuyên sàn và phản hồi người thử. Lưu video cùng [báo cáo](../04-testing/TEST-REPORT.md).
4. Đặt giới hạn thử nghiệm 60 FPS cho cả hai phương án theo [quy trình đo](../04-testing/PERFORMANCE-TEST.md) trước khi chạy. Mỗi mức lực với hai nhân vật cần đủ ba lượt trung bình từ 30 FPS trở lên. Mục tiêu tối ưu là 45 FPS. Không yêu cầu đạt 60 FPS.
5. Loại phương án xuyên sàn, kẹt điều khiển hoặc dưới ngưỡng tối thiểu. Nếu cả hai đạt, ưu tiên phương án đạt 45 FPS ổn định hơn. Khi hiệu năng tương đương, chọn hybrid nếu người thử nhận biết hướng đánh tốt hơn, nếu không thì giữ thân đơn. Nếu cả hai đều không đạt, sửa và đo lại.

Chưa có số đo M2. Ghi quyết định sau thử nghiệm ở WBS 2.2.
