# Kiểm thử tự động M1

Unity 6000.3.30f1 trên Windows · [develop tại 4b23ae4](https://github.com/phanyen06ym-ien/du-an-ma/commit/4b23ae4) · 29/12/2026. Lần chạy sau khi gộp #55–57 trên bản sao riêng, chế độ batchmode, nographics.

| Bộ kiểm thử | Đạt | Trượt | Bỏ qua | Phạm vi |
|---|---:|---:|---:|---|
| [EditMode](../../Assets/_Project/Tests/EditMode) | 86 | 0 | 0 | Fighter, FallDetector, LifeSystem, MatchConfig, MatchTimer, MatchRules và MatchManager |
| [PlayMode](../../Assets/_Project/Tests/PlayMode) | 9 | 0 | 0 | Joystick, HUD, tạm dừng và scene Prototype |
| Tổng | 95 | 0 | 0 | Hai bộ chạy riêng trong Editor |

Chạy lại ngày 29/12/2026 trên commit ứng viên `88f2554`. Kết quả vẫn 86/86 EditMode và 9/9 PlayMode.

## Cách chạy lại

1. Ghi SHA của mã cần kiểm tra và các thay đổi chưa commit. Mở bằng đúng phiên bản trong [ProjectVersion.txt](../../ProjectSettings/ProjectVersion.txt).
2. Trong Unity, mở Window → General → Test Runner. Chọn EditMode, Run All, lưu XML rồi lặp lại với PlayMode.
3. So số ca đạt, trượt, bỏ qua với từng bộ. Nếu số lượng thay đổi, ghi tên test được thêm hoặc bỏ. Khi lỗi, giữ tên ca, thông báo, log, mã nguồn và kết quả chạy lại.
4. Cập nhật [báo cáo](TEST-REPORT.md) với đúng bản chạy. Giữ [kết quả lịch sử #49](M1-evidence/EDITMODE-49.md) riêng để truy vết lần bổ sung kiểm tra đồng hồ.

## Đọc kết quả

- Khi mất mạng cuối sát hạn, kiểm tra cả kết quả, số lần phát MatchEnded và thời gian còn lại sau hai bước cập nhật. Trận đã kết thúc thì đồng hồ phải đứng yên.
- Kiểm thử đủ 600 giây bằng bước vật lý mô phỏng xác nhận logic thời gian. Trên điện thoại vẫn cần quan sát một trận đủ thời lượng theo [TC06](TEST-CASES.md).
- PrototypeSceneTests đưa đối thủ vào KillZone và bấm chơi lại. Đánh giá thao tác đẩy, cảm giác va chạm và vùng an toàn cần [thiết bị thật](DEVICE-TEST.md).
- Bài toán 100 HP thuộc M2. M1 dùng 3 mạng mỗi bên.
