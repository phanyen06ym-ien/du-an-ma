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
6. Chờ review: GitHub tự gán 2 người còn lại làm reviewer. Sửa theo góp ý (commit thêm vào cùng nhánh). Xem mục 7.
7. Được duyệt thì bấm **Squash and merge**. Nhánh tự xóa sau khi merge.

**Phát hành bản mới** (gộp `develop` vào `main`): tạo Pull Request từ `develop` vào `main`, chọn **Create a merge commit** (không dùng Squash, để hai nhánh không bị lệch lịch sử).

**Bảo vệ nhánh:** `main` và `develop` đã được khóa. Không ai push thẳng được, không xóa được, không force push được. Mọi thay đổi phải qua Pull Request và được một thành viên khác duyệt (xem mục 7).

## 3. Cách viết commit

Theo chuẩn [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/).

### 3.1. Cấu trúc

```
feat(input): them joystick ao
 │     │         │
 │     │         └─ Mô tả: làm gì, viết ngắn, không dấu
 │     └─ Phạm vi: phần nào của game (không bắt buộc)
 └─ Loại: kiểu thay đổi (bắt buộc)
```

Đầy đủ:

```
<loai>(<pham-vi>): <mo ta ngan>

[than commit, khong bat buoc]

[chan commit, khong bat buoc, vi du: Closes #9]
```

### 3.2. 11 loại commit

Theo bộ chuẩn `@commitlint/config-conventional`.

| Loại | Viết tắt của | Nghĩa | Khi nào dùng trong dự án | Ví dụ |
|---|---|---|---|---|
| `feat` | feature | Thêm tính năng mới | Thêm thứ người chơi thấy hoặc dùng được: joystick, camera, luật mất mạng, model, âm thanh | `feat(input): them joystick ao` |
| `fix` | fix | Sửa lỗi | Thứ đã có nhưng chạy sai: nhân vật xuyên sàn, đồng hồ đếm sai, model lỗi | `fix(physics): sua nhan vat xuyen qua san` |
| `docs` | documentation | Chỉ sửa tài liệu | Sửa README, CONTRIBUTING, file trong `docs/` | `docs: chot luat choi 100 HP, 3 mang, 600 giay` |
| `style` | style | Đổi định dạng code | Sửa thụt lề, khoảng trắng, xuống dòng. Game chạy y hệt trước | `style(player): sua thut le PlayerController` |
| `refactor` | refactor | Viết lại code cho gọn | Tách hàm, đổi tên biến cho dễ hiểu. Không thêm tính năng, không sửa lỗi | `refactor(match): tach dem gio ra class rieng` |
| `perf` | performance | Tối ưu hiệu năng | Giúp game chạy mượt hơn, tăng FPS, giảm RAM | `perf(physics): giam so lan tinh va cham` |
| `test` | test | Thêm hoặc sửa test | Viết test trong `Assets/_Project/Tests/` | `test(match): them test het 3 mang thi thua` |
| `build` | build | Cài đặt build, package | Cài hoặc nâng package Unity, đổi cài đặt build Android | `build: nang Input System len 1.20.1` |
| `ci` | continuous integration | Sửa máy chạy tự động | Sửa file trong `.github/workflows/` | `ci: them kiem tra tieu de PR` |
| `chore` | chore (việc vặt) | Việc khác | Không thuộc loại nào ở trên: sửa `.gitignore`, mẫu Issue, CODEOWNERS | `chore: them mau bao loi` |
| `revert` | revert | Hoàn tác | Bỏ một commit trước đó vì nó gây lỗi | `revert: bo "feat(camera): them rung man hinh"` |

Model, ảnh, âm thanh không có loại riêng: thêm mới dùng `feat(art)`, sửa dùng `fix(art)`.

**Hay nhầm giữa các loại:**
- **`feat` hay `fix`?** Trước đó chưa có thì là `feat`. Có rồi nhưng chạy sai thì là `fix`.
- **`refactor` hay `perf`?** Code gọn hơn mà game không nhanh hơn là `refactor`. Game nhanh hơn là `perf`.
- **`style` hay `refactor`?** Chỉ đổi khoảng trắng, xuống dòng là `style`. Đổi cấu trúc code là `refactor`.

### 3.3. 13 phạm vi (scope)

Phạm vi cho biết thay đổi nằm ở phần nào của game, lấy theo thư mục `Assets/_Project/` và các mảng việc của nhóm.

