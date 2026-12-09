# Quy trình làm việc

## 1. Các nhánh

| Nhánh | Dùng để | Ai được đổi |
|---|---|---|
| `main` | Bản ổn định, chơi được | Chỉ qua Pull Request từ `develop` (hoặc `hotfix/...`) |
| `develop` | Nhánh phát triển chung | Chỉ qua Pull Request |
| `feature/<ten-ngan>` | Tính năng mới | Người làm tính năng |
| `fix/<ten-ngan>` | Sửa lỗi | Người sửa lỗi |
| `art/<ten-ngan>` | Model, ảnh, âm thanh | Người làm mỹ thuật |
| `hotfix/<ten-ngan>` | Sửa gấp lỗi trên `main` | Trưởng dự án |

Tên nhánh viết thường, không dấu, nối bằng gạch ngang. Ví dụ: `feature/player-movement`, `fix/enemy-stuck-wall`.

## 2. Các bước làm một việc

```bash
# 1. Cập nhật develop mới nhất
git checkout develop
git pull

# 2. Tạo nhánh mới
git checkout -b feature/player-movement

# 3. Làm việc, lưu Scene (Ctrl+S) rồi commit
git add .
git commit -m "feat(player): them di chuyen WASD"

# 4. Đẩy nhánh lên GitHub
git push -u origin feature/player-movement
```

5. Lên GitHub → **Compare & pull request** → chọn đích là `develop` → điền mẫu PR.
6. Chờ duyệt. Sửa theo góp ý (commit thêm vào cùng nhánh).
7. Được duyệt thì bấm **Squash and merge**. Nhánh tự xóa sau khi merge.

**Phát hành bản mới** (gộp `develop` vào `main`): tạo Pull Request từ `develop` vào `main`, chọn **Create a merge commit** (không dùng Squash, để hai nhánh không bị lệch lịch sử).

**Bảo vệ nhánh:** `main` và `develop` đã được khóa. Không ai push thẳng được, không xóa được, không force push được. Mọi thay đổi phải qua Pull Request và được chủ dự án duyệt.

## 3. Cách viết commit

Theo chuẩn Conventional Commits: `loai(pham-vi): mo ta ngan`

| Loại | Khi nào dùng |
|---|---|
| `feat` | Thêm tính năng |
| `fix` | Sửa lỗi |
| `art` | Thêm hoặc sửa model, ảnh, âm thanh |
| `refactor` | Sửa lại code, không đổi chức năng |
| `perf` | Tối ưu hiệu năng |
| `docs` | Sửa tài liệu |
| `chore` | Việc lặt vặt: cài package, đổi cài đặt |

Ví dụ:
- `feat(enemy): them AI duoi theo nguoi choi`
- `fix(wave): sua loi sinh quai trung vi tri`
- `art(player): them model nhan vat chinh`

## 4. Quy tắc riêng cho Unity

- **Lưu Scene và Project (Ctrl+S) trước khi commit.**
- **Luôn commit file `.meta`** đi kèm file gốc. Thiếu `.meta` sẽ làm mất liên kết trong Scene.
- **Không hai người cùng sửa một Scene một lúc.** Báo trước trong nhóm. Nên tách phần việc ra Prefab để ít đụng Scene.
- Không commit thư mục `Library/`, `Temp/`, `Logs/`, `Build/` (đã có `.gitignore` lo).
- File nặng (`.fbx`, `.png`, `.wav`…) tự đi qua Git LFS nhờ `.gitattributes`. Phải chạy `git lfs install` trên máy trước.
- Tên file và thư mục: không dấu, không khoảng trắng. Script đặt tên theo PascalCase: `PlayerController.cs`.

## 5. Quy tắc code C#

- Class, hàm, property: `PascalCase`
- Biến private: `_camelCase`. Biến cần chỉnh trong Inspector: `[SerializeField] private float _moveSpeed;`
- Một class một file, tên file trùng tên class.
- Không để `Debug.Log` thừa khi tạo PR.

## 6. Issue

- Mỗi lỗi hoặc tính năng tạo một **Issue** theo mẫu có sẵn.
- Ghi `Closes #so-issue` trong mô tả PR để issue tự đóng khi merge.
