# Quy trình làm việc

## 1. Các nhánh

| Nhánh | Dùng để | Ai được đổi |
|---|---|---|
| `main` | Bản ổn định, chơi được | Chỉ qua Pull Request từ `develop` (hoặc `hotfix/...`) |
| `develop` | Nhánh phát triển chung | Chỉ qua Pull Request |
| `feature/<ten-ngan>` | Tính năng mới | Người làm tính năng |
| `fix/<ten-ngan>` | Sửa lỗi | Người sửa lỗi |
| `art/<ten-ngan>` | Model, ảnh, âm thanh | Người làm mỹ thuật |
| `docs/<ten-ngan>` | Tài liệu | Người viết tài liệu |
| `chore/<ten-ngan>` | Cấu hình repo, CI, package | Người được giao |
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

Theo chuẩn [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/):

```
<loai>(<pham-vi>): <mo ta ngan>

[than commit, khong bat buoc]

[chan commit, khong bat buoc, vi du: Closes #9]
```

**Loại** (theo bộ chuẩn `@commitlint/config-conventional`):

| Loại | Khi nào dùng |
|---|---|
| `feat` | Thêm tính năng, kể cả thêm model, ảnh, âm thanh mới |
| `fix` | Sửa lỗi, kể cả sửa asset bị lỗi |
| `docs` | Chỉ sửa tài liệu |
| `style` | Chỉ đổi định dạng code (khoảng trắng, xuống dòng), không đổi chức năng |
| `refactor` | Viết lại code, không thêm tính năng, không sửa lỗi |
| `perf` | Tối ưu hiệu năng |
| `test` | Thêm hoặc sửa test |
| `build` | Cài, nâng package Unity, đổi cài đặt build |
| `ci` | Sửa GitHub Actions |
| `chore` | Việc khác không thuộc các loại trên |
| `revert` | Hoàn tác một commit trước đó |

**Phạm vi** (không bắt buộc, theo thư mục `Assets/_Project/Scripts/` và các mảng của game): `core`, `player`, `input`, `camera`, `physics`, `combat`, `match`, `net`, `audio`, `ui`, `level`, `art`, `project`.

**Quy tắc:**
- Loại và phạm vi viết thường. Mô tả viết tiếng Việt không dấu, ngắn (dưới 72 ký tự), không chấm cuối câu.
- Mô tả nói việc đã làm: `them ...`, `sua ...`, `bo ...`.
- Thay đổi làm hỏng tương thích (ví dụ đổi cấu trúc file luật trận): thêm `!` sau loại hoặc phạm vi, và ghi `BREAKING CHANGE: ...` ở chân commit.
- **Tiêu đề Pull Request cũng phải theo chuẩn này**, vì khi Squash and merge, tiêu đề PR trở thành commit trên `develop`. GitHub Actions sẽ tự kiểm tra tiêu đề PR; sai chuẩn thì không merge được.

Ví dụ:
- `feat(input): them joystick ao di chuyen nhan vat`
- `feat(level): them san dau lo lung cho scene thu nghiem`
- `feat(art): them model nhan vat chinh`
- `fix(physics): sua nhan vat xuyen qua san khi roi nhanh`
- `build: nang Input System len 1.20.1`
- `docs: chot luat choi 100 HP, 3 mang, 600 giay`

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

**Ai được tạo Issue nào:**

| Loại Issue | Nhãn | Ai tạo | Tiêu đề |
|---|---|---|---|
| Phát triển: tính năng, sàn đấu, model, âm thanh, UI | `gameplay`, `level`, `camera`, `ui`, `art`, `test` | Chỉ Product Owner (Yến) | `feat(pham-vi): mo ta` |
| Báo lỗi | `bug` | Ai cũng được, dùng mẫu **Báo lỗi** | `fix(pham-vi): mo ta loi` |

Người khác muốn thêm việc phát triển thì nhắn Product Owner, hoặc mở Issue nhãn `change-request` để nhóm bàn ở Sprint Planning. Issue phát triển do người khác tạo sẽ được Product Owner đổi sang `change-request` hoặc đóng kèm lý do.

**Mỗi Issue cần có:**
- Tiêu đề theo Conventional Commits (mục 3).
- Mô tả: làm gì, vì sao cần.
- Tiêu chí chấp nhận dạng `- [ ]`, mỗi dòng kiểm tra được đúng hoặc sai. Ví dụ: `- [ ] Rơi khỏi sân thì trừ 1 mạng`.
- Nhãn và Milestone (M1–M5).
- Người làm: tự gán tên mình khi nhận việc ở Sprint Planning.

**Khi làm:**
- Không làm việc chưa có Issue, trừ sửa nhỏ dưới 10 phút.
- Ghi `Closes #so-issue` trong mô tả PR để Issue tự đóng khi merge.
- Issue chỉ được đóng khi đã tích hết tiêu chí chấp nhận.