| Phạm vi | Phần nào của game | Thư mục liên quan | Ví dụ |
|---|---|---|---|
| `core` | Phần lõi dùng chung: quản lý game, sự kiện, tiện ích | `Scripts/Core/` | `feat(core): them GameManager` |
| `player` | Nhân vật người chơi: máu, trạng thái, hồi sinh | `Scripts/Gameplay/` | `feat(player): them hoi sinh sau khi roi` |
| `input` | Điều khiển: joystick ảo, nút bấm, cảm ứng | `Scripts/Input/` | `feat(input): them joystick ao` |
| `camera` | Camera: góc nhìn, bám theo nhân vật | `Scripts/Camera/` | `feat(camera): them camera tren cao nhin cheo` |
| `physics` | Vật lý: va chạm, lực đẩy, rơi | `Scripts/Physics/`, `Materials/Physics/` | `feat(physics): them luc day khi va cham` |
| `combat` | Đánh nhau: đòn đánh, trừ HP | `Scripts/Combat/` | `feat(combat): tru 10 HP khi trung don` |
| `match` | Luật trận: 3 mạng, 600 giây, thắng thua | `Scripts/Match/`, `Settings/Match/` | `feat(match): them dong ho 600 giay` |
| `net` | Chơi online | `Scripts/Networking/` | `feat(net): them ket noi 2 nguoi choi` |
| `audio` | Âm thanh: nhạc nền, hiệu ứng | `Scripts/Audio/`, `Audio/` | `feat(audio): them tieng va cham` |
| `ui` | Giao diện: số mạng, đồng hồ, menu, màn thắng/thua | `UI/` | `feat(ui): hien so mang tren man hinh` |
| `level` | Sàn đấu, scene, bản đồ | `Scenes/`, `Prefabs/` | `feat(level): them san dau lo lung` |
| `art` | Model, ảnh, animation, hiệu ứng hình ảnh | `Models/`, `Textures/`, `Animations/`, `VFX/`, `ArtSource/` | `feat(art): them model nhan vat chinh` |
| `project` | Cấu hình chung của project Unity | `ProjectSettings/`, `Assets/_Project/Editor/` | `chore(project): sua cai dat import asset` |

Phạm vi không bắt buộc. Thay đổi đụng nhiều phần hoặc không thuộc phần nào thì bỏ qua: `docs: cap nhat README`.

### 3.4. Quy tắc viết

| Quy tắc | Đúng | Sai |
|---|---|---|
| Loại và phạm vi viết thường | `feat(ui): ...` | `Feat(UI): ...` |
| Sau dấu `:` có một khoảng trắng | `feat: them menu` | `feat:them menu` |
| Mô tả tiếng Việt không dấu | `them dong ho` | `thêm đồng hồ` |
| Mô tả ngắn, dưới 72 ký tự | `them joystick ao` | `them joystick ao de nguoi choi co the di chuyen nhan vat tren dien thoai bang ngon tay` |
| Không chấm ở cuối | `sua loi camera` | `sua loi camera.` |
| Bắt đầu bằng việc đã làm | `them ...`, `sua ...`, `bo ...` | `joystick`, `camera moi` |
| Mỗi commit một việc | `feat(input): them joystick ao` | `feat: them joystick, camera, sua UI` |
| Đổi làm hỏng thứ cũ thì thêm `!` | `feat(match)!: doi cau truc file luat tran` | (không đánh dấu) |
| Tiêu đề PR theo cùng chuẩn | `feat(input): them joystick ao` | `Update PlayerController.cs` |

Dấu `!` dùng khi thay đổi làm hỏng thứ người khác đang dùng, ví dụ đổi tên biến trong file luật trận khiến script của người khác không chạy nữa. Khi đó ghi thêm ở chân commit: `BREAKING CHANGE: doi ten maxLives thanh livesPerMatch`.

**Tiêu đề Pull Request cũng phải theo chuẩn này**, vì khi Squash and merge, tiêu đề PR trở thành commit trên `develop`. GitHub Actions tự kiểm tra tiêu đề PR mỗi khi mở hoặc sửa PR (xem mục 7.5).

### 3.5. Ví dụ một vòng làm Issue #9

| Bước | Viết gì |
|---|---|
| Tên nhánh | `feature/joystick-ao` |
| Commit 1 | `feat(input): them joystick ao` |
| Commit 2 | `feat(player): them prefab khoi vuong co Rigidbody` |
| Commit 3 | `fix(input): sua joystick khong nhan tren man hinh nho` |
| Tiêu đề PR | `feat(input): them nhan vat khoi vuong di chuyen bang joystick ao` |
| Mô tả PR | `Closes #9` |
| Sau khi Squash and merge | `develop` có đúng 1 commit mang tiêu đề PR, Issue #9 tự đóng |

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

