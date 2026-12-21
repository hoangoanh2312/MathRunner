# BÁO CÁO KIỂM THỬ TĨNH – MÀN HÌNH CHÍNH MATHRUNNER

**Bản gốc kiểm tra:** `MathRunner_DA23TTA_Map3_TauMa_Final_FullProject.zip` (có Map 1/2/3).  
**Nội dung:** thêm MainMenu 5 nút và các bảng, không thay thế gameplay.  
**Môi trường tạo bản:** công cụ kiểm tra tĩnh nguồn C#/YAML/PNG/ZIP, **không có Unity Editor**.

## 1. Kết quả

| Nhóm | Tình trạng |
|---|---|
| Kiểm tra tĩnh mã nguồn/tài nguyên/scene/metadata | **125/125 ĐẠT** |
| Kiểm tra mã băm và đối chiếu source Map 1/Map 2/Map 3 | **ĐẠT** đối với 9 file gameplay/scene quan trọng |
| Build Settings | **ĐẠT kiểm tra tĩnh**: MainMenu, Map 1, Map 2, Map 3 |
| Asset PNG và `.meta`, GUID không trùng | **ĐẠT kiểm tra tĩnh** |
| EventSystem/Input System/CanvasScaler và năm callback nút | **Có trong source**, chưa chạy thực tế |
| Mở scene Unity/biên dịch C# bằng Unity | **CHƯA THỰC HIỆN** |
| Mouse/keyboard trong Unity Play Mode | **CHƯA THỰC HIỆN** |
| Menu → Gameplay → Menu, khởi tạo HUD/Audio | **CHƯA THỰC HIỆN trong Play Mode** |
| Test Game View 16:9 và 4:3 trong Unity | **CHƯA THỰC HIỆN trong Play Mode** |
| Build standalone và Application.Quit | **CHƯA THỰC HIỆN** |

Thông tin chi tiết từng kiểm tra tĩnh: `KET_QUA_KIEM_TRA_TINH.json`.

## 2. Các tính năng đã lập trình

1. Màn hình chính: Canvas 1280×720 với Scale With Screen Size; hình nền bến cảng Map 1, sprite Pirate Cat, logo; các nút gỗ có icon và đổi màu, scale khi hover/chọn/nhấn.
2. Nút BẮT ĐẦU kiểm tra scene trong Build Settings rồi tải `Level01_PirateIsland`.
3. Nút HƯỚNG DẪN mở/đóng bảng chứa các phím đã đối chiếu với `PlayerController`, `QuizTrigger`, `HUDController`.
4. Nút CÀI ĐẶT điều khiển nhạc/SFX và âm lượng độc lập qua `AudioManager` hiện có, lưu PlayerPrefs cục bộ.
5. Nút THÀNH TÍCH đọc dữ liệu tích lũy từ `MathRunnerAchievementStore`; chỉ tăng khi `MathRunnerJourneyStats.Record()` ghi nhận một map hoàn thành.
6. Nút THOÁT yêu cầu xác nhận; HỦY đóng bảng; THOÁT thoát app độc lập hoặc dừng Unity Editor Play Mode.
7. Bàn phím và chuột: EventSystem dùng Input System UI module, phím Escape cho modal và Navigation.Automatic cho nút/slider.
8. Menu mới có thể dựng tự động lúc Play hoặc **Tools → MathRunner → Build Editable Main Menu** để tạo/saving các đối tượng UI thực vào scene.
9. Pause trong gameplay thêm **VỀ MÀN HÌNH CHÍNH**; Map 1/2/3 vẫn giữ scene và gameplay.

## 3. Những phần cố ý không thay đổi

9 file được kiểm tra nguyên byte so với ZIP nguồn: `Level01_PirateIsland.unity`, `Level02_PirateCave.unity`, `Level03_GhostShip.unity`, `PlayerController.cs`, `GameManager.cs`, `MathRunnerBootstrap.cs`, `QuizTrigger.cs`, `QuizManager.cs`, `PirateCat_SpriteSheet.png`.

Không tự tuyên bố lỗi cầm đao hoặc các collider từ V23/Map3 đã được sửa. Màn hình chính không can thiệp hệ thống chiến đấu, va chạm và câu hỏi toán.

## 4. Hạn chế còn cần xác nhận

- Chưa có Unity Editor trong môi trường xử lý nên **không kiểm tra được lỗi compile, Console, Game View, run-time assets và thay đổi Scene trong Play Mode**. Các vấn đề đó cần được kiểm tra theo checklist `CHECKLIST_MENU_PLAYMODE.md`.
- Ảnh `XEM_TRUOC_BO_CUC_MENU.png` chỉ là **bản mô phỏng bố cục offline** bằng sprite và thông số UI, **không phải ảnh chụp Unity Play Mode**.
- Ảnh tham khảo menu cụ thể không xuất hiện trong lần giao nhiệm vụ này; bố cục đã dựng theo mô tả và mỹ thuật sẵn có.
- Lịch sử thành tích trước khi cài bản menu **không tồn tại ở PlayerPrefs của source cũ**, nên không thể truy xuất/đoán lại. Chỉ các map được hoàn thành từ bản này trở đi mới ghi số liệu bền vững.
- Giao diện ưu tiên tỉ lệ 16:9. Các tỉ lệ khác yêu cầu kiểm thử trên Unity, vì bản mô phỏng offline không xác nhận được kích thước chữ thực tế.

**Kết luận:** Đã triển khai và đóng gói **source có thể nhập vào Unity để kiểm thử**; không đánh đồng kết quả kiểm tra tĩnh với một bản đã qua nghiệm thu Unity Play Mode.
