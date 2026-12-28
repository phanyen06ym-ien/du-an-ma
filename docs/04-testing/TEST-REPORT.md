# Báo cáo kiểm thử

Mỗi báo cáo cần ghi mốc, commit, phiên bản APK và thiết bị.

Thống kê đạt, trượt, bị chặn và chưa chạy. Liệt kê lỗi mở, minh chứng và kết luận nghiệm thu.

## M1 – Đo FPS trên giả lập (#51, NFR01)

Trung thử `DuAnMa-M1-0.1.0-ARM64-61a8e35a.apk`, Development Build IL2CPP ARM64, Unity 6000.3.30f1. SHA-256 của APK là `61a8e35abb8315d9c780ac6db01b5b89ab7959801a5b4171e343a7514e16c923`. Chưa đối chiếu được commit build.

| Môi trường | Đồ họa | Kịch bản | Thời lượng | FPS trung bình |
|---|---|---|---:|---:|
| LDPlayer 14, 2210132C, Android 14, RAM khoảng 6 GB | OpenGL ES 3.1, Adreno 750 giả lập, 1600 × 900 | Di chuyển và va chạm | 16,07 giây | 28,01 |

Báo cáo đo bằng SurfaceFlinger ghi 451 khung hình, thời gian trung bình 35,70 ms, tối đa 200 ms và có lúc khựng. [Log gfxinfo](M1-evidence/gfxinfo-51.txt) ghi nhận ứng dụng, không chứa chuỗi thời gian SurfaceFlinger để tính lại FPS. Chưa đánh giá nhiệt độ hoặc hiệu năng trên điện thoại thật.

Đề xuất thử bản Release trên Android ARM64 từ 4 GB RAM, Android 11 trở lên. Mục tiêu trung bình ít nhất 30 FPS. Đo lại ba lượt 60 giây, lưu dữ liệu gốc, p95 và nhận xét về giật, nóng máy.