### 6.1. Ai được tạo Issue nào

| Loại Issue | Nhãn | Ai tạo | Tiêu đề |
|---|---|---|---|
| Phát triển: tính năng, sàn đấu, model, âm thanh, UI | `gameplay`, `level`, `camera`, `ui`, `art`, `test` | Chỉ Product Owner (Yến) | `feat(pham-vi): mo ta` |
| Báo lỗi | `bug` | Ai cũng được, dùng mẫu **Báo lỗi** | `fix(pham-vi): mo ta loi` |

Người khác muốn thêm việc phát triển thì nhắn Product Owner, hoặc mở Issue nhãn `change-request` để nhóm bàn ở Sprint Planning. Issue phát triển do người khác tạo sẽ được Product Owner đổi sang `change-request` hoặc đóng kèm lý do.

### 6.2. Khi nào mở Issue

| Trường hợp | Mở Issue? | Nhãn |
|---|---|---|
| Có việc mới cần làm (tính năng, model, sàn đấu) | Có, Product Owner tạo | Nhãn mảng việc |
| Thấy lỗi trong game | Có, ai cũng tạo | `bug` |
| Muốn thêm, bỏ tính năng hoặc đổi luật chơi | Có | `change-request`, nhóm duyệt ở Sprint Planning hoặc Sprint Review |
| Có quyết định của nhóm cần ghi lại | Có | `decision` |
| Phát hiện rủi ro mới, ví dụ điện thoại giật | Có | `risk`, Scrum Master theo dõi |
| Sửa lỗi chính tả, việc dưới 10 phút | Không cần, mở PR luôn | |

Không làm việc gì chưa có Issue.

### 6.3. Các trường của một Issue

| Trường | Bắt buộc | Cách điền | Ví dụ |
|---|---|---|---|
| Tiêu đề | Có | Theo Conventional Commits (mục 3), không dấu | `feat(camera): them camera tren cao nhin cheo` |
| Mô tả | Có | Làm gì, vì sao cần | Camera bám theo nhân vật, nhìn chéo từ trên xuống. Việc 3 của M1. |
| Tiêu chí chấp nhận | Có | Danh sách `- [ ]`, mỗi dòng kiểm tra được đúng hoặc sai | `- [ ] Dùng Cinemachine` |
| Người làm (Assignees) | Có, khi đã nhận | Người nhận việc tự gán tên mình ở Sprint Planning. Tối đa 2 người | `RoWolF1` |
| Nhãn (Labels) | Có | Một nhãn mảng việc, thêm nhãn đặc biệt nếu cần | `gameplay` |
| Milestone | Có | Mốc của việc đó (M1–M5) | `M1 Prototype` |
| Phụ thuộc | Nếu có | Ghi việc phải xong trước | Cần #9 xong trước |

### 6.4. Viết tiêu chí chấp nhận

| Tốt (kiểm tra được) | Không tốt (mơ hồ) |
|---|---|
| `- [ ] Rơi khỏi sân thì trừ 1 mạng` | `- [ ] Làm phần rơi` |
| `- [ ] Chạy được trên điện thoại Android` | `- [ ] Chạy tốt` |
| `- [ ] Bấm Play không có lỗi đỏ trong Console` | `- [ ] Không lỗi` |
| `- [ ] Prefab nằm trong Assets/_Project/Prefabs/` | `- [ ] Sắp xếp gọn` |

Issue chỉ được đóng khi đã tích hết tiêu chí chấp nhận.

### 6.5. Nhãn

| Nhãn | Dùng cho |
|---|---|
| `gameplay` | Luật chơi, điều khiển, vật lý |
| `level` | Sàn đấu, scene, bản đồ |
| `camera` | Camera, góc nhìn |
| `ui` | Giao diện: số mạng, đồng hồ, menu |
| `art` | Model, ảnh, animation, hiệu ứng hình ảnh |
| `test` | Kiểm thử, build thử, đo FPS |
| `bug` | Lỗi |
| `change-request` | Đề xuất đổi phạm vi |
| `decision` | Quyết định của nhóm |
| `risk` | Rủi ro cần theo dõi |

### 6.6. Vòng đời một Issue

| Trạng thái trên bảng | Ai chuyển | Khi nào |
|---|---|---|
| Backlog | Product Owner | Khi tạo Issue |
| Đang làm | Người làm | Khi bắt đầu, đồng thời tạo nhánh |
| Chờ review | Người làm | Khi mở PR có ghi `Closes #so-issue` |
| Xong | Tự động | Khi PR được merge, Issue tự đóng |

