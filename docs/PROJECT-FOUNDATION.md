# Khung dự án và cấu hình tài nguyên

Trạng thái: Đề xuất kỹ thuật cho nhánh `feature/project-foundation`, đích PR `develop`. Cơ sở: commit develop `99bddfa1fb7e60fc4d3a631ef138a457ce448316`.

## 1. Mục tiêu và phạm vi

Chuẩn bị nền tảng cho game đối kháng vật lý 3D, Mobile-first, online/offline; camera trên cao nhìn chéo bám theo người chơi. Nhóm đã chốt luật: 100 HP, 3 mạng, trận tối đa 600 giây, rơi khỏi sân mất 1 mạng, hết mạng thì thua. Luật đầy đủ xem [GAME-RULES.md](02-mobile-development/GAME-RULES.md). Công việc này chỉ tổ chức tài nguyên, không triển khai luật, scene, model hay multiplayer; không thay đổi KE-HOACH.md.

## 2. Môi trường giữ nguyên

- Unity Editor `6000.3.30f1`; URP `17.3.0`; Input System `1.20.1`; Cinemachine `3.1.8`.
- Quality Mobile/PC đang có trong `Assets/Settings`, render scale 0.8/1.0; giữ nguyên các pipeline và ProjectSettings.
- Physics: gravity Y -9.81, fixed timestep 0.02s (50 Hz), solver 6/1; chỉ điều chỉnh sau khi có thử nghiệm ragdoll trên điện thoại.
- Git LFS, .gitignore, package manifest/lock và scene mẫu giữ nguyên. Không commit Library, Temp, Logs, Builds.

## 3. Tổ chức tài nguyên

| Đường dẫn (dưới Assets/_Project) | Mục đích |
|---|---|
| Models/Characters, Environment, Props | FBX và mesh nhân vật, map, vật phẩm |
| Animations/Characters, Controllers | Clip và Animator Controller |
| Materials/Characters, Environment, Props, Physics | Material URP và physics material |
| Textures/Characters, Environment, Props, UI | Texture theo nhóm |
| Prefabs/Characters, Environment, Props, UI | Prefab tái sử dụng |
| Scenes/Development, Gameplay, UI | Scene thử nghiệm, đấu trường, menu |
| Scripts/Core, Player, Enemy, Managers, UI | Hạ tầng và các nhóm có sẵn |
| Scripts/Camera, Input, Physics, Combat, Gameplay, Match, Networking, Audio | Module mở rộng; chưa có gameplay |
| Settings/Match | Dữ liệu cấu hình trận sau này |
| UI/Fonts, Icons, Screens | Tài nguyên giao diện |
| Audio/Music, SFX, Ambience | Nhạc, hiệu ứng ngắn, âm nền dài |
| VFX, Editor, Tests/EditMode, Tests/PlayMode | Hiệu ứng, công cụ editor và vị trí test tương lai |

`ArtSource/` lưu .blend ngoài Assets. `Assets/ThirdParty/` giữ nguyên, chỉ dành cho tài nguyên bên ngoài được cấp phép. Không sửa trực tiếp asset bên thứ ba khi có thể tách bản tùy biến. Không tạo thư mục Resources dùng chung nếu chưa có nhu cầu tải runtime.

## 4. Cấu hình import tự động

Script `Assets/_Project/Editor/ProjectAssetImportDefaults.cs` áp dụng khi import asset mới chưa có metadata (`importSettingsMissing`). Phạm vi giới hạn trong các thư mục nêu dưới đây. Không sửa asset hiện có, không ép reimport, không thay đổi ThirdParty. Unity Editor lưu cấu hình vào `.meta`; commit kèm file asset để đồng đội nhận đúng cấu hình.

