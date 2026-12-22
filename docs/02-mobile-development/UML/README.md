# Sơ đồ M1

Luồng đề xuất cho #9 và xử lý rơi. Nhánh kết quả phụ thuộc quyết định luật chơi.

Bổ sung sơ đồ lớp và trình tự hồi sinh khi đã chốt luật.

```mermaid
sequenceDiagram
    JoystickInput->>PlayerMovement: Gửi hướng
    PlayerMovement->>Rigidbody: Điều khiển chuyển động
    FallDetector->>MatchManager: Báo rơi
    MatchManager->>HUD: Cập nhật trạng thái trận
```
