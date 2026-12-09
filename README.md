# Dự án ma

Game Block: bắn súng trong đấu trường, làm bằng Unity.

## Thông tin kỹ thuật

| Mục | Giá trị |
|---|---|
| Engine | Unity 6.3 LTS |
| Render pipeline | URP (Universal 3D) |
| Ngôn ngữ | C# |
| Mô hình 3D | Blender, xuất `.fbx` |
| Quản lý file nặng | Git LFS |

## Bắt đầu (lần đầu tiên trên máy mới)

1. Cài **Git**, **Git LFS**, **Unity Hub** và **Unity 6.3 LTS**.
2. Bật Git LFS (chỉ làm một lần):
   ```bash
   git lfs install
   ```
3. Tải repo về:
   ```bash
   cd D:/GameDev
   git clone https://github.com/phanyen06ym-ien/du-an-ma.git
   cd du-an-ma
   git checkout develop
   ```
4. Cài Smart Merge của Unity để gộp Scene/Prefab ít lỗi (sửa đường dẫn cho đúng bản Unity trên máy):
   ```bash
   git config merge.unityyamlmerge.name "Unity SmartMerge"
   git config merge.unityyamlmerge.driver "'D:/Unity/Editors/6000.3.xf1/Editor/Data/Tools/UnityYAMLMerge.exe' merge -p %O %B %A %A"
   git config merge.unityyamlmerge.recursive binary
   ```
5. Mở Unity Hub → **Add → Add project from disk** → chọn thư mục `du-an-ma`.

## Cấu trúc thư mục

```
Assets/
├── _Project/
│   ├── Scenes/
│   ├── Scripts/
│   │   ├── Player/
│   │   ├── Enemy/
│   │   ├── Managers/
│   │   └── UI/
│   ├── Prefabs/
│   ├── Materials/
│   ├── Models/
│   ├── Animations/
│   ├── Audio/
│   └── UI/
└── ThirdParty/
```

## Quy trình làm việc

Đọc kỹ [CONTRIBUTING.md](CONTRIBUTING.md) trước khi code. Tóm tắt:

- `main`: bản ổn định, chỉ cập nhật khi phát hành. **Không push thẳng.**
- `develop`: nhánh phát triển chung. **Không push thẳng.**
- Mỗi việc làm trên một nhánh riêng `feature/...`, `fix/...`, rồi tạo **Pull Request** vào `develop`.

## Lộ trình

- [ ] Giai đoạn 0: Chuẩn bị công cụ
- [ ] Giai đoạn 1: Lên kế hoạch (thể loại, core loop, thắng/thua)
- [ ] Giai đoạn 2: Dựng khung (sàn đấu, điều khiển, va chạm)
- [ ] Giai đoạn 3: Gameplay (Enemy AI, Wave/Spawner, Health & Power-ups)
- [ ] Giai đoạn 4: UI và lưu dữ liệu
- [ ] Giai đoạn 5: Mỹ thuật, nhân vật, âm thanh, hiệu ứng
- [ ] Giai đoạn 6: Kiểm thử, tối ưu, xuất bản
