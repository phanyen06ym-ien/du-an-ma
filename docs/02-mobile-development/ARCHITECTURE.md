# Kiến trúc đề xuất

JoystickInput gửi hướng cho PlayerMovement. Rigidbody xử lý chuyển động và va chạm. FallDetector báo sự kiện cho MatchManager, nơi điều phối LifeSystem và MatchTimer.

HUD chỉ hiển thị trạng thái trận. Tách logic mạng và thời gian khỏi MonoBehaviour để kiểm thử độc lập.
