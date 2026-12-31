# Game Design Document

Tài liệu mô tả game mà nhóm sẽ làm: chơi thế nào, trông ra sao và gồm những gì. Yêu cầu kiểm tra được nằm ở [SRS.md](SRS.md).

- **Tên tạm:** Dự án ma
- **Người phụ trách:** Yến (Product Owner)
- **Issue:** #24

Mục nào nhóm chưa quyết thì ghi "Chưa chốt" và gom ở mục 14.

## 1. Tổng quan

> Đẩy đối thủ rơi khỏi sàn đấu lơ lửng trước khi hết giờ.

| | |
|---|---|
| Thể loại | Đối kháng vật lý 3D |
| Nền tảng | Android, màn hình ngang |
| Số người chơi | Bản đầu: 1 người đấu với 1 máy, offline |
| Thời lượng trận | Tối đa 600 giây |
| Công cụ | Unity 6000.3.30f1, URP |

**Điểm chính của game:** mọi cú đẩy đều do vật lý quyết định. Người chơi thắng nhờ chọn đúng hướng, đúng lúc và đứng đúng chỗ, không nhờ thuộc chuỗi nút bấm.

## 2. Đối tượng người chơi

Người chơi điện thoại muốn vào trận nhanh, luật dễ hiểu và chơi được bằng một joystick. Độ tuổi cụ thể: Chưa chốt.

## 3. Trải nghiệm mong muốn

Trình bày theo khung MDA (Mechanics, Dynamics, Aesthetics):

| Tầng | Trong game |
|---|---|
| Cơ chế | Di chuyển bằng joystick, va chạm đẩy nhau, sàn không có tường, 3 mạng, đồng hồ |
| Diễn biến | Ép đối thủ ra mép, né để đối thủ lao quá đà, giữ lợi thế mạng khi gần hết giờ |
| Cảm xúc | Căng khi đứng sát mép, vui khi đối thủ rơi, muốn chơi lại ngay |

Câu hỏi mà M1 phải trả lời: **đẩy nhau cho rơi khỏi sân có vui không?**

## 4. Vòng lặp chơi

```mermaid
flowchart LR
    A[Áp sát đối thủ] --> B[Đẩy về phía mép]
    B --> C{Có ai rơi?}
    C -- Chưa --> A
    C -- Có --> D[Mất 1 mạng]
    D --> E{Còn mạng?}
    E -- Còn --> F[Hồi sinh] --> A
    E -- Hết --> G[Kết quả] --> H[Chơi lại]
```

## 5. Điều khiển

| Thao tác | Cách làm | Mốc | Trạng thái |
|---|---|---|---|
| Di chuyển | Joystick ảo góc dưới bên trái | M1 | PR #22 |
| Đẩy | Lao vào đối thủ, không có nút riêng | M1 | Chưa làm |
| Đấm | Nút bên phải màn hình | M2 | FR18 |
| Túm và ném | | | Chưa chốt |
| Nhảy | | | Chưa chốt |

Thả joystick thì nhân vật dừng. Trong Unity Editor có thể dùng phím WASD để thử. Chi tiết: [MOBILE-INPUT.md](MOBILE-INPUT.md).

## 6. Luật trận

Toàn bộ luật nằm ở [GAME-RULES.md](GAME-RULES.md): số mạng, HP, thời gian, cách mất mạng và cách tính thắng thua. Tài liệu này không chép lại để tránh có hai bản khác nhau.

## 7. Nhân vật

| Mốc | Hình dạng | Chuyển động |
|---|---|---|
| M1 | Khối vuông màu xanh, `PF_Player` | Rigidbody, khóa xoay |
| M2 | Model do Yến làm bằng Blender | Chốt sau thử nghiệm ragdoll |

Thông số đang thử ở PR #22, sẽ chỉnh sau khi chơi thử:

| Thông số | Giá trị |
|---|---|
| Tốc độ tối đa | 5 m/s |
| Gia tốc | 40 m/s² |

Bản đầu có 1 nhân vật. Thử nghiệm ragdoll: [RAGDOLL.md](RAGDOLL.md).

## 8. Đối thủ máy

Bản đầu người chơi đấu với 1 nhân vật do máy điều khiển, dùng chung luật, tốc độ và số mạng với người chơi.

