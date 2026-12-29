# Điều khiển cảm ứng trong M1

Người chơi kéo núm để di chuyển khối xanh. Khi thả tay hoặc rời ứng dụng, lệnh phải về 0. Trở lại chỉ nhận lượt chạm mới. Đây là FR01 và FR14 trong [SRS](SRS.md), gói 1.2.1 và 1.2.2 của [WBS](../01-project-management/WBS.md).

## Từ ngón tay tới chuyển động

```mermaid
flowchart LR
    A["Chạm Handle"] --> B["EventSystem và InputSystemUIInputModule"]
    B --> C["MovementStick giữ pointerId"]
    C --> D["OnScreenStick gửi Gamepad leftStick"]
    D --> E["Player/Move nhận Vector2"]
    E --> F["PlayerMovement.FixedUpdate"]
    F --> G["Rigidbody chuyển động trên XZ"]
```

| Thành phần | Dữ liệu và trách nhiệm |
|---|---|
| [PF_VirtualJoystick](../../Assets/_Project/Prefabs/UI/PF_VirtualJoystick.prefab) | Canvas tham chiếu 1920 × 1080, cân bằng chiều rộng và cao ở 0,5. Background 320 × 320, tâm cách trái 280 và đáy 260 đơn vị bố cục. Handle nhận raycast, nền không nhận. Phạm vi kéo 110 |
| [MovementStick](../../Assets/_Project/Scripts/Gameplay/MovementStick.cs) | Dùng sự kiện UI, không bật isolated input actions. Chỉ một pointer sở hữu cần. Khi thả, lớp cha đưa núm về tâm và gửi lệnh 0 tới `<Gamepad>/leftStick` |
| [InputSystem_Actions](../../Assets/InputSystem_Actions.inputactions) | Action Move dùng chung cho joystick, tay cầm và bàn phím. [PF_Player](../../Assets/_Project/Prefabs/Characters/PF_Player.prefab) giữ tham chiếu action |
| [PlayerMovement](../../Assets/_Project/Scripts/Gameplay/PlayerMovement.cs) | Bật action khi nhân vật hoạt động. Nếu thiếu tham chiếu, ghi lỗi và tắt component. Không tắt action dùng chung khi nhân vật tạm biến mất |

**Ví dụ.** Kéo chéo tới (1, 1) được giới hạn độ lớn còn 1, xấp xỉ (0,707, 0,707). Vận tốc đích trên X và Z lần lượt khoảng 3,54 m/s, tổng tốc độ đích là 5 m/s. Mỗi bước vật lý chỉ đổi vận tốc ngang tối đa 40 × fixedDeltaTime. Với bước 0,02 giây, giới hạn là 0,8 m/s. `ForceMode.VelocityChange` không sửa vận tốc Y. Khi thả, lệnh bằng 0 ngay nhưng khối có thể giảm tốc qua nhiều bước. Cần phân biệt quán tính với lỗi kẹt input.

## Quyền sở hữu lần chạm

| Sự kiện | Quy tắc | Quan sát cần có |
|---|---|---|
| PointerDown | Chỉ nhận khi chưa có chủ, ứng dụng có tiêu điểm và không ở nền | Lưu ID đầu tiên |
| Drag, PointerUp của ID khác | Bỏ qua | Ngón thứ hai không đổi hướng hoặc ngắt lượt kéo |
| Drag đúng ID | Chuyển cho OnScreenStick | Hướng thay đổi, tốc độ chéo không vượt mức tối đa |
| PointerUp đúng ID, mất tiêu điểm, vào nền hoặc OnDisable | ReleaseStick xóa ID trước khi gọi lớp cha. Gọi lặp khi rỗng không có tác dụng | Núm ở tâm, kéo sót của ID cũ bị bỏ qua |
| Có tiêu điểm nhưng vẫn ở nền | Chặn PointerDown tới khi cả hai điều kiện đã hết | Không tái sử dụng lệnh trước khi gián đoạn |

Khi mất tiêu điểm hoặc vào nền, PlayerMovement còn gọi Reset trên Move. Hộp thoại của [MatchHud](../../Assets/_Project/Scripts/UI/MatchHud.cs) chặn tương tác qua lớp phủ. Việc đóng băng trận và xác nhận tiếp tục được mô tả trong [APP-LIFECYCLE](APP-LIFECYCLE.md).

## Kiểm chứng

| Ca | Cách tái hiện và tiêu chí | Minh chứng |
|---|---|---|
| TC01 · FR01, FR14 | Kéo bốn hướng và chéo rồi thả. Kiểm tra hướng, lệnh 0 và núm về tâm | [MovementStickTests](../../Assets/_Project/Tests/PlayMode/MovementStickTests.cs), ca ThaTay_XoaLenhCaHuongThangVaCheo. Thử Android ở [#22](https://github.com/phanyen06ym-ien/du-an-ma/pull/22) |
| TC13 · FR14 | Giữ kéo, chuyển ứng dụng rồi quay lại. Gửi drag cũ và kiểm tra lệnh vẫn 0. Chạm mới phải điều khiển được | Ba ca gián đoạn trong cùng bộ test và [#43](https://github.com/phanyen06ym-ien/du-an-ma/pull/43) trên SC_JoystickTest |
| NFR05–06 | Kiểm tra núm, viền cần, đồng hồ và số mạng ở hai tỷ lệ ngang | [#54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54) dùng A23 Android 12 ở 2408 × 1080 và 1920 × 1080 mô phỏng. Chưa có đối chứng máy thứ hai |
| Hồi quy đa chạm | Giữ bằng ngón A, chạm và thả B, thả A ngoài vùng. Chỉ A được kết thúc lượt | Đề xuất chạy trên máy thật trước khi thêm nút đấm ở M2 |

Trong #54, cấu hình Android giới hạn vùng vẽ, HUD còn neo theo Screen.safeArea. Joystick dùng Canvas và neo trái dưới, không tự đọc Screen.safeArea. Khi thay thiết bị có vùng khuyết khác, kiểm tra lại cả hai hướng ngang. Nếu lỗi, ghi mã bản, tỷ lệ, vị trí chạm và video theo [ca kiểm thử](../04-testing/TEST-CASES.md).

**Liên hệ bài giảng Mobile**

| Bài | Khái niệm trong React Native | Phần tương ứng trong Unity |
|---|---|---|
| 02 | State thay đổi thì giao diện vẽ lại | `_pointerId` cho biết ai đang giữ cần. Núm về tâm khi giá trị này bị xóa |
| 03 | Flexbox và kích thước logic giúp bố cục co giãn | Canvas tham chiếu 1920 × 1080, neo trái dưới |
| 04 | onPressIn, onPressOut của vùng chạm | PointerDown, PointerUp trên Handle |

Đây là đối chiếu về ý tưởng. Dự án dùng C# và Unity UI, không dùng React Native.
