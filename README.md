# Dự án ma

Dự án game làm bằng Unity. **Ý tưởng game chưa chốt** (đang ở Giai đoạn 1: lên kế hoạch).

## Thông tin kỹ thuật

| Mục | Giá trị |
|---|---|
| Engine | Unity 6.3 LTS (6000.3.30f1) |
| Đồ họa | URP (Universal 3D) |
| Ngôn ngữ | C#, viết bằng VS Code |
| Mô hình 3D | Blender 5.2 LTS, xuất `.fbx` |
| File nặng | Git LFS |

## Cấu trúc thư mục

```
Assets/
├── _Project/          ← mọi thứ của dự án
│   ├── Scenes/
│   ├── Scripts/  (Player, Enemy, Managers, UI)
│   ├── Prefabs/
│   ├── Materials/
│   ├── Models/
│   ├── Animations/
│   ├── Audio/
│   └── UI/
└── ThirdParty/        ← asset tải về
Packages/              ← danh sách package
ProjectSettings/       ← cài đặt project
```

## Quy trình làm việc

Đọc [CONTRIBUTING.md](CONTRIBUTING.md) trước khi code. Tóm tắt:

- `main`: bản ổn định, chỉ cập nhật khi phát hành. **Không push thẳng.**
- `develop`: nhánh phát triển chung. **Không push thẳng.**
- Mỗi việc làm trên một nhánh riêng `feature/...`, `fix/...`, rồi tạo **Pull Request** vào `develop`.

## Lộ trình

- [x] Giai đoạn 0: Chuẩn bị công cụ
- [ ] Giai đoạn 1: Lên kế hoạch (thể loại, core loop, thắng/thua)
- [ ] Giai đoạn 2: Dựng khung (sàn đấu, điều khiển, va chạm)
- [ ] Giai đoạn 3: Gameplay (Enemy AI, Wave/Spawner, Health & Power-ups)
- [ ] Giai đoạn 4: UI và lưu dữ liệu
- [ ] Giai đoạn 5: Mỹ thuật, nhân vật, âm thanh, hiệu ứng
- [ ] Giai đoạn 6: Kiểm thử, tối ưu, xuất bản
