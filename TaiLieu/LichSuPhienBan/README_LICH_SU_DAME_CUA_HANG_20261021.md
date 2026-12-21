# MATHRUNNER – BỔ SUNG LỊCH SỬ, SÁT THƯƠNG VÀ CỬA HÀNG (21/10/2026)

## 1. Phiên bản và cách mở

- Dự án: `MathRunnerMenuFixed` – Unity `6000.6.1f1`, 2D URP.
- Mở thư mục `MathRunnerMenuFixed` bằng Unity Hub. Chờ Unity nhập tài nguyên, kiểm tra Console.
- Mở scene `Assets/Scenes/MainMenu.unity` và chạy **Play**.
- Build Settings giữ đúng thứ tự: `MainMenu` → `Level01_PirateIsland` → `Level02_PirateCave` → `Level03_GhostShip`.
- Không có Map 4. Map 3 kết thúc bằng boss → mở rương → bốn phần thưởng → chiến thắng.

## 2. Tính năng mới

### 2.1. Thành tích và lịch sử chơi

- Menu chính → **THÀNH TÍCH**: tổng điểm, xu, số câu toán, số map, số lượt hoàn thành, kỷ lục điểm map, số vàng đang có, các trang bị đã mua, tổng quái đã hạ và tổng đòn chém trúng.
- Từ Thành tích → **XEM LỊCH SỬ**: lịch sử 30 lượt **hoàn thành map** mới nhất, phân trang 5 lượt/trang.
- Mỗi lượt: ngày/giờ, map, điểm, xu, câu toán, số đòn chém trúng, số quái hạ, sát thương cuối map, thời gian và lượng vàng được cộng/đã chi.
- Dữ liệu lưu ở **Unity PlayerPrefs** (trên máy cục bộ), không yêu cầu cơ sở dữ liệu hay tài khoản mạng. Không lưu các lượt thoát giữa chừng, không đồng bộ giữa máy, không lưu tên nhiều người chơi.
- Phần `MathRunnerAchievementStore.cs` đã có từ source trước vẫn được giữ để không mất thống kê cũ.

### 2.2. Tăng sát thương sau khi đánh trúng

- Nhấn **J/K** để chém, chỉ đánh **trúng Collider2D của quái** mới tăng sát thương.
- Sát thương ban đầu: **1**. Mỗi lần chém trúng quái: **+1 sát thương** cho hành trình hiện tại, tối đa **10**.
- Mua **Kiếm Thép**: sát thương cơ bản **+2**, vĩnh viễn trong bản lưu cục bộ (vẫn giới hạn 10).
- Bắt đầu hành trình mới từ Map 1 sẽ đặt lại phần sát thương nhận do chém trúng; trang bị đã mua không bị mất.
- Quái Map 1–2 giữ lượng máu mặc định của source cũ. Quái Map 3 có HP tăng dần và boss **18 HP**: cần nhiều đòn thật sự, không còn tự thua khi nhân vật đứng gần và nhấn chém.
- Cùng một quái không thể chịu nhiều lần chạm từ cùng một nhát chém (quản lý bằng `enemiesHitThisSwing`).

### 2.3. Vàng và cửa hàng vật phẩm

**Cách nhận vàng:**

| Hành động | Số vàng |
|---|---:|
| Thu 1 xu trên bản đồ | +10 |
| Hạ 1 quái thường | +20 |
| Hạ Thuyền Trưởng Ma | +100 |
| Mở rương chiến thắng Map 3 | +250 |

**Cửa hàng:** đang chơi nhấn **B**, hoặc nhấn **SHOP [B]** trên HUD, hoặc mở Pause → **CỬA HÀNG VẬT PHẨM**.

| Vật phẩm | Giá | Công dụng |
|---|---:|---|
| Kiếm Thép | 80 vàng | +2 sát thương cơ bản, mua 1 lần, lưu vĩnh viễn |
| Giáp Hải Tặc | 100 vàng | +1 máu tối đa, mua 1 lần, lưu vĩnh viễn |
| Bình Máu | 30 vàng | Hồi ngay 1 HP. Chỉ mua khi chưa đầy máu |

- Cửa hàng không cho mua khi thiếu vàng hoặc đã có trang bị mua một lần.
- Khi đang trong cửa hàng, thời gian/gameplay được tạm dừng. Đóng bằng **ESC/B** để chơi tiếp. Nếu mở cửa hàng từ Pause thì đóng lại **vẫn giữ trạng thái Pause**.
- Trong câu hỏi toán, phím **B** tiếp tục dùng để chọn đáp án B, **không mở cửa hàng**.
- Vàng và đồ nâng cấp được lưu bằng `PlayerPrefs`, tồn tại khi đóng mở game (cùng một máy/tài khoản hệ điều hành).

## 3. Tệp source liên quan

- **Mới:** `Assets/Scripts/MathRunnerPlayerProfile.cs` và `.meta`: lưu vàng, đồ nâng cấp, lịch sử, thành tích đánh quái.
- **Sửa:** `PlayerController.cs`, `EnemySlime.cs`, `Map3CaptainSpirit.cs`: sát thương, HP và boss.
- **Sửa:** `PlayerHealth.cs`: nâng máu/giáp và hồi máu.
- **Sửa:** `GameManager.cs`, `MathRunnerJourneyStats.cs`, `MathRunnerBootstrap.cs`: gắn sự kiện kinh tế, lịch sử qua các scene.
- **Sửa:** `HUDController.cs`: nút SHOP, giao diện mua đồ, thông số vàng/damage, tạm dừng an toàn.
- **Sửa:** `MainMenuController.cs`: bảng thành tích mở rộng và lịch sử phân trang.
- **Sửa:** `Level02RuntimeSetup.cs`, `Level03RuntimeSetup.cs`: đồng bộ HUD HP với giáp; quái Map 3 có máu.
- **Không sửa:** tệp scene Unity (`.unity`), sprite PNG và các thiết lập Build Settings cũ.

## 4. Kiểm thử và giới hạn xác nhận

Bản này được kiểm tra tĩnh trực tiếp trên C#/YAML/asset metadata và tính toàn vẹn tệp. Mở `KIEM_TRA_TINH_LICH_SU_DAME_CUA_HANG.json` để xem số lượng kiểm tra.

**Chưa được chạy:** Unity 6 Editor, biên dịch trong Unity, kiểm thử Play Mode, test hiển thị UI ở nhiều tỷ lệ màn hình hoặc build game độc lập. Không được coi kiểm thử tĩnh là nghiệm thu gameplay.

Thực hiện checklist trong `CHECKLIST_UNITY_PLAYMODE_LICH_SU_SHOP.md` trước khi nộp bài.
