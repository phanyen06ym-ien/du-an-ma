# Sơ đồ UML cho M1

Bản thiết kế để ba người viết code khớp nhau trước khi làm phần luật trận. Ký hiệu theo UML 2.5.1 của OMG, vẽ bằng Mermaid để xem được ngay trên GitHub.

- **Người phụ trách:** Yến
- **Issue:** #30
- **Luật trận:** [GAME-RULES.md](../GAME-RULES.md)
- **Yêu cầu:** [SRS.md](../SRS.md)

**Trạng thái 29/12/2026** · Các phần của M1 đã tích hợp qua [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54). Sơ đồ dưới đây là bản thiết kế ban đầu. Mã thực tế có điểm khác, ví dụ `MatchHud` hiển thị luôn màn kết quả thay cho lớp `ResultScreen` riêng. Xem [kiến trúc thực tế](../ARCHITECTURE.md). Khi code khác sơ đồ thì sửa sơ đồ trong cùng PR đó.

## 1. Ca sử dụng

Mermaid chưa có loại sơ đồ ca sử dụng nên phần này vẽ bằng flowchart: hình bo tròn là ca sử dụng, khung ngoài là ranh giới của game.

```mermaid
flowchart LR
    P[Người chơi]
    subgraph G[Game M1]
        U1([Di chuyển nhân vật])
        U2([Đẩy đối thủ])
        U3([Xem mạng và thời gian])
        U4([Xem kết quả])
        U5([Chơi lại])
        U6([Tạm dừng và chơi tiếp])
    end
    P --- U1
    P --- U2
    P --- U3
    P --- U4
    P --- U5
    P --- U6
    U2 -. "«include»" .-> U1
    U5 -. "«extend»" .-> U4
```

Ở M1, đối thủ là khối đứng yên nên chưa phải tác nhân.

## 2. Sơ đồ lớp

```mermaid
classDiagram
    direction TB
    class PlayerMovement {
        <<MonoBehaviour>>
        -InputActionReference _moveAction
        -float _moveSpeed
        -float _acceleration
        -Rigidbody _rigidbody
        -Awake() void
        -OnEnable() void
        -FixedUpdate() void
    }
    class Fighter {
        <<MonoBehaviour>>
        +Side Side
        +bool IsRespawning
        +BeginRespawn() void
        +PlaceAt(Transform spawnPoint) void
    }
    class FallDetector {
        <<MonoBehaviour>>
        +event FighterFell
        -OnTriggerEnter(Collider other) void
    }
    class MatchManager {
        <<MonoBehaviour>>
        +MatchState State
        +event LivesChanged
        +event TimeChanged
        +event PauseChanged
        +event MatchEnded
        +StartMatch() void
        +Resume() void
        -OnFighterFell(Fighter fighter) void
        -FixedUpdate() void
        -OnApplicationPause(bool paused) void
    }
    class LifeSystem {
        +LivesOf(Side side) int
        +LoseLife(Side side) int
        +Reset(int lives) void
    }
    class MatchTimer {
        +float Remaining
        +bool IsRunning
        +bool IsExpired
        +event Expired
        +Start() void
        +Stop() void
        +Tick(float deltaTime) void
        +Reset(float seconds) void
    }
    class MatchClock {
        <<MonoBehaviour>>
        -MatchConfig _config
        -bool _startOnPlay
        +MatchTimer Timer
        +Restart() void
        -FixedUpdate() void
    }
    class MatchRules {
        +Decide(int playerLives, int opponentLives, bool timeUp)$ MatchResult
    }
    class MatchConfig {
        <<ScriptableObject>>
        +int LivesPerMatch
        +float MatchDuration
        +float RespawnDelay
    }
    class MatchHud {
        <<MonoBehaviour>>
        -ShowLives(Side side, int lives) void
        -ShowTime(float remaining) void
        -OnResumeClicked() void
    }
    class ResultScreen {
        <<MonoBehaviour>>
        -Show(MatchResult result) void
        -OnReplayClicked() void
    }
    class Side {
        <<enumeration>>
        Player
        Opponent
    }
    class MatchState {
        <<enumeration>>
        Playing
        Paused
        Ended
    }
    class MatchResult {
        <<enumeration>>
        None
        PlayerWin
        OpponentWin
        Draw
    }

    PlayerMovement .. Fighter : cùng GameObject
    FallDetector ..> Fighter : nhận ra
    MatchManager --> FallDetector : nghe
    MatchManager --> "2" Fighter
    MatchManager --> MatchConfig
    MatchManager *-- LifeSystem
    MatchManager --> MatchClock
    MatchClock *-- MatchTimer
    MatchClock --> MatchConfig
    MatchManager ..> MatchRules
    MatchHud --> MatchManager : nghe, gọi chơi tiếp
    ResultScreen --> MatchManager : nghe, gọi chơi lại
    Fighter --> Side
    MatchManager --> MatchState
    MatchRules ..> MatchResult
```

