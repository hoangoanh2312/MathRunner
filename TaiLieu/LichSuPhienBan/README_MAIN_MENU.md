# MathRunner – Hành Trình Tri Thức · Màn hình chính Unity 6

## Nền tảng

Phát triển trên dự án `MathRunner_DA23TTA_Map3_TauMa_Final_FullProject.zip` có **Map 1, Map 2, Map 3**. Không xóa scene hay tài nguyên cũ, không có Map 4.

Phiên bản Unity của source: **6000.6.1f1**. Dùng **Input System**, `com.unity.ugui` và hệ thống gameplay có sẵn.

## Mở dự án

1. Giải nén ZIP thành thư mục `MathRunner_DA23TTA_MainMenu_3Maps`.
2. Mở **Unity Hub → Add project from disk**, chọn đúng thư mục chứa `Assets`, `Packages`, `ProjectSettings`.
3. Đợi Unity import. Mở scene **`Assets/Scenes/MainMenu.unity`**.
4. Nhấn **Play**. Scene tự sinh **Canvas + Button + Text + Slider + EventSystem** từ `MainMenuController`, không cần kéo thả từng đối tượng.
5. Để chỉnh trực tiếp giao diện trong **Scene/Hierarchy/Inspector** ngay cả khi chưa vào Play, chọn **Tools → MathRunner → Build Editable Main Menu**. Unity sẽ mở, tạo các đối tượng UI thực và **lưu chúng vào scene MainMenu**. Các sự kiện nút được tự đăng ký lại khi vào Play.
6. Chạy **Tools → MathRunner → Audit Main Menu** để kiểm tra asset đã được Unity import và 4 scene trong Build Settings.

Nếu Unity phát hiện script lỗi trong Console, đừng bỏ qua. Gửi Console/error log để sửa trước khi kết luận Play Mode đạt.

## Năm nút thật

- **BẮT ĐẦU** → `Level01_PirateIsland`, giữ luồng Map 1 → Map 2 → Map 3 từ source gốc.
- **HƯỚNG DẪN** → bảng tiếng Việt theo `PlayerController`, `QuizTrigger`, `HUDController`.
- **CÀI ĐẶT** → bật/tắt nhạc nền và hiệu ứng, điều chỉnh hai thanh âm lượng độc lập, lưu `PlayerPrefs` qua `AudioManager`.
- **THÀNH TÍCH** → đọc `MathRunnerAchievementStore`, dữ liệu được ghi **khi hoàn thành map** từ `MathRunnerJourneyStats.Record`. Không phát sinh thành tích khi chỉ mở menu.
- **THOÁT** → bảng xác nhận HỦY / THOÁT. Bản build sử dụng `Application.Quit()`, trong Editor chỉ dừng Play Mode.

**Bàn phím:** lên/xuống (điều hướng nút), Enter để chọn, Esc đóng bảng hoặc mở xác nhận thoát. Di chuột/nút cũng dùng bình thường. Trong game: A/D hoặc ←/→ di chuyển, W/↑/Space nhảy, J/K chém, E/F mở trạm toán, A/B/C/D hoặc 1–4 chọn đáp án; NPC xác nhận bằng Enter/E.

Từ **Pause** trong gameplay có thêm nút **VỀ MÀN HÌNH CHÍNH**. Âm thanh dùng lại `AudioManager` đã được `DontDestroyOnLoad` trong source. Không thay đổi các scene, các điều kiện rương, hệ thống HP/xu/toán và `PlayerController`.

## Ghi chú thành tích và dữ liệu

Bản nguồn cũ chỉ giữ thống kê chiến dịch trong RAM bằng `MathRunnerJourneyStats`; **không có dữ liệu lịch sử để khôi phục**. Bản mới bắt đầu lưu từ những màn chơi hoàn thành **sau khi cập nhật**. Thống kê bền vững gồm tổng điểm, xu, bài toán đúng, số lượt hoàn thành, số map khác nhau đã hoàn thành và điểm map cao nhất. Dữ liệu được lưu cục bộ bằng `PlayerPrefs`, không xóa điểm của gameplay và không tự mở khóa map trước khi hoàn thành.

## Cấu trúc mới

- `Assets/Scenes/MainMenu.unity`
- `Assets/Scripts/MainMenuController.cs` — UI/menu logic, nút, panel, keyboard
- `Assets/Scripts/MainMenuButtonFeedback.cs` — hiệu ứng nút rê chuột/chọn/nhấn
- `Assets/Scripts/MathRunnerAchievementStore.cs` — thống kê lưu cục bộ
- `Assets/Editor/MathRunnerMainMenuEditor.cs` — tạo UI có thể sửa trực tiếp và menu kiểm tra asset
- `Assets/Resources/MathRunnerMenu/` — bến cảng, mèo hải tặc, texture nút, bảng và trang trí
- `Assets/Scripts/AudioManager.cs` — mở rộng cài đặt nhạc/SFX có lưu
- `Assets/Scripts/MathRunnerJourneyStats.cs` — gọi lưu thành tích khi thực sự hoàn thành
- `Assets/Scripts/HUDController.cs` — thêm nút từ Pause quay về MainMenu
- `ProjectSettings/EditorBuildSettings.asset` — MainMenu ở index 0, theo sau là Map 1/2/3.

## Trạng thái kiểm thử

`TaiLieuMenu/BAO_CAO_KIEM_THU_MENU.md` ghi rõ các kiểm tra **tĩnh** được thực hiện. **Chưa chạy Unity Play Mode thực tế** trên môi trường tạo ZIP này. Dùng `TaiLieuMenu/CHECKLIST_MENU_PLAYMODE.md` để xác nhận chức năng, chuột, bàn phím, màn hình 16:9 và Build độc lập.
