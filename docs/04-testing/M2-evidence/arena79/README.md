# Sân công trường #79 trên Galaxy A23

Galaxy A23 (Android 12), ba lượt 60 giây đạt 44,89 / 44,89 / 44,90 FPS. Trung bình 44,90 FPS, đạt tối thiểu 30 FPS, còn dưới mục tiêu 45 FPS. Giới hạn thử nghiệm 60 FPS.

8.080 khoảng khung hình trong 179,965 giây. Khoảng dài nhất 34,06 ms. Không có khoảng nào trên 50 ms. Các lần đọc liên tiếp trùng ít nhất 79 mốc, không ghi nhận mất tiêu điểm. Nhiệt độ pin tăng từ 26,8 lên 28,5 °C.

## Điều kiện đo

- Samsung Galaxy A23 (SM-A235F), Android 12, RAM Unity báo 5578 MB, Vulkan. Màn hình 2408 × 1080, vùng game 2334 × 1012. Kết nối USB trong khi đo.
- Unity 6000.3.30f1, Android Development, IL2CPP ARM64, scene `SC_Prototype` với hai khối nhân vật M1. Kết quả chỉ áp dụng cho cảnh này trên thiết bị thử.
- Dùng bản riêng từ `d918ada` với Product Name `Arena79 FPS`, Android ID `com.duanma.arena79`. Trong bản sao tạm, thêm `Assets/Arena79FrameLimit.cs` như dưới rồi build bằng `DuAnMa.Editor.AndroidBuild.Development`. Giới hạn 60 FPS chỉ dùng khi thử nghiệm.
- SHA-256 APK đã đo `C62752BF328D5B6272C289BEF1217EDE7D2F59641A48ADE8AEDAD9FD1DA61A0F`.

```cs
using UnityEngine;
internal static class Arena79FrameLimit
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Apply()
    {
        Application.targetFrameRate = 60;
        Debug.Log($"Arena79 FPS cap={Application.targetFrameRate}, {SystemInfo.graphicsDeviceType}, {Screen.width}x{Screen.height}, RAM={SystemInfo.systemMemorySize} MB");
    }
}
```

## Cách đối chiếu

Giải nén `samples.zip` cùng thư mục với `analyze.py` và chạy `python analyze.py` để tạo lại [summary.csv](summary.csv). Để đo mới, dùng thư mục trống với hai script, chọn đúng thiết bị bằng ANDROID_SERIAL, mở sân và chạy `python capture.py "<đường dẫn adb>"` rồi chạy phân tích. Kiểm tra vị trí joystick trước khi đo trên màn hình khác.

Ba lượt liên tiếp, mỗi lượt 60 giây, vuốt ngang luân phiên từ tâm joystick (372, 802). Đọc SurfaceFlinger --latency của SurfaceView BLAST khoảng 0,92 giây/lần. Lấy cột thời gian hiển thị thực tế, bỏ mốc trùng và không hợp lệ. Mỗi lượt bắt đầu tại mốc cuối của lần đọc đầu tiên. FPS bằng số khoảng giữa các khung hình chia cho thời gian thực giữa hai mốc đầu và cuối. P95 là thời gian mà 95% khoảng khung hình không vượt quá. Nhiệt độ ghi trong CSV là nhiệt độ pin.

![Sân trên A23](a23.png)
