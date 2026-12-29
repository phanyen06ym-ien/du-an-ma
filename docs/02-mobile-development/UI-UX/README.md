# Giao diện ngang và luồng thao tác M1

M1 mở trực tiếp vào sân. Người chơi cần nhìn thấy vị trí hai khối, mép sân, số mạng và thời gian khi ngón cái đang giữ cần điều khiển.

```text
┌──────────────────────────────────────────────────────┐
│     BẠN   3            10:00           ĐỐI THỦ   3   │
│                                                      │
│                 Sân và hai nhân vật                  │
│                                                      │
│    ( ◉ )                                             │
└──────────────────────────────────────────────────────┘
```

Đây là sơ đồ bố cục. [MatchHud](../../../Assets/_Project/Scripts/UI/MatchHud.cs) chia thanh trên thành 36% bên trái, 28% ở giữa và 36% bên phải. Mỗi bên có tên và số mạng để đọc được cả khi khó phân biệt màu. Đồng hồ làm tròn lên tới giây và hiển thị theo phút, giây.

## Trạng thái và thao tác

| Trạng thái | Người chơi thấy hoặc làm gì | Kết quả cần quan sát | Ca thử |
|---|---|---|---|
| Bắt đầu | Hai bên 3 mạng, 10:00 | Sân hiện ngay, camera theo đúng người | TC05, TC12 |
| Đang chơi | Kéo cần trái dưới rồi nhả | Di chuyển đúng hướng, không giữ lệnh cũ. Mép sân gần nhất vẫn quan sát được | TC01, TC02, TC12 |
| Rơi | Quan sát số mạng và vị trí hồi sinh | Trừ đúng 1 mạng, còn mạng thì trở lại sau 2 giây | TC03, TC04, TC09 |
| Chuyển ứng dụng | Giữ cần, về màn hình chính, mở lại | Hiện Tạm dừng, giờ đứng yên. Chỉ tiếp tục sau khi bấm Tiếp tục và kéo mới | TC13 |
| Kết thúc | Hết mạng hoặc hết 600 giây | Hiện Thắng, Thua hoặc Hòa. Rơi sau khi kết thúc không đổi kết quả | TC06–08, TC11 |
| Chơi lại | Bấm Chơi lại một lần | Hộp thoại đóng, hai bên về sân, 3–3 và 10:00 | TC10 |

## Kiểm tra vùng an toàn

HUD cập nhật theo Screen.safeArea. [Joystick](../../../Assets/_Project/Prefabs/UI/PF_VirtualJoystick.prefab) neo trái dưới trong Canvas. Cấu hình Android tắt Render Outside Safe Area. Thử cả hai hướng ngang, chú ý vùng khuyết màn hình, thanh điều hướng và vị trí chạm ở viền joystick.

[PR #54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54) ghi nhận Galaxy A23 Android 12 ở 2408 × 1080 và 1920 × 1080 mô phỏng bằng ADB trên cùng máy. Đây là hai tỷ lệ trên một thiết bị. Khi thử thêm máy, lưu tên máy, độ phân giải, bản APK và ảnh lúc chơi, tạm dừng, kết thúc theo [hướng dẫn kiểm thử thiết bị](../../04-testing/DEVICE-TEST.md).

Đối chiếu [ca kiểm thử](../../04-testing/TEST-CASES.md), [điều khiển](../MOBILE-INPUT.md) và [vòng đời ứng dụng](../APP-LIFECYCLE.md). Thanh HP, nút đấm và menu thuộc các mốc sau.

## Luồng màn hình dự kiến cho M3

Bài 05–06 môn Phát triển ứng dụng di động mô tả điều hướng kiểu ngăn xếp. Mở màn hình mới là đặt lên trên, quay lại là bỏ lớp trên cùng. Đề xuất áp dụng như sau, nhóm duyệt khi lập kế hoạch M3.

```mermaid
flowchart LR
  M[Menu] -->|Bắt đầu| T[Trận]
  M -->|Cài đặt| S[Cài đặt]
  S -->|Quay lại| M
  T -->|Hết trận| K[Kết quả]
  K -->|Chơi lại| T
  K -->|Về menu| M
```

- Nút quay lại của Android ở Cài đặt đưa về Menu. Trong trận, nút này mở hộp thoại Tạm dừng, không thoát ngay.
- Vùng chạm của nút có thể rộng hơn hình vẽ để dễ bấm. Thử bằng ngón cái trên điện thoại.
- Không dùng riêng màu để phân biệt hai bên. Giữ cả tên và số như hiện tại.
