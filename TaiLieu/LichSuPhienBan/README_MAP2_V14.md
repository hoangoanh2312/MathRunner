# MATHRUNNER_DA23TTA — MAP 2 HANG ĐỘNG HẢI TẶC — V14 (MỨC 2: TRUNG BÌNH)

> **Bản V14 đã chỉnh độ khó và vượt kiểm tra mã tĩnh. CHƯA được chạy Unity Play Mode / Build thực tế trong môi trường tạo ZIP.** Sau khi giải nén, hãy làm checklist ở cuối tài liệu. Không xem các kiểm tra tĩnh là cam kết gameplay đã hoạt động hoàn hảo.

## 1. Cách mở

1. Giải nén vào **thư mục mới**. Không ghi đè V12 hoặc V13.
2. Unity Hub → Add project from disk → chọn **MathRunner_DA23TTA_Map2_V14_Medium**, thư mục chứa `Assets/`, `Packages/`, `ProjectSettings/`.
3. Dùng Unity 6000.6.1f1 và đợi import.
4. Bắt đầu tại `Assets/Scenes/Level01_PirateIsland.unity`, giải đủ 3 câu, mở rương sẽ qua `Level02_PirateCave`; hoặc mở trực tiếp `Assets/Scenes/Level02_PirateCave.unity` rồi Play.
5. Nhấn Enter hoặc Space ở màn giới thiệu. Điều khiển: A/D, mũi tên trái/phải; nhảy Space/W/lên; đánh J/K; E/F mở lại trạm toán sau khi trả lời sai; ESC Pause.

**Map 2 sử dụng runtime builder:** khi scene chưa chạy, Hierarchy chủ yếu có Main Camera và Global Light 2D. Chỉ khi Play mới tạo `Level02_RuntimeWorld`, Player, platform, coin, slime, trap, checkpoint, các trạm toán và rương. Đây là thiết kế của bản V13/V14.

## 2. Thông số độ khó Mức 2

| Hạng mục | V14 Mức 2 |
|---|---|
| Di chuyển | Move speed 6, Jump force 10, Gravity scale 3, như Map 1 |
| HP | 3 |
| Địa hình | 13 bề mặt có collider, nền đá / gỗ / cầu gãy / bậc đá |
| Nhảy | Khoảng trống lớn nhất giữa hai mép sàn 1,60 đơn vị, tăng độ cao tối đa 0,75 đơn vị |
| Slime | 3 con, tốc độ lần lượt 1,35; 1,55; 1,70 đơn vị/giây; tuần tra trong giới hạn bệ |
| Bẫy | 2 cụm gai tách biệt (x=51,7 và x=60,3), không nằm chồng nhau |
| Xu | 8 xu cố định, dẫn đường qua cầu gãy và khối nhảy |
| Checkpoint | 1 điểm giữa màn x=42,2 trước khu nguy hiểm |
| Trạm toán | 3 trạm, đúng một lần mỗi trạm; câu hỏi độc lập với Map 1 |
| Rương cuối | Mở khi xong 3 trạm, hiện chiến thắng Map 2, không chuyển Map 3 |

**Độ khó toán học tăng dần:**

- **Trạm 1:** cộng/trừ hai số lớn hơn Map 1, ví dụ `32 + 17 = ?` hoặc `41 − 19 = ?`.
- **Trạm 2:** bảng nhân từ 3–12 (thừa số thứ hai 4–11), ví dụ `8 × 9 = ?`.
- **Trạm 3:** phép tính hai bước, ví dụ `(24 + 9) − 12 = ?`, `6 × 7 + 11 = ?`, `18 + 4 × 6 = ?`. Người chơi phải tính trong ngoặc / nhân trước cộng theo quy tắc.

Mỗi lượt có 4 phương án khác nhau và một đáp án đúng. Trả lời sai mất 1 tim; hết tim về điểm hồi sinh.

## 3. File sửa từ V13 lên V14

