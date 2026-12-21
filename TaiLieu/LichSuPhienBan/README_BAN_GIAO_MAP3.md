# MathRunner_DA23TTA — Bộ 3 Map, Map 3 là màn cuối

**Unity**: 6000.6.1f1, C#, Universal Render Pipeline 2D, Unity Input System.

## Nguồn gốc dự án

- Đã đọc bộ tài liệu `MathRunner_Map3_Final_Handoff_ChatGPT_Plus.zip` và kiểm tra source V8.
- **Dự án nền thực tế là V23 có gameplay Map 2**, vì source V8 chỉ có màn giới thiệu Map 2. Sao chép V8 làm nền sẽ mất Map 2.
- Bảo toàn nguyên vẹn các file gốc Map 1: `Level01_PirateIsland.unity`, `Level01RuntimeSetup.cs`, `PlayerController.cs` và `PirateCat_SpriteSheet.png` đối chiếu bằng SHA-256 với V23.
- Thay đổi mã dùng chung có kiểm soát ở `GameManager`, `HUDController`, `QuizManager`, `MathRunnerBootstrap`, chủ yếu phục vụ chuyển màn và UI Map 3.

## Mở dự án bằng Unity Hub

1. Giải nén file ZIP vào thư mục không dấu và không quá dài, ví dụ `D:\MathRunner_Map3_Final`.
2. Mở **Unity Hub → Add project from disk**, chọn thư mục gốc chứa `Assets`, `Packages`, `ProjectSettings`.
3. Dùng Editor **Unity 6.6 (6000.6.1f1)** giống bản gốc. Chờ quá trình import hoàn tất.
4. Mở `Assets/Scenes/Level01_PirateIsland.unity` rồi Play để kiểm tra luồng 3 map. Muốn thử Map 3 ngay, mở `Assets/Scenes/Level03_GhostShip.unity`.
5. Mở **File → Build Profiles → Scene List** để xem Map 1, Map 2, Map 3 đều được bật. Bản cấu hình `ProjectSettings/EditorBuildSettings.asset` đã khai báo đủ 3 scene.
6. Trong Editor có thể chạy **Tools → MathRunner → Audit Final Map 3** để kiểm tra có thể import asset và tìm scene.

## Điều khiển

- **A/D** hoặc phím mũi tên: di chuyển trái/phải.
- **Space / W / mũi tên lên**: nhảy.
- **J/K**: chém quái, bao gồm Thuyền Trưởng Ma gần khu cuối Map 3.
- **E/F**: bắt đầu câu hỏi khi đến gần trạm toán.
- **A/B/C/D** hoặc **1/2/3/4**: chọn đáp án khi câu hỏi đang mở, chuột vẫn hoạt động.
- **Esc**: tạm dừng / tiếp tục khi đang chơi.

## Luồng map

1. `Level01_PirateIsland` — giữ gameplay Map 1, giải 3 trạm toán, mở rương sang Map 2.
2. `Level02_PirateCave` — giữ gameplay Map 2 V23 với 8 xu, 3 toán và điều kiện rương. Rương đưa sang Map 3, không còn dừng ở màn thắng Map 2.
3. `Level03_GhostShip` — đi ngang qua 5 khu chính: cầu cảng, boong tàu, khoang hàng, phòng thuyền trưởng ma, kho báu. **Đây là màn cuối, không có Map 4**.

## Map 3 – Tàu Ma Hải Tặc: Kho Báu Huyền Thoại

Map 3 được dựng bằng `Level03RuntimeSetup.cs`. Mỗi mặt sàn là GameObject có **BoxCollider2D đặc** nằm trên chính tọa độ bề mặt, hình gỗ vẽ riêng là sprite con. Buồm, cột buồm và nền tàu ma chỉ là trang trí, không có collider đặc.

