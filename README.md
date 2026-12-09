# Dự án ma

Dự án game làm bằng Unity. Nội dung game **chưa quyết**, cả nhóm sẽ chốt khi đủ 3 thành viên.
Kế hoạch và các quyết định ghi tại [docs/KE-HOACH.md](docs/KE-HOACH.md).

## Thành viên

| Thành viên | GitHub | Vai trò |
|---|---|---|
| | | |
| | | |
| | | |

## Mở project lần đầu

1. Cài Git, Git LFS, Unity Hub và **đúng phiên bản Unity** ghi trong `ProjectSettings/ProjectVersion.txt`.
2. Tải repo và chuyển sang nhánh `develop`:
   ```bash
   git lfs install
   git clone https://github.com/phanyen06ym-ien/du-an-ma.git
   cd du-an-ma
   git checkout develop
   ```
3. Unity Hub → **Add** → **Add project from disk** → chọn thư mục `du-an-ma`.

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
docs/                  ← tài liệu kế hoạch
```

## Quy trình làm việc

Đọc [CONTRIBUTING.md](CONTRIBUTING.md) trước khi code. Tóm tắt:

- `main`: bản ổn định, chỉ cập nhật khi phát hành. **Không push thẳng.**
- `develop`: nhánh phát triển chung. **Không push thẳng.**
- Mỗi việc làm trên một nhánh riêng `feature/...`, `fix/...`, `docs/...`, rồi tạo **Pull Request** vào `develop`.

## Lộ trình

- [x] Giai đoạn 0: Chuẩn bị công cụ
- [ ] Giai đoạn 1: Lên kế hoạch (thể loại, core loop, thắng/thua)
- [ ] Giai đoạn 2: Dựng khung (màn chơi, điều khiển, va chạm)
- [ ] Giai đoạn 3: Gameplay
- [ ] Giai đoạn 4: UI và lưu dữ liệu
- [ ] Giai đoạn 5: Mỹ thuật, nhân vật, âm thanh, hiệu ứng
- [ ] Giai đoạn 6: Kiểm thử, tối ưu, xuất bản
