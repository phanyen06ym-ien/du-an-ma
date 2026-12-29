# Quản lý thay đổi

Mọi thay đổi về phạm vi, luật chơi, lịch, chi phí hoặc tiêu chí nghiệm thu đều đi qua quy trình này. Sửa lỗi chính tả hoặc lỗi so với yêu cầu đã có thì không cần.

## Quy trình

1. Thành viên mở issue `change-request`, ghi lý do, lợi ích, công sức, rủi ro và mốc bị ảnh hưởng.
2. Hậu ghi ảnh hưởng đến [lịch](GANTT.md) và [rủi ro](RISK-REGISTER.md).
3. Cả nhóm bàn ở Sprint Planning hoặc Sprint Review. Ba thành viên giữ vai trò ban kiểm soát thay đổi.
4. Yến duyệt, hoãn hoặc từ chối kèm lý do.
5. Khi duyệt, cập nhật SRS, WBS, Gantt và ca kiểm thử trong cùng một PR. Báo lại trên nhóm Zalo.

Ghi quyết định Online trước M3. Từ M4 chỉ hoàn thiện nội dung đã duyệt, sửa lỗi và tối ưu.

## Quản lý cấu hình

| Thành phần | Nơi quản lý | Quy tắc |
|---|---|---|
| Mã nguồn, scene, tài liệu | Git, nhánh `develop` | Chỉ thay đổi qua PR |
| Phiên bản Unity và package | `ProjectVersion.txt`, `manifest.json`, `packages-lock.json` | Đổi phiên bản phải có issue riêng |
| APK | Drive, sau này GitHub Release | Ghi SHA-256, Version Code và commit nguồn |
| Mốc phát hành | Tag Git | Chỉ gắn trên commit đã kiểm thử |

## Nhật ký thay đổi

| Ngày | Thay đổi | Ảnh hưởng | Nguồn | Người duyệt |
|---|---|---|---|---|
| 29/12/2026 | Tiêu chí chơi thử M1 giảm từ ba người xuống tối thiểu một người chơi trên điện thoại | Phản hồi về độ vui chưa đại diện, xem R06 | [#52](https://github.com/phanyen06ym-ien/du-an-ma/issues/52), [#57](https://github.com/phanyen06ym-ien/du-an-ma/pull/57) | Yến xác nhận khi review |
| 29/12/2026 | Chuyển việc cân chỉnh lực đẩy từ M1 sang M2, gói 2.3 | Thêm việc cho Sprint 4, tính vào ước lượng M2. M1 không đổi | [#53](https://github.com/phanyen06ym-ien/du-an-ma/issues/53), [phản hồi #52](../06-milestone-reports/M1-Prototype/README.md) | Yến |
| 30/12/2026 | Hoãn thử trên Android 7.1 (NFR04) từ M1 sang M4 | Chưa xác nhận game chạy trên bản Android thấp nhất đã công bố. Cần có máy hoặc giả lập trước M4 | [#53](https://github.com/phanyen06ym-ien/du-an-ma/issues/53), [biên bản M1](../06-milestone-reports/M1-Prototype/README.md) | Yến |