| Tài nguyên | Giá trị tự động |
|---|---|
| Model trong Models/ hoặc Animations/ | Import Cameras/Lights tắt, Read/Write tắt; không ép Rig, Scale, Animation |
| Textures/Characters | Max Size 1024 |
| Textures/Environment | Max Size 2048 |
| Textures/Props hoặc Textures/UI | Max Size 512 |
| UI/Icons | Max Size 256 |
| Texture trong nhóm trên (Default/NormalMap/Sprite) | Compressed, Read/Write tắt; UI (trừ NormalMap): Sprite Single, no mipmaps, NPOT None |
| Audio/SFX | Decompress On Load + ADPCM (dành cho clip ngắn) |
| Audio/Music, Audio/Ambience | Streaming + Vorbis, quality 0.7 (dành cho clip dài) |

Giới hạn texture là cấu hình mặc định, không phải giới hạn dung lượng tuyệt đối. Các override theo nền tảng được tôn trọng; chưa ép ASTC hay ETC2. Normal map cần kiểm tra Texture Type; texture data phải kiểm tra sRGB, không tự suy đoán. UI atlas hoặc texture đặc biệt chỉnh thủ công trong Inspector. SFX dài nên chuyển sang chế độ nén phù hợp sau khi đo RAM. Với mesh cần đọc runtime, convex collider hoặc công cụ đặc biệt, kiểm tra và bật Read/Write nếu cần. Kiểm tra Rig Humanoid/Generic, skin weights, scale, mesh bounds, vật liệu URP và collider theo model. Không bắt buộc giảm polygon tự động.

## 5. Quy tắc tên và quyền sử dụng

Tên file không dấu, không khoảng trắng, PascalCase cho script. Ví dụ `Human_Base.fbx`, `MAT_HumanBody.mat`, `T_Human_BaseColor.png`, `PF_Player.prefab`, `SC_FloatingArena.unity`, `SFX_Punch01.wav`. Mỗi tài nguyên ngoài cần ghi nguồn URL, tác giả, giấy phép, phạm vi sử dụng và thay đổi. Không commit model trích xuất từ trò chơi thương mại nếu chưa được phép. Dùng asset tự tạo/được cấp phép; model Human tải về chỉ thử nghiệm riêng nếu quyền phân phối chưa rõ.

## 6. Kiểm thử trước khi merge

- [ ] Mở bằng Unity đúng phiên bản, đợi compile; không có lỗi đỏ trong Console.
- [ ] Menu Tools > Project Foundation > Check Folders báo đủ thư mục.
- [ ] Import FBX thử tự tạo vào Models/Characters, xem Model Inspector (Cameras/Lights/Read Write tắt); kiểm tra rig và scale không bị ép.
- [ ] Import ảnh thử mới vào từng nhóm texture, xem Max Size và Compression; icon là Sprite, mipmaps tắt.
- [ ] Import WAV ngắn vào SFX, clip dài vào Music; kiểm tra Load Type và Compression Format.
- [ ] Thay đổi một setting bằng Inspector rồi Reimport; xác nhận setting thủ công được giữ. Import file bên ThirdParty không bị áp chính sách. Kiểm tra trường hợp file đã có meta từ trước.
- [ ] Bấm Play scene mẫu; kiểm tra Console, thoát Play, kiểm tra git status không có thay đổi ngoài phạm vi.
- [ ] Build Android/kiểm thử trên thiết bị sau khi tích hợp gameplay; mục tiêu 30 FPS, hướng 60 FPS (chưa đo).

Chỉ commit tài nguyên kiểm thử nếu cần; nếu dùng file tạm, xóa cùng .meta trước khi commit. Bộ khung được kiểm tra tĩnh về cấu trúc, chưa chạy Unity Editor hoặc build trên thiết bị tại thời điểm bàn giao.

## 7. Tài liệu kỹ thuật

- [Unity AssetPostprocessor](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AssetPostprocessor.html)
- [OnPreprocessAsset / importSettingsMissing](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AssetPostprocessor.OnPreprocessAsset.html)
- [ModelImporter](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/ModelImporter.html)
- [TextureImporter](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/TextureImporter.html)
- [AudioImporterSampleSettings](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioImporterSampleSettings.html)
