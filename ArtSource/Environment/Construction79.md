# Sân công trường M2 · #79

Mở `Assets/_Project/Scenes/Gameplay/SC_Prototype.unity` trong Unity 6000.3.30f1. Ảnh [Unity](Construction79-Unity.png) chụp bằng camera của scene trong Editor trước khi chạy trận. Hai khối xanh và đỏ là nhân vật M1. Xem thêm [phối cảnh Blender](Construction79-Fog-View.png) và [góc cao](Construction79-Fog-Angle.png).

## Tỉ lệ và va chạm

- Mặt sàn ở Y = 0. BoxCollider 12 × 1 × 12 m giữ nguyên phạm vi M1. Hai điểm xuất hiện ở (−3, 0.6, 0) và (3, 0.6, 0), cách nhau 6 m. Nhân vật mẫu #74 cao 1,8 m. Tọa độ xuất hiện vẫn theo tâm khối M1.
- Bệ cẩu nằm ngoài vùng chơi. Xe cẩu, quả tạ và đạo cụ chỉ trang trí, không tạo thêm mặt đứng hay chặn đường rơi. KillZone là trigger 40 × 3 × 40 m ở Y = −6.
- Unity dùng một mesh 13.380 tam giác, một vật liệu URP Lit cho sân và một ảnh nền riêng. Màu chân cột chuyển dần sang màu mây theo chiều cao. Các dải sương trong Blender chỉ dùng khi render.

## Kiểm thử trên Windows

Unity Test Runner đạt 10/10 PlayMode và 86/86 EditMode. Chạy lại hai ca trong `PrototypeSceneTests` để kiểm tra sân.

| Ca | Kết quả |
|---|---|
| ConstructionArenaKeepsSpawnAndCameraAfterEdgeFall | Hai nhân vật xuất hiện trên sàn. Người chơi đứng sát mép trái, rơi qua trigger do trọng lực, còn 2 mạng. Đối thủ còn 3. Camera giữ độ cao, bám lại người chơi khi hồi sinh đúng điểm. |
| PrototypeStartsRespawnsAndReplays | Đối thủ mất từng mạng qua KillZone, hồi sinh khi còn mạng. Trận kết thúc và chơi lại được. |

Galaxy A23 (Android 12), ba lượt 60 giây đạt 44,89 / 44,89 / 44,90 FPS. Trung bình 44,90 FPS, đạt tối thiểu 30 FPS, còn dưới mục tiêu 45 FPS. Giới hạn thử nghiệm 60 FPS. [Ảnh và số liệu](../../docs/04-testing/M2-evidence/arena79/README.md)

## Xuất lại từ Blender 5.2.2

Chạy từ thư mục trống, thay đường dẫn bằng vị trí hai file trong `ArtSource/Environment`.

```powershell
blender -b "D:/path/Construction79-Fog.blend" --python-exit-code 1 -P "D:/path/export_arena.py"
```

Chép `ConstructionArena.fbx` vào `Assets/_Project/Models/Environment` và ba PNG vào `Assets/_Project/Materials/Environment`, giữ các file .meta. Kiểm tra xe cẩu ở phía trái, quả tạ phía sau vị trí người chơi và mặt sân trùng cạnh trên của collider.