- **15 đoạn sàn** với khoảng nhảy theo hướng đi ngang, camera follow theo người chơi.
- **8 đồng xu** bắt buộc thu đủ, mỗi xu chỉ nhặt được một lần.
- **3 trạm toán** dùng hệ thống hỏi đáp chung, yêu cầu nhấn E để mở.
- **3 thủy thủ ma** tuần tra, **3 cụm bẫy gai**, **1 checkpoint** hồi sinh trên sàn.
- **1 Thuyền Trưởng Ma** trước kho báu, chém gần bằng J/K để đánh bại.
- **Rương cuối** chỉ mở khi có 8 xu, giải 3 trạm toán và đánh bại thuyền trưởng ma. Hệ thống sẽ báo điều kiện thiếu.
- Khi mở rương, gameplay tạm dừng, hiển thị **vàng, đá quý, vương miện Hải Tặc, Ngọc Tri Thức xanh phát sáng**, sau đó hiện màn **HẢI TẶC HUYỀN THOẠI!**.
- Màn kết thúc hiển thị số liệu Map 3 và thống kê cộng dồn những map **thực sự** đã hoàn thành. Nếu vào thẳng Map 3 để thử, sẽ hiển thị 1/3 map thay vì giả tạo dữ liệu Map 1, Map 2.
- Có **Chơi lại Map 3** và **Menu / Thoát**. Menu phụ cho phép quay về Map 1 hoặc thoát game. Trong Editor, nút thoát dừng Play Mode.

## Tài nguyên mới

Tài nguyên PNG riêng Map 3 có metadata `.meta`, chứa trong `Assets/Resources/MathRunnerMap3`:

- `GhostShip_NightBackground`, `GhostDeck_Platform`, `GhostMast_TatteredSails`
- `GhostCoin`, `GhostCrew_Specter`, `GhostCaptain_Specter`
- `GhostCheckpoint`, `GhostMathAltar`, `GhostSpikes`
- `GhostLegendChest`, `GhostLegendChestOpen`
- `GhostGoldPile`, `GhostGem`, `GhostPirateCrown`, `GhostKnowledgeOrb`

Các hình riêng Map 3 là **minh họa PNG dựng mới trong giai đoạn này**, không lấy hình nền đảo nhiệt đới của V8 làm nền tàu ma. Sprite Pirate Cat, HUD, âm thanh, hệ thống máu, quiz và script quái vật kế thừa dự án V23.

## Tình trạng kiểm thử

Đã chạy **126/126 kiểm tra tĩnh** bằng Python trên cấu trúc/logic nguồn, bao gồm 3 scene, Build Settings, asset, GUID, nguồn Map 1 và 14 khoảng nhảy. ZIP được kiểm tra toàn vẹn sau đóng gói.

**CHƯA CHẠY UNITY EDITOR / UNITY PLAY MODE TRONG MÔI TRƯỜNG TẠO ZIP.** Chưa thể xác nhận biên dịch thực tế, va chạm trực quan, animation/hitbox, bố cục giao diện ở mọi độ phân giải và chuyển cảnh lúc chạy. Mở `TaiLieu/BAO_CAO_KIEM_THU_MAP3.md` và `TaiLieu/CHECKLIST_PLAY_MODE_MAP3.md` trước khi chốt nộp.

### Lưu ý chuyển tiếp từ V23

- V23 từng được báo lỗi **hướng đao/hình chạy Pirate Cat** và chưa có kết quả xác nhận sửa tận gốc trong Play Mode. Để không sửa hỏng Map 1, bản Map 3 này giữ nguyên sprite và PlayerController V23. Riêng Thuyền Trưởng Ma có thêm thao tác chém gần từ cả hai phía để tránh khóa tiến độ.
- Tỷ lệ NPC Map 2 và collider thực tế vẫn cần xác nhận bằng mắt trong Play Mode.
- Phong cách mỹ thuật Map 3 dùng PNG 2D dựng mới và có thể tiếp tục tinh chỉnh cho đồng bộ với Map 1 và Map 2 dựa trên video Play Mode.
