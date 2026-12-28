# Báo cáo kiểm thử

Mỗi báo cáo cần ghi mốc, commit, phiên bản APK và thiết bị.

Thống kê đạt, trượt, bị chặn và chưa chạy. Liệt kê lỗi mở, minh chứng và kết luận nghiệm thu.

## M1 – Kiểm thử luật trận (#49, NFR07)

Unity 6000.3.30f1 trên Windows, ngày 29/12/2026 (UTC+7). Bộ EditMode của bản tích hợp riêng đạt **86/86**, trượt 0, bỏ qua 0. Chưa phát hiện lỗi trong các ca đã chạy. Xem [danh sách kết quả](M1-evidence/EDITMODE-49.md) và [mã kiểm thử](../../Assets/_Project/Tests/EditMode/MatchManagerTests.cs).

Nguồn tham chiếu của bản thử là `342a37f0dc75e296e61df9f7c2ba43479ad4c890` và `dea4cc69a82105bd724f37bdaf9ade8cf30fa15c`. Bản tích hợp cục bộ chưa có commit riêng. Cần chạy lại trên commit PR trước khi nghiệm thu.

Bổ sung 11 ca cho MatchManager so với bộ gốc. Năm ca kiểm tra ba kết quả khi hết giờ và mất mạng cuối sát hạn. Sáu ca còn lại kiểm tra hồi sinh trùng thời điểm hết giờ, chơi lại khi đang chờ hồi sinh, chạy đủ 600 giây theo bước 0,02 giây và hai bên cùng mất cả ba mạng. Trong các tình huống kết thúc, MatchEnded chỉ phát một lần cho mỗi trận dù tiếp tục cập nhật đồng hồ.

Để kiểm chứng trên commit mới, mở Window → General → Test Runner → EditMode → Run All, lưu XML và ghi SHA cùng kết quả thực tế.