Ghi chú:

- `LivesPerMatch` là 3, `MatchDuration` là 600 giây. `RespawnDelay` nhóm chưa chốt.
- `LifeSystem`, `MatchTimer`, `MatchRules` không kế thừa `MonoBehaviour` để viết test EditMode được (NFR07).
- `MatchClock` chỉ gọi `Tick` cho `MatchTimer` theo thời gian của Unity. Khi có `MatchManager`, tắt `_startOnPlay` để `MatchManager` bắt đầu trận.
- `MatchConfig` hiện mới có `MatchDuration`. `LivesPerMatch` và `RespawnDelay` thêm ở #35.
- Camera bám theo dự kiến dùng `CinemachineCamera` có sẵn, chưa cần lớp riêng.
- Joystick dùng `MovementStick` kế thừa `OnScreenStick` của Input System để hủy lần chạm khi rời ứng dụng (#42).

## 3. Trình tự

### 3.1 Di chuyển (FR01, FR14)

```mermaid
sequenceDiagram
    actor P as Người chơi
    participant J as MovementStick
    participant A as Action Move
    participant M as PlayerMovement
    participant R as Rigidbody
    P->>J: Kéo joystick
    J->>A: Hướng (x, y)
    loop Mỗi FixedUpdate
        M->>A: ReadValue()
        A-->>M: Hướng, độ dài tối đa 1
        M->>R: AddForce(thay đổi vận tốc)
    end
    P->>J: Thả tay
    J->>A: Hướng (0, 0)
    Note over M,R: Vận tốc ngang giảm về 0
```

### 3.2 Rơi khỏi sân, còn mạng (FR03, FR04, FR09)

```mermaid
sequenceDiagram
    participant D as FallDetector
    participant M as MatchManager
    participant L as LifeSystem
    participant F as Fighter
    participant H as MatchHud
    D->>M: FighterFell(fighter)
    alt Trận đã kết thúc hoặc IsRespawning
        M->>M: Bỏ qua
    else Đang đấu
        M->>F: BeginRespawn()
        M->>L: LoseLife(side)
        L-->>M: Số mạng còn lại
        M-->>H: LivesChanged(side, lives)
        Note over M,F: Chờ RespawnDelay
        M->>F: PlaceAt(điểm xuất hiện)
        Note over F: Vận tốc về 0, IsRespawning = false
    end
```

`IsRespawning` bảo đảm mỗi lần rơi chỉ mất đúng 1 mạng.

### 3.3 Kết thúc trận và chơi lại (FR06, FR07, FR08, FR10, FR11, FR12)

```mermaid
sequenceDiagram
    actor P as Người chơi
    participant M as MatchManager
    participant T as MatchClock
    participant C as MatchRules
    participant S as ResultScreen
    loop Mỗi FixedUpdate khi đang đấu
        T->>T: Timer.Tick(deltaTime)
        M->>C: Decide(mạng hai bên, Timer.IsExpired)
        C-->>M: MatchResult
    end
    opt Kết quả khác None
        M->>M: State = Ended
        M->>T: Timer.Stop()
        M-->>S: MatchEnded(result)
        S-->>P: Thắng, thua hoặc hòa
    end
    P->>S: Bấm chơi lại
    S->>M: StartMatch()
    M->>T: Restart()
    Note over M: 3 mạng, 600 giây, hai bên về điểm xuất hiện
```

Kết quả chỉ xét một lần trong mỗi `FixedUpdate`, sau khi đã trừ hết mạng của bước trước. Nhờ vậy hai bên cùng mất mạng cuối trong một bước vật lý (0,02 giây) thì ra hòa. Cách hiểu "cùng lúc" này là đề xuất, nhóm xác nhận khi review.

### 3.4 Rời ứng dụng giữa trận (FR14, FR15)

```mermaid
sequenceDiagram
    actor P as Người chơi
    participant A as Android
    participant M as MatchManager
    participant H as MatchHud
    P->>A: Chuyển sang ứng dụng khác
    A->>M: OnApplicationPause(true)
    M->>M: State = Paused, Time.timeScale = 0
    Note over M: Đồng hồ và vật lý dừng
    P->>A: Quay lại game
    A->>M: OnApplicationPause(false)
    M-->>H: PauseChanged(true)
    H-->>P: Hỏi chơi tiếp
    P->>H: Bấm chơi tiếp
    H->>M: Resume()
    M->>M: State = Playing, Time.timeScale = 1
```

Khi mất tiêu điểm hoặc tạm ngưng, `PlayerMovement` đặt lại action `Move`. `MovementStick` đưa núm về tâm và bỏ qua thao tác kéo cũ. Chỉ nhận lần chạm mới khi ứng dụng đã hoạt động và có tiêu điểm. Kiểm tra trên Android theo TC13.

## 4. Trạng thái

Trạng thái của trận, theo `MatchState` trong code:

```mermaid
stateDiagram-v2
    [*] --> Playing: StartMatch()
    Playing --> Paused: Rời ứng dụng
    Paused --> Playing: Resume()
    Playing --> Ended: Kết quả khác None
    Ended --> Playing: Bấm chơi lại
    Ended --> [*]: Thoát
```

Trạng thái của từng nhân vật:

```mermaid
stateDiagram-v2
    [*] --> TrenSan
    TrenSan --> ChoHoiSinh: Chạm KillZone, còn mạng
    ChoHoiSinh --> TrenSan: Hết RespawnDelay
    TrenSan --> BiLoai: Chạm KillZone, hết mạng
    BiLoai --> [*]
```

Trong lúc một nhân vật chờ hồi sinh, trận vẫn ở `Playing` và đồng hồ vẫn chạy. Sơ đồ trong `GAME-RULES.md` mô tả cùng luật này ở mức người chơi nhìn thấy.

## 5. Yêu cầu nối với lớp

| Yêu cầu | Lớp chính | Sơ đồ |
|---|---|---|
| FR01 Di chuyển | `PlayerMovement` | 3.1 |
| FR02 Đẩy nhau | `PlayerMovement`, Rigidbody của hai nhân vật | 3.1 |
| FR03 Rơi mất 1 mạng | `FallDetector`, `LifeSystem` | 3.2 |
| FR04 Hồi sinh | `MatchManager`, `Fighter` | 3.2 |
| FR05 Bắt đầu 3 mạng | `MatchConfig`, `LifeSystem` | 3.3 |
| FR06 Đồng hồ 600 giây | `MatchConfig`, `MatchTimer`, `MatchClock` | 3.3 |
| FR07 Hết mạng thì thua | `MatchRules` | 3.3 |
| FR08 Hết giờ | `MatchTimer`, `MatchRules` | 3.3 |
| FR09 HUD | `MatchHud` | 3.2 |
| FR10 Một kết quả duy nhất | `MatchRules`, `ResultScreen` | 3.3 |
| FR11 Chơi lại | `ResultScreen`, `MatchManager` | 3.3 |
| FR12 Hết trận thì khóa | `MatchManager` | 3.2, 3.3 |
| FR13 Camera bám theo | `CinemachineCamera` (có sẵn) | 2 |
| FR14 Bỏ lệnh di chuyển | `MovementStick`, `PlayerMovement` | 3.1, 3.4 |
| FR15 Tạm dừng | `MatchManager`, `MatchHud` | 3.4 |

## 6. Chưa chốt

| Câu hỏi | Ảnh hưởng tới |
|---|---|
| Chờ bao lâu thì hồi sinh? | `MatchConfig.RespawnDelay` |
| Vừa hồi sinh có được bảo vệ không? | `Fighter` |
| Máy đối thủ (M2) đưa hướng di chuyển vào bằng cách nào? | Có thể phải tách phần đọc action khỏi `PlayerMovement` |

<a id="m2"></a>

## M2 · Thiết kế gameplay #65

### Sơ đồ lớp

```mermaid
classDiagram
    class ICommandSource {
        <<interface>>
        +ReadMove()
        +ConsumePunch()
    }
    TouchInput ..|> ICommandSource
    BotInput ..|> ICommandSource
    FighterMotor --> ICommandSource
    Punch --> ICommandSource
    Punch --> MatchManager : ReportHit
    KillZone --> MatchManager : ReportFall
    MatchManager *-- "2" FighterState
    class FighterState {
        +int hp
        +int lives
        +bool respawning
    }
    MatchManager --> MatchRules : Evaluate
    MatchManager --> MatchHud : Notify
```

### Trạng thái của một đấu sĩ

```mermaid
stateDiagram-v2
    [*] --> SanSang
    SanSang --> Dam : nhận lệnh hợp lệ
    Dam --> SanSang : hết hồi chiêu
    SanSang --> MatThangBang : trúng đòn
    Dam --> MatThangBang : bị ngắt đòn
    MatThangBang --> SanSang : đứng vững
    SanSang --> MatMang : rơi hoặc hết HP
    Dam --> MatMang : rơi hoặc hết HP
    MatThangBang --> MatMang : rơi hoặc hết HP
    MatMang --> HoiSinh : còn mạng và còn giờ
    HoiSinh --> SanSang : còn giờ và hết chờ, đặt lại thân và HP
    HoiSinh --> [*] : hết giờ, so mạng trước khi hồi sinh
    MatMang --> [*] : hết mạng
```

Trạng thái trận có ưu tiên cao hơn. Hết giờ hoặc đối thủ hết mạng sẽ dừng mọi trạng thái trên, kể cả khi đang hồi sinh.

### Trình tự một đòn trúng

```mermaid
sequenceDiagram
    participant I as ICommandSource
    participant P as Punch
    participant M as MatchManager
    participant F as FighterMotor
    participant H as MatchHud
    P->>I: ConsumePunch()
    I-->>P: Có lệnh
    P->>M: ReportHit(attackId, target)
    alt Trận đang chạy và đòn hợp lệ
        M->>H: Cập nhật HP
        alt HP còn dương
            M->>F: Áp lực đẩy
        else HP bằng 0
            M->>M: Khóa lượt sống và trừ một mạng
            M->>H: Cập nhật số mạng ngay
            alt Hết mạng hoặc hết giờ
                M->>H: Hiện kết quả một lần
            else Còn mạng và còn giờ
                M->>M: Bắt đầu chờ, đồng hồ trận tiếp tục chạy
                alt Hết giờ trước hoặc cùng lúc hết chờ
                    M->>M: So mạng cả hai bên, chỉ so HP nếu bằng mạng
                    M->>H: Chốt kết quả một lần và hủy hồi sinh
                else Hết chờ khi trận vẫn đang chạy
                    M->>F: Đặt lại tại điểm xuất hiện
                    M->>H: Cập nhật 100 HP
                end
            end
        end
    else Trùng đòn hoặc đã khóa
        M-->>P: Bỏ qua
    end
```