| File | Thay đổi |
|---|---|
| `Assets/Scripts/Level02RuntimeSetup.cs` | Chỉnh 13 tọa độ bệ, 8 vị trí xu, checkpoint, 3 slime, 2 cụm gai, trạm toán và rương; bố trí khoảng nhảy Mức 2 |
| `Assets/Scripts/EnemySlime.cs` | Thêm `ConfigurePatrol` cho Map 2, **không thay đổi các giá trị mặc định Map 1** |
| `Assets/Scripts/QuizManager.cs` | Tách ngân hàng toán V14 dành riêng cho scene Map 2, bổ sung phép tính hai bước và gợi ý |
| `validate_map2_v14_static.py` | Kiểm tra độc lập mã nguồn, vị trí bệ, phạm vi slime, số lượng xu, scene, GUID và hash các file Map 1 |
| `README_MAP2_V14.md`, `KIEM_TRA_MAP2_V14.md` | Hướng dẫn và kết quả kiểm tra |

**Các file Map 1 giữ nguyên bit-by-bit từ V12 (đã đối chiếu SHA-256):**
`Assets/Scenes/Level01_PirateIsland.unity`, `.meta` của scene, `Assets/Scripts/Level01RuntimeSetup.cs`, `.meta` của script, `Assets/Scripts/PlayerController.cs`.
Các module dùng chung `QuizManager` và `EnemySlime` chỉ thêm nhánh/cấu hình Map 2; logic gốc Map 1 vẫn giữ nguyên. Những chỉnh sửa tích hợp V13 (bootstrap, manager, HUD, health) giữ như V13.

## 4. Chạy kiểm tra tĩnh

Từ thư mục dự án chạy:

```bash
python validate_map2_v14_static.py
```

Kết quả khi đóng gói: **84/84 PASS**, đây **không phải** kiểm tra bằng Unity hay compiler C#.

## 5. Checklist Unity Play Mode cần thực hiện

- [ ] Vào Map 2 bằng rương Map 1 và mở trực tiếp scene Map 2: Player/HUD hoạt động cả hai cách.
- [ ] Đầu màn HP 3/3, xu 0/8, toán 0/3; Enter/Space bắt đầu, ESC Pause/Resume/Restart.
- [ ] Đi và nhảy liên tục từ x=-2 đến x=88; đặc biệt mép cầu gãy giữa x=34,35–35,90 (gap 1,55) và bậc đá x=72,05–73,65 (gap 1,60).
- [ ] Collider nhìn đúng mặt sàn; nhân vật không đứng trên tinh thể, đuốc, bảng dấu hỏi, dây/đầu cầu trang trí.
- [ ] Slime tuần tra không rơi khỏi bệ; J/K hạ slime; chạm slime bị mất tim và có bất tử tạm thời.
- [ ] Hai bẫy gai ở x=51,7 và 60,3 gây đau khi chạm và không phải collider rắn.
- [ ] Nhặt đủ 8 xu, kiểm tra xu ở đoạn cầu và bậc nhảy có thể thu được.
- [ ] Đi qua checkpoint giữa màn, cố tình rơi/chết, xuất hiện an toàn trên mặt sàn.
- [ ] Giải ba trạm toán; thử sai rồi đúng; bộ đếm 0/3 → 3/3, không cộng lặp.
- [ ] Mở rương khi chưa giải đủ 3 trạm phải bị khóa; giải đủ mở rương thấy hai lựa chọn Chơi lại Map 2 / Về Map 1.
- [ ] Restart reset HP, xu, toán, timer, slime, rương; không giữ `Time.timeScale=0`.
- [ ] Play Map 1 lần nữa xác nhận NPC, 3 trạm toán, 8 xu, checkpoint, rương, chuyển màn vẫn hoạt động.
- [ ] Console không có lỗi Unity, Build Settings chứa 2 scene. Nếu cần bản nộp chạy độc lập, build và chạy thử Windows.
