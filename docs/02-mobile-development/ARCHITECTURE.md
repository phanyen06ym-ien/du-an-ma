# Kiến trúc M1

Sơ đồ lớp, trình tự và trạng thái nằm ở [UML/README.md](UML/README.md). File này chỉ nêu cách chia phần và lý do.

| Phần | Lớp | Thư mục trong `Assets/_Project` | Việc |
|---|---|---|---|
| Điều khiển | `PlayerMovement` | `Scripts/Gameplay` | Đọc action Move, đẩy Rigidbody |
| Nhân vật | `Fighter` | `Scripts/Gameplay` | Biết mình thuộc bên nào, về điểm xuất hiện |
| Vật lý | `FallDetector` | `Scripts/Physics` | Báo khi nhân vật chạm KillZone |
| Luật trận | `MatchManager`, `LifeSystem`, `MatchTimer`, `MatchRules` | `Scripts/Match` | Tính mạng, thời gian, thắng thua |
| Cấu hình | `MatchConfig` | `Settings/Match` | Số mạng, thời gian, thời gian chờ hồi sinh |
| Giao diện | `MatchHud`, `ResultScreen` | `Scripts/UI` | Hiển thị, nhận nút bấm |

Hiện mới có `PlayerMovement` (PR #22). Các lớp còn lại là thiết kế dự kiến.

## Nguyên tắc

- **Giao diện chỉ hiển thị.** `MatchHud` nghe sự kiện của `MatchManager`, không tự tính mạng hay thời gian.
- **Luật tách khỏi Unity.** `LifeSystem`, `MatchTimer` và `MatchRules` là lớp C# thường, kiểm thử được bằng EditMode mà không cần mở scene.
- **Số liệu nằm trong `MatchConfig`.** Đổi số mạng hay thời gian không phải sửa code.
- **Joystick không gọi thẳng vào nhân vật.** Joystick, phím WASD và tay cầm cùng đi vào action Move của Input System.