### 6.7. Ai được làm gì

| Việc | Ai |
|---|---|
| Tạo Issue phát triển | Product Owner |
| Tạo Issue báo lỗi, `change-request` | Ai cũng được |
| Xếp thứ tự ưu tiên trong Backlog | Product Owner |
| Nhận việc, tự gán tên mình | Developers, chọn ở Sprint Planning |
| Duyệt `change-request` | Product Owner, sau khi cả nhóm bàn |
| Đóng Issue không làm nữa | Product Owner, ghi lý do |

## 7. Review và duyệt Pull Request

### 7.1. Quy định

- Mỗi PR **gán đủ 2 người còn lại** trong nhóm làm reviewer. GitHub tự gán nhờ file `.github/CODEOWNERS`. Nếu chưa thấy tự gán, người mở PR tự thêm ở mục **Reviewers**.
- PR cần **ít nhất 1 Approve** từ một trong 2 reviewer thì mới merge được.
- Không tự duyệt PR của mình.
- Mọi góp ý (conversation) phải được xử lý và bấm **Resolve** trước khi merge.
- Nếu đẩy thêm commit sau khi đã được Approve, approval cũ tự bị bỏ và cần duyệt lại.

### 7.2. Các bước

| Bước | Ai | Làm gì |
|---|---|---|
| 1. Mở PR | Người làm | Tiêu đề theo mục 3, mô tả ghi `Closes #so-issue`, điền mẫu PR |
| 2. Gán reviewer | GitHub (tự động) | Gán 2 người còn lại làm reviewer |
| 3. Review | Cả 2 reviewer | Đọc thay đổi ở tab **Files changed**, kéo nhánh về chạy thử nếu cần |
| 4. Phản hồi | Reviewer | Chọn **Comment**, **Approve** hoặc **Request changes** |
| 5. Sửa | Người làm | Sửa theo góp ý trên cùng nhánh, trả lời và Resolve từng góp ý |
| 6. Merge | Người làm | Đủ 1 Approve, không còn góp ý mở, robot kiểm tra ✓ thì bấm **Squash and merge** |

### 7.3. Ba lựa chọn khi review

| Lựa chọn | Khi nào dùng |
|---|---|
| **Comment** | Hỏi hoặc góp ý nhỏ, chưa quyết định duyệt |
| **Approve** | Đã xem, đạt yêu cầu, đồng ý merge |
| **Request changes** | Có lỗi hoặc thiếu sót phải sửa trước khi merge |

### 7.4. Reviewer kiểm tra gì

- [ ] Tiêu đề PR và commit theo chuẩn Conventional Commits (mục 3)
- [ ] Làm đủ tiêu chí chấp nhận của Issue liên quan
- [ ] Bấm Play không có lỗi đỏ trong Console
- [ ] Có đủ file `.meta`, không có `Library/`, `Temp/`, `Logs/`, `Build/`
- [ ] Không sửa Scene hay Prefab của người khác ngoài phạm vi Issue
- [ ] Code theo quy tắc C# (mục 5), không còn `Debug.Log` thừa

### 7.5. Robot kiểm tra PR

File `.github/workflows/pr-title.yml` chạy mỗi khi mở PR, sửa tiêu đề hoặc mô tả, hay đẩy thêm commit. Sai một mục là PR hiện dấu ✗ đỏ, kèm lời giải thích cách sửa.

| Mục kiểm tra | Quy định | Ví dụ sai |
|---|---|---|
| Loại | 1 trong 11 loại ở mục 3.2 | `update: them menu` |
| Phạm vi | Bỏ trống hoặc 1 trong 13 phạm vi ở mục 3.3 | `feat(abc): them menu` |
| Mô tả | Không dấu, bắt đầu bằng chữ thường hoặc số, 2 đến 72 ký tự, không chấm cuối | `feat: Thêm menu.` |
| Tên nhánh | `feature/`, `fix/`, `art/`, `docs/`, `chore/`, `hotfix/` + tên viết thường không dấu, nối bằng gạch ngang | `Feature/Joystick`, `yen-test` |
| Nhánh đích | Mọi PR vào `develop`. Chỉ `develop` hoặc `hotfix/...` được vào `main` | `feature/abc` → `main` |
| Issue liên quan | PR loại `feat`, `fix`, `perf`, `refactor`, `test` phải ghi `Closes #so-issue` trong mô tả | PR `feat` không có `Closes #` |

Robot chưa kiểm tra file `.meta`, Git LFS, `Debug.Log` hay lỗi compile. Các mục đó reviewer kiểm tra theo mục 7.4.
