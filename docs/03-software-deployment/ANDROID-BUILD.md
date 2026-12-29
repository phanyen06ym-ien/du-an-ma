# Build APK thử nghiệm

## M1 Prototype

1. Mở project bằng Unity 6000.3.30f1 có Android Build Support, SDK, NDK và OpenJDK.
2. Trong **File → Build Profiles**, chọn Android và chuyển nền tảng nếu cần. Kiểm tra danh sách scene chỉ bật `Assets/_Project/Scenes/Gameplay/SC_Prototype.unity` ở vị trí 0.
3. Trong **Player Settings**, kiểm tra mã ứng dụng `com.duanma.prototype`, IL2CPP, ARM64 và Android 7.1 (API 25) trở lên. Chỉ cho phép hai hướng ngang. Giữ tùy chọn Render Outside Safe Area tắt.
4. Chạy EditMode và PlayMode trong Test Runner. Bật **Development Build** cho bản thử, tắt **Build App Bundle** rồi chọn **Build**. Lưu vào `Builds/M1-Android-arm64.apk` ngoài Assets. Không commit APK. Tắt Development Build khi ký phát hành.

### Build bằng dòng lệnh

[AndroidBuild](../../Assets/_Project/Editor/AndroidBuild.cs) làm các bước trên từ một commit sạch. Đóng Unity đang mở cùng thư mục trước khi chạy. Đường dẫn Unity thay theo từng máy.

```powershell
& "<thư mục Unity>\Unity.exe" -batchmode -quit -projectPath . -buildTarget Android -executeMethod DuAnMa.Editor.AndroidBuild.Development -apk "Builds\M1-Android-arm64.apk" -logFile "Builds\build.log"
```

Lệnh dùng các scene đang bật trong Build Profiles và luôn tạo Development Build. Chạy `git status` trước và sau khi build. Khi build, URP tự cập nhật `DefaultVolumeProfile`, `Mobile_RPAsset` và `UniversalRenderPipelineGlobalSettings` trong `Assets/Settings`. Không commit ba tệp này cùng bản build. Nếu có tệp khác thay đổi, ghi rõ trong PR.

## Kiểm tra trên thiết bị

Khi đã cho phép gỡ lỗi USB và có đúng một thiết bị kết nối, chạy từ thư mục gốc với ADB trong PATH.

```powershell
adb devices -l
adb install -r Builds/M1-Android-arm64.apk
adb shell monkey -p com.duanma.prototype -c android.intent.category.LAUNCHER 1
```

- Xác nhận game mở thẳng vào sân với hai khối, mỗi bên 3 mạng và đồng hồ bắt đầu từ 10:00. Kéo joystick để kiểm tra camera và đẩy đối thủ.
- Cho một bên rơi khỏi sân. Kiểm tra chỉ mất 1 mạng mỗi lần và hồi sinh sau 2 giây nếu còn mạng. Chơi hết trận, bấm **Chơi lại** và kiểm tra hai vị trí xuất phát, mạng và đồng hồ.
- Chuyển ứng dụng giữa trận rồi quay lại. Đồng hồ phải đứng yên đến khi bấm **Tiếp tục**. Kiểm tra không giữ lệnh di chuyển cũ.
- Kiểm tra hướng ngang và chụp HUD, đồng hồ, joystick ở hai tỷ lệ màn hình. Ghi rõ nếu dùng cùng một máy với độ phân giải mô phỏng.

Ghi mã commit nguồn, phiên bản Unity, phiên bản ứng dụng, Android Version Code, thiết bị, phiên bản Android, độ phân giải, kết quả và liên kết APK vào PR. Bản dựng trước commit cần ghi rõ commit nền và các thay đổi chưa commit. Tăng Version Code cho mỗi lần phân phối mới theo [quy định phiên bản](VERSIONING.md).