Hành vi tối thiểu từ M2 (FR21, #64), ưu tiên tránh mép trước khi truy đuổi.

1. Tiến lại gần người chơi.
2. Đấm khi vào tầm và đẩy người chơi về phía mép qua va chạm.
3. Quay vào giữa khi chính mình đứng sát mép.

M2 thay khối đứng yên của M1 bằng đối thủ máy. Số mức khó vẫn để mở. Máy dùng cùng giới hạn di chuyển, tầm đấm và hồi chiêu với người chơi.

Trong trận, giữ joystick để di chuyển và chạm nút đấm bằng ngón khác. Nhân vật nghiêng theo đà, lấy lại thăng bằng sau va chạm. Khi hết giờ, HUD hiển thị kết quả theo thứ tự mạng rồi HP, bằng cả hai thì hòa. Nếu A đang chờ hồi sinh với 2 mạng và B đứng trên sân với 1 mạng thì A thắng ngay, không cần quay lại sân. Xem [luật trận](GAME-RULES.md), [thiết kế đấm](COMBAT-SYSTEM.md) và [kiểm chứng FR16–FR21](SRS.md).

## 9. Sàn đấu

| Thành phần | Thông số | Nguồn |
|---|---|---|
| Sàn | 12 × 12 m, dày 1 m, mặt trên ở Y = 0, không có tường | Issue #12, `PF_ArenaFloor` |
| KillZone | 40 × 3 × 40 m, tâm ở Y = -6 | PR #16 |
| Điểm xuất hiện | 2 điểm, cách nhau 6 m, quay mặt vào nhau | PR #16 |

Bản đầu có 1 sàn. Vật cản trên sàn: Chưa chốt.

## 10. Camera

Camera ở trên cao, nhìn chéo xuống và bám theo người chơi.

- Scene chính đang đặt camera cố định ở (0, 9, -11), nghiêng 43 độ (PR #16).
- Phần bám theo nhân vật chưa làm, dự kiến dùng Cinemachine.
- Người chơi phải luôn thấy mép sàn gần mình nhất. Kích thước nhân vật trên màn hình không được thay đổi quá nhiều khi di chuyển. Lần thử trên điện thoại ở PR #22 đã gặp lỗi này.

## 11. Giao diện

| Màn hình | Nội dung | Mốc |
|---|---|---|
| Trong trận | Số mạng hai bên, đồng hồ, joystick | M1 |
| Kết quả | Thắng, thua hoặc hòa, nút chơi lại | M1 |
| Trong trận | Thanh HP hai bên, nút đấm | M2 |
| Menu chính, cài đặt | Bắt đầu, âm lượng, độ nhạy | M3 |

Bố cục và vùng an toàn: [UI-UX/README.md](UI-UX/README.md).

## 12. Hình ảnh và âm thanh

| Phần | M1 | Từ M2 |
|---|---|---|
| Hình ảnh | Khối cơ bản, màu trơn | Phong cách: Chưa chốt |
| Âm thanh | Không có | Tiếng va chạm, rơi, thắng thua, nhạc nền |

Tài nguyên lấy từ bên ngoài phải ghi nguồn và giấy phép theo mục 5 của [PROJECT-FOUNDATION.md](../PROJECT-FOUNDATION.md).

## 13. Phạm vi

| Mốc | Game có gì |
|---|---|
| M1 Prototype | Sàn, joystick, camera, đẩy nhau, 3 mạng, đồng hồ, kết quả |
| M2 Vertical slice | Một trận hoàn chỉnh với máy, nhân vật 3D, HP, đấm, âm thanh, giao diện |
| M3 Alpha | Đủ tính năng, có menu |
| M4 Beta | Đủ nội dung, sửa lỗi, tối ưu |
| M5 Gold | Phát hành APK đã ký |

**Không làm trong bản đầu:** thế giới mở, cửa hàng, chơi online. Riêng online nhóm sẽ quyết định lại trước M3.

**Đề xuất để sau:** thêm nhân vật và thêm sàn đấu. Bản đầu chỉ cần 1 nhân vật và 1 sàn.

Điều kiện qua mốc: [MILESTONES.md](../01-project-management/MILESTONES.md).

## 14. Chưa chốt

| Câu hỏi | Ai chốt | Cần trước |
|---|---|---|
| Có mấy mức độ khó? | Cả nhóm | Khi làm máy đối thủ |
| Có nút nhảy không? | Cả nhóm | Kết thúc M1 |
| Có túm và ném không? | Cả nhóm | Bắt đầu M2 |
| Sàn có vật cản không? | Hậu, Trung | Bắt đầu M2 |
| Phong cách hình ảnh | Yến | Trước khi làm model M2 |
| Độ tuổi người chơi, tên chính thức | Cả nhóm | Trước M4 |
| Có làm online không? | Cả nhóm | Trước M3 |

Các điểm chưa chốt về luật nằm ở mục 5 của [GAME-RULES.md](GAME-RULES.md).
