# MathRunner – dự án Unity 6, bản cập nhật Map 3 (21/10/2026)

**Phiên bản Unity dự kiến:** 6000.6.1f1. Đây là gói mã nguồn Unity, **không phải bản build .exe đã được chạy kiểm thử**.

## Nguồn sử dụng

- Source: `MathRunnerMenu_SuaSafeMode_CS0119_2.zip` (mới hơn source V8 trong bộ tài nguyên).
- Hướng dẫn: `README_MAP3_ASSET_HANDOFF.md`, `PROMPT_CHATGPT_PLUS_MAP3.txt`, `THIET_KE_MAP3_CUOI_CUNG.md` trong `MathRunner_Map3_ChatGPTPlus_Assets_And_Command.zip`.
- Ảnh concept bàn giao dùng để đối chiếu. Source hiện tại đã có các sprite runtime độc lập dưới `Assets/Resources/MathRunnerMap3/`; không dùng cả bảng concept làm một sprite gameplay.

## Tình trạng source

Các scene: `MainMenu`, `Level01_PirateIsland` (Map 1), `Level02_PirateCave` (Map 2), `Level03_GhostShip` (Map 3) đều có trong EditorBuildSettings. Trong source hiện tại, Map 2 đã có `Level02RuntimeSetup.cs`; không còn chỉ là màn hình thông báo đơn thuần như V8. Phải kiểm thử Map 1, 2, 3 trong Unity Play Mode để xác nhận mọi luồng thực sự chạy.

Map 3 đã có tuyến 15 bệ đi được, 8 xu, 3 trạm toán, 3 lính ma, 3 bẫy, checkpoint, boss Thuyền Trưởng Ma và rương cuối. Kết thúc kiểm tra toán + xu + boss trước khi hiển thị chiến thắng, không tạo Map 4.

## Thay đổi trong lần bàn giao này

- `Assets/Scripts/Level03RuntimeSetup.cs`: thêm NPC hồn ma hướng dẫn đầu màn, dùng vùng trigger hội thoại có sẵn, hình trang trí không có collider rắn. Hướng dẫn cụ thể cách giải toán, đánh boss và mở rương.
- `Assets/Scripts/Map3FinalChest.cs`: mở rương bằng **E hoặc F** khi đứng gần, khóa tương tác lặp. Trước đây rương tự thử mở khi đi vào vùng trigger.
- Các scene và gameplay Map 1 giữ nguyên byte từ source nhận; Map 2 giữ nguyên. Không đổi GUID hiện có.

## Kiểm tra đã làm

- Giải nén/đọc source Unity, file bàn giao, tài liệu thiết kế và danh mục sprite.
- Kiểm tra tĩnh đủ 4 scene trong Build Settings, không có scene Map 4.
- Kiểm tra trùng GUID `.meta`, thiếu `.meta`, đường dẫn sprite được gọi trực tiếp trong Map 3, ảnh RGBA.
- Kiểm tra tĩnh sự tồn tại của điều kiện boss, xu, toán, tuyến chuyển Map 1→2→3, rương E/F và Map 3 không gọi LoadScene(Map4).
- Tài liệu kết quả máy đọc được: `KIEM_TRA_TINH_MAP3.json` (bên ngoài thư mục dự án trong ZIP).

**Chưa thực hiện:** chạy Unity Editor, biên dịch C# bằng Unity, Console trong Editor, Play Mode, Build .exe, kiểm tra va chạm/sorting/audio trong Game View, xác nhận 3 Map có thể chơi hết mà không lỗi. Kiểm tra tĩnh **không thay thế** các bước này.

## Cách mở & kiểm thử

1. Giải nén ZIP. Unity Hub → **Add project from disk** → chọn thư mục `MathRunnerMenuFixed` (thư mục có `Assets`, `Packages`, `ProjectSettings`).
2. Mở bằng Unity 6000.6.1f1. Chờ import hoàn tất, mở **Window → General → Console**. Sửa mọi lỗi đỏ trước khi Play.
3. Mở scene `Assets/Scenes/MainMenu.unity`. Kiểm tra nút BẮT ĐẦU → Map 1, Map 1 → Map 2, Map 2 → Map 3.
4. Vào riêng `Level03_GhostShip.unity`, nhấn Play và kiểm tra: sàn thật khớp bề mặt, nhảy qua từng khoảng trống, nhặt 8/8 xu, 3/3 bài toán E/F, boss J/K, checkpoint/hồi sinh, cuối cùng bấm E/F vào rương. Xác nhận vàng, đá quý, vương miện và Ngọc Tri Thức xuất hiện rồi đến màn hình chiến thắng.
5. Kiểm tra Pause/Resume, Chơi lại, âm thanh, tỷ lệ 16:9/4:3, không lặp phần thưởng, không có Map 4. Cuối cùng File → Build Profiles / Build Settings: các scene phải đúng thứ tự MainMenu, Map 1, Map 2, Map 3.

## Lưu ý

Không coi các bức PNG concept trong gói tham khảo là kết quả Play Mode. Trường hợp Unity báo lỗi C# hoặc gameplay, lấy thông báo Console và screenshot để tái hiện được lỗi cụ thể.
