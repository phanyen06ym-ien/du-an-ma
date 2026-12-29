# Báo cáo kiểm thử

Mỗi báo cáo cần ghi mốc, commit, phiên bản APK và thiết bị.

Thống kê đạt, trượt, bị chặn và chưa chạy. Liệt kê lỗi mở, minh chứng và kết luận nghiệm thu.

## M1 – Kiểm thử luật trận (#49, NFR07)

- **Trước khi bổ sung kiểm tra đồng hồ** — Theo [xác nhận của Yến trên PR #55](https://github.com/phanyen06ym-ien/du-an-ma/pull/55#discussion_r5083622609), ngày 29/12/2026, Unity 6000.3.30f1 chạy EditMode trên commit `2faf7f768b53c7945770fd2444c3db87616891bf` đạt **86/86**, 0 thất bại, 0 bỏ qua.
- **Sau khi bổ sung kiểm tra đồng hồ** — Commit test `dc06168baf73e6c290dc5a7d602910ba2172db2e`, 2026-12-29 12:21:43Z (UTC), Unity 6000.3.30f1 trên Windows, EditMode đạt **86/86**, 0 thất bại, 0 bỏ qua. Khi người chơi hoặc đối thủ mất mạng cuối sát hạn, thời gian còn lại giữ nguyên sau cả hai lần cập nhật 0,02 giây và 600 giây.

Xem [danh sách kết quả](M1-evidence/EDITMODE-49.md) và [mã kiểm thử](../../Assets/_Project/Tests/EditMode/MatchManagerTests.cs).

Bổ sung 11 ca cho MatchManager so với bộ gốc. Năm ca kiểm tra ba kết quả khi hết giờ và mất mạng cuối sát hạn. Sáu ca còn lại kiểm tra hồi sinh trùng thời điểm hết giờ, chơi lại khi đang chờ hồi sinh, chạy đủ 600 giây theo bước 0,02 giây và hai bên cùng mất cả ba mạng. Trong các tình huống kết thúc, MatchEnded chỉ phát một lần cho mỗi trận dù tiếp tục cập nhật đồng hồ.
