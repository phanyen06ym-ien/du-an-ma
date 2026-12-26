# Kiến trúc M1

Sơ đồ lớp, trình tự và trạng thái nằm ở [UML/README.md](UML/README.md). File này chỉ nêu cách chia phần và lý do.

| Phần | Lớp | Thư mục trong `Assets/_Project` | Việc |
|---|---|---|---|
| Điều khiển | `PlayerMovement` | `Scripts/Gameplay` | Đọc action Move, đẩy Rigidbody |
| Nhân vật | `Fighter` | `Scripts/Gameplay` | Biết mình thuộc bên nào, về điểm xuất hiện |
| Vật lý | `FallDetector` | `Scripts/Physics` | Báo khi nhân vật chạm KillZone |
| Luật trận | `MatchManager`, `LifeSystem`, `MatchTimer`, `MatchClock`, `MatchRules` | `Scripts/Match` | Tính mạng, thời gian, thắng thua |
| Cấu hình | `MatchConfig` | `Settings/Match` | Số mạng, thời gian, thời gian chờ hồi sinh |
| Giao diện | `MatchHud`, `ResultScreen` | `Scripts/UI` | Hiển thị, nhận nút bấm |

Đã có `PlayerMovement` (#9), `MatchConfig`, `MatchTimer` và `MatchClock` (#37), `MatchRules` và `MatchResult` (#38). Các lớp còn lại là thiết kế dự kiến.

Mọi script trong `Scripts/` thuộc assembly `DuAnMa` (`Scripts/DuAnMa.asmdef`) để test gọi được. Dùng thêm package mới trong code thì thêm tên assembly của package đó vào mục Assembly Definition References. Test EditMode nằm trong `Tests/EditMode/`.

## Nguyên tắc

- **Giao diện chỉ hiển thị.** `MatchHud` nghe sự kiện của `MatchManager`, không tự tính mạng hay thời gian.
- **Luật tách khỏi Unity.** `LifeSystem`, `MatchTimer` và `MatchRules` là lớp C# thường, kiểm thử được bằng EditMode mà không cần mở scene.
- **Số liệu nằm trong `MatchConfig`.** Đổi số mạng hay thời gian không phải sửa code.
- **Joystick không gọi thẳng vào nhân vật.** Joystick, phím WASD và tay cầm cùng đi vào action Move của Input System.
