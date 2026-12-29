# Dự toán và theo dõi chi phí

**Giả định** · 3 người × 10 giờ/tuần × 12 tuần = 360 giờ. Đơn giá giả lập 50.000 đồng/giờ. Ngân sách khi hoàn thành (BAC) là 18.000.000 đồng quy đổi, trước dự phòng. Đây không phải tiền nhóm phải chi.

## Các loại chi phí

| Loại | Nội dung | Cách ghi |
|---|---|---|
| Trực tiếp, quy đổi | Giờ công của ba thành viên | Theo mã WBS, khi đóng issue |
| Trực tiếp, thực chi | Tài nguyên, dịch vụ, phí phát hành nếu có | Ngày, số tiền, chứng từ. Hỏi ý kiến nhóm trước khi mua |
| Gián tiếp | Điện, mạng, máy cá nhân | Không tính, ghi rõ là đã loại |
| Dự phòng | Chưa chốt mức | Yến đề xuất dựa trên [sổ rủi ro](RISK-REGISTER.md) |

## Giá trị kế hoạch theo Sprint

Chia đều theo giả định 30 giờ mỗi tuần cho cả nhóm. PV lũy kế là đường cơ sở để so sánh.

| Sprint | Giờ kế hoạch | Giờ lũy kế | PV lũy kế (đồng) |
|---|---:|---:|---:|
| 1 | 60 | 60 | 3.000.000 |
| 2 | 30 | 90 | 4.500.000 |
| 3 | 60 | 150 | 7.500.000 |
| 4 | 30 | 180 | 9.000.000 |
| 5 | 30 | 210 | 10.500.000 |
| 6 | 60 | 270 | 13.500.000 |
| 7 | 30 | 300 | 15.000.000 |
| 8 | 30 | 330 | 16.500.000 |
| 9 | 30 | 360 | 18.000.000 |

## Theo dõi bằng giá trị thu được

Công thức theo chương IV môn Quản lý dự án.

| Chỉ số | Cách tính | Cách đọc |
|---|---|---|
| EV | Tổng giá trị kế hoạch của các gói đã xong | Gói chưa nghiệm thu tính 0 |
| AC | Giờ thực tế × 50.000 + tiền thực chi | |
| CV, CPI | EV − AC, EV / AC | CPI dưới 1 là tốn hơn dự toán |
| SV, SPI | EV − PV, EV / PV | SPI dưới 1 là chậm hơn kế hoạch |
| ETC | BAC − EV, hoặc (BAC − EV) / CPI nếu độ lệch còn tiếp diễn | Chi phí còn cần |
| EAC | AC + ETC | Tổng chi phí dự báo |

**Tình trạng 30/12/2026.** Chưa tính được EV và AC của M1. 16 gói chưa có giờ ước lượng, nhóm chưa có bảng giờ thực tế. Số gói đã xong 16/16 không thay cho EV vì các gói không bằng nhau. Không ước ngược số liệu M1.

**Từ Sprint 3** · Ước lượng từng gói từ dưới lên theo [Gantt](GANTT.md). Mỗi người ghi giờ khi đóng issue. Hậu cập nhật bảng dưới vào cuối Sprint.

| Sprint | PV | EV | AC | CPI | SPI | Hành động |
|---|---|---|---|---|---|---|
| 3 | — | — | — | — | — | — |

Khi đã có giờ ước lượng riêng cho các gói, tính lại PV theo gói để PV và EV dùng cùng một cơ sở.
