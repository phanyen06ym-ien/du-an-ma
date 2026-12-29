# Vòng đời ứng dụng và trận offline M1

**TC13 có hai kết quả độc lập.** FR14 yêu cầu hủy lệnh chuyển động ngay khi mất điều khiển. FR15 giữ nguyên trận và chờ xác nhận. Người chơi có thể quay lại màn hình mà chưa muốn chơi tiếp. Đối chiếu [SRS](SRS.md), [thiết kế input](MOBILE-INPUT.md) và [ca kiểm thử](../04-testing/TEST-CASES.md).

## Trạng thái quan sát được

```mermaid
stateDiagram-v2
    [*] --> DangChoi
    DangChoi --> TamDung : Mất tiêu điểm hoặc vào nền
    TamDung --> TamDung : Nhận thêm tín hiệu gián đoạn
    TamDung --> ChoXacNhan : Có tiêu điểm và đã ra khỏi nền
    ChoXacNhan --> TamDung : Gián đoạn lần nữa
    ChoXacNhan --> DangChoi : Bấm Tiếp tục
    DangChoi --> KetThuc : Hết mạng hoặc hết giờ
    KetThuc --> KetThuc : Rời ứng dụng rồi trở lại
    KetThuc --> DangChoi : Bấm Chơi lại
```

Đây là mô hình hành vi. [MatchHud](../../Assets/_Project/Scripts/UI/MatchHud.cs) không lưu một enum bốn giá trị. Hai trạng thái tạm dừng và chờ xác nhận cùng dùng `_paused`. Điều kiện tiếp tục là cả `_lostFocus` và `_inBackground` đều sai.

## Thứ tự xử lý

1. `OnApplicationFocus(false)` hoặc `OnApplicationPause(true)` làm [MovementStick](../../Assets/_Project/Scripts/Gameplay/MovementStick.cs) bỏ pointer và [PlayerMovement](../../Assets/_Project/Scripts/Gameplay/PlayerMovement.cs) đặt lại Move. Hai callback có thể đến theo thứ tự khác nhau.
2. Nếu [MatchManager](../../Assets/_Project/Scripts/Match/MatchManager.cs) đang chạy và HUD hoạt động, PauseMatch lưu tốc độ cũ, đặt Time.timeScale bằng 0 và hiện một lớp phủ. Cờ đã dừng ngăn callback thứ hai ghi đè tốc độ cũ bằng 0.
3. FixedUpdate ngừng tiến thời gian, nên đồng hồ, hồi sinh và vật lý không cộng thời gian ở nền. MatchManager vẫn giữ lượt và số mạng. UI tiếp tục nhận sự kiện.
4. Lấy lại tiêu điểm chỉ xóa cờ tương ứng. Nếu vẫn ở nền, Confirm bỏ qua cả thao tác bấm. Khi đủ điều kiện, **Tiếp tục** khôi phục đúng tốc độ trước đó, đóng lớp phủ, không gọi StartMatch.
5. Nếu đã hết trận, PauseMatch bỏ qua tín hiệu. Chỉ **Chơi lại** mới gọi StartMatch để đặt lại hai nhân vật, 3 mạng và 600 giây. Khi HUD bị tắt, OnDisable trả tốc độ, hủy đăng ký sự kiện và ẩn Canvas.

## Bảng kiểm hồi quy

| Tình huống | Điều kiện đạt | Nguồn |
|---|---|---|
| Kéo rồi chuyển ứng dụng | Không trôi giờ, cần về tâm, một lời nhắc, chạm mới điều khiển được | [#42](https://github.com/phanyen06ym-ien/du-an-ma/issues/42), [#43](https://github.com/phanyen06ym-ien/du-an-ma/pull/43), [#45](https://github.com/phanyen06ym-ien/du-an-ma/issues/45) |
| Khóa máy khi đang kéo | Sau mở khóa vẫn giữ giờ, chỉ tiếp tục sau xác nhận | [#47](https://github.com/phanyen06ym-ien/du-an-ma/pull/47) trên A23, SC_LifeTest, đồng hồ 09:08. Cần lặp trên bản tích hợp khi đổi build |
| Đang chờ hồi sinh, mất tiêu điểm rồi vào nền | Hồi sinh chưa chạy, không trừ thêm mạng. Chỉ trả tốc độ 0,75 sau khi đủ hai điều kiện và bấm nút | [MatchHudTests](../../Assets/_Project/Tests/PlayMode/MatchHudTests.cs) · BackgroundWaitsForConfirmation |
| Đã có kết quả rồi rời app | Giữ kết quả và nút Chơi lại, không tự khởi động | Cùng bộ test · LosingFocusAfterMatchKeepsResult |
| Quay lại khi đang kéo ở bản M1 | Quan sát hai lần cách nhau 3 giây ở 09:25, sau Tiếp tục tới 09:21 và nhận kéo mới | [PR #54](https://github.com/phanyen06ym-ien/du-an-ma/pull/54), Galaxy A23 Android 12. Ảnh trên PR minh họa kết quả, chơi lại và tỷ lệ màn hình |

## Phạm vi và xử lý lỗi

Trạng thái nằm trong bộ nhớ của tiến trình. Android hủy tiến trình, lưu trận qua lần khởi động mới và đồng bộ trận online nằm ngoài cơ chế này. Khi lỗi, ghi thứ tự callback, tốc độ trước khi dừng, số mạng, thời gian, thiết bị, commit và cách tái hiện. Kiểm tra riêng [input](MOBILE-INPUT.md) nếu nhân vật tự chạy, kiểm tra cờ và tốc độ nếu đồng hồ không tiếp tục.

Bản #54 dùng Unity 6000.3.30f1, IL2CPP ARM64, Development Build 0.1.0 (1). APK được tạo trước commit tích hợp 6145b6c. Khi kiểm thử lại, đối chiếu SHA-256 trong PR và [quy trình Android](../03-software-deployment/ANDROID-BUILD.md). Không dùng kết quả của scene riêng thay cho kiểm thử phiên bản sẽ gắn tag.

## Liên hệ bài giảng Mobile

Bài 02 yêu cầu dọn dẹp tác vụ phụ khi component bị gỡ, nếu không sẽ rò rỉ bộ nhớ hoặc tác vụ chạy tiếp. [MatchHud](../../Assets/_Project/Scripts/UI/MatchHud.cs) làm việc tương đương. OnEnable đăng ký LivesChanged và MatchEnded, OnDisable hủy cả hai rồi trả lại tốc độ thời gian. Khi thêm sự kiện mới ở M2, thêm cả hai phía trong cùng PR.
