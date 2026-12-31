# Kiến trúc trận đấu M1

[SC_Prototype](../../Assets/_Project/Scenes/Gameplay/SC_Prototype.unity) là scene khởi động đã tích hợp qua [PR #54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54). Sơ đồ dưới đây mô tả đường đi của dữ liệu trong trận. Xem thêm [UML](UML/README.md) và [luật chơi](GAME-RULES.md).

```mermaid
flowchart LR
  S[MovementStick] --> A[Input System · Move]
  A --> P[PlayerMovement]
  P --> B[Rigidbody]
  B -->|chạm KillZone| D[FallDetector]
  D -->|báo Fighter rơi| M[MatchManager]
  C[MatchConfig] --> M
  M --> L[LifeSystem]
  M --> T[MatchTimer]
  M --> R[MatchRules]
  M -->|đặt lại vị trí| F[Fighter]
  M -->|LivesChanged, MatchEnded, Remaining| H[MatchHud]
  H -->|Chơi lại · StartMatch| M
  F -->|vị trí người chơi| K[LocalPlayerCamera]
```

## Trách nhiệm và điểm nối

| Thành phần | Trách nhiệm | Cần kiểm tra khi tích hợp |
|---|---|---|
| [Gameplay](../../Assets/_Project/Scripts/Gameplay) | MovementStick gửi lệnh qua Input System. PlayerMovement đọc Move và điều khiển Rigidbody. Fighter giữ thông tin bên và trạng thái nhân vật | Hai Fighter có Side khác nhau. Nhả tay hoặc mất focus phải xóa lệnh |
| [Camera](../../Assets/_Project/Scripts/Camera/LocalPlayerCamera.cs) | LocalPlayerCamera theo dõi người chơi qua điểm neo và Cinemachine | Gán đúng người chơi, điểm neo và Brain. Thử lúc rơi và vừa hồi sinh |
| [Vật lý](../../Assets/_Project/Scripts/Physics/FallDetector.cs) | FallDetector báo sự kiện từ KillZone. MatchManager quyết định có trừ mạng hay không | BoxCollider bật Is Trigger. Dùng hai điểm xuất hiện riêng ngoài cây nhân vật |
| [Luật trận](../../Assets/_Project/Scripts/Match) | MatchManager điều phối. LifeSystem giữ số mạng, MatchTimer đếm thời gian, MatchRules tính kết quả | Gán [SO_MatchConfig](../../Assets/_Project/Settings/Match/SO_MatchConfig.asset) với 3 mạng, 600 giây và 2 giây chờ hồi sinh |
| [Giao diện](../../Assets/_Project/Scripts/UI/MatchHud.cs) | MatchHud dựng HUD và hộp thoại, nghe sự kiện, đọc Remaining, quản lý tạm dừng | Đặt cùng GameObject với MatchManager. Dùng chung hộp thoại cho kết quả và tạm dừng |

## Vòng đời một trận

1. Khi bắt đầu, MatchManager kiểm tra cấu hình, tạo trạng thái trận, đưa hai bên về điểm xuất hiện và bắt đầu đếm giờ.
2. Khi một bên rơi, xử lý một lần cho lượt rơi đó. Nếu còn mạng và trận vẫn chạy, hồi sinh sau khoảng chờ. Khi trở lại sân, cho phép phát hiện lượt rơi tiếp theo.
3. Mỗi bước vật lý, MatchManager cập nhật thời gian và xét kết quả. Hết giờ khi hai bên còn mạng thì so số mạng. Hai bên bằng mạng ở M1 thì hòa. Không phát kết quả hai lần.
4. Khi ứng dụng mất focus, phần [điều khiển](MOBILE-INPUT.md) xóa lệnh. Trong trận đang chạy, MatchHud lưu tốc độ thời gian rồi tạm dừng. [Vòng đời ứng dụng](APP-LIFECYCLE.md) mô tả điều kiện tiếp tục.
5. Khi có kết quả, nút Chơi lại gọi StartMatch. HUD đăng ký sự kiện khi bật và hủy đăng ký khi tắt để tránh cập nhật lặp.

## Kiểm tra khi thay đổi

Mã chạy nằm trong assembly [DuAnMa](../../Assets/_Project/Scripts/DuAnMa.asmdef). Kiểm tra luật và các trường hợp biên bằng [EditMode](../../Assets/_Project/Tests/EditMode). Dùng [PlayMode](../../Assets/_Project/Tests/PlayMode) để kiểm tra HUD, joystick và scene. [PrototypeSceneTests](../../Assets/_Project/Tests/PlayMode/PrototypeSceneTests.cs) đưa đối thủ vào KillZone để kiểm tra mất mạng và chơi lại. Vẫn cần thử lực đẩy bằng thao tác thật trên Android.

## Thiết kế M2 · #65

Các thành phần mới dưới đây là đề xuất triển khai. Xem [ba sơ đồ M2](UML/README.md#m2) và [ca kiểm chứng](SRS.md).

| Thành phần | Đầu vào | Trách nhiệm |
|---|---|---|
| TouchInput, BotInput | Hai ngón tay hoặc vị trí đối thủ và biên sân | Cung cấp cùng cặp hướng di chuyển và yêu cầu đấm |
| FighterMotor | Hướng, trạng thái điều khiển | Cập nhật thân vật lý trong FixedUpdate, tách lực đẩy khỏi vận tốc chủ động |
| Punch | Yêu cầu đấm, danh sách va chạm | Mở cửa sổ đánh, lọc mục tiêu theo mã đòn |
| MatchManager | Đòn hợp lệ, KillZone và đồng hồ | Sở hữu HP, mạng và trạng thái trận, dùng MatchRules để so kết quả |
| MatchHud, âm thanh | Sự kiện HP, mất mạng, kết quả | Hiển thị và phát âm thanh một lần trên mỗi chuyển trạng thái |

Mỗi bước, MatchManager xử lý các lần mất mạng trước khi xét hết giờ, rồi mới xử lý hồi sinh nếu trận vẫn chạy. MatchRules nhận số mạng từ dữ liệu trận kể cả khi đối tượng trên sân đang ẩn. Trạng thái chờ không đồng nghĩa với bị loại. Nếu A còn 2 mạng đang chờ và B còn 1 mạng trên sân, A thắng khi hết giờ. Khóa kết quả, hủy bộ đếm hồi sinh và chỉ gửi một sự kiện kết thúc cho HUD.

Khi tạm dừng, khóa cả hai nguồn lệnh và đồng hồ. Khi chơi lại, xóa lệnh chờ, mã đòn, vận tốc và dữ liệu trận cũ trước khi mở điều khiển. Bot chỉ phát lệnh, không trực tiếp sửa HP hoặc vị trí.
