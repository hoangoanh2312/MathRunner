# MATH RUNNER – MAP 1 V11 (SỬA TRẠM 2, GIỮ NGUYÊN GAMEPLAY)

## Nguyên nhân phát hiện từ video V10

Ở tọa độ X ~ 42 có **hai đối tượng khác nhau cùng vẽ trụ tinh thể**: `Checkpoint_01` (đồ họa gốc bên dưới sàn) và `Environment/MathStation_02/MathCrystal` (đồ họa V10 bên trên sàn). Cơ chế tránh trùng tên `MathStation_02` không thể bắt được lỗi này vì đối tượng thứ hai mang tên `Checkpoint_01`. Ngoài ra sàn `Ground_Checkpoint/AlignedWalkway` được vẽ theo phong cách **gỗ**, khiến một phần bệ đá bị sàn gỗ cắt ngang.

## Thay đổi V11

1. **Không còn hai trụ tinh thể:** ở `SetupCheckpoint()` tắt các `SpriteRenderer` của `Checkpoint_01`, chỉ giữ **một** sprite tinh thể trang trí (`MathStation_02/MathCrystal`). **Không xóa/deactivate `Checkpoint_01`**, không thay đổi Collider trigger, `Checkpoint.cs` hoặc Animator. Khi nhân vật đi qua trạm 2, checkpoint vẫn lưu vị trí hồi sinh.
2. **Đế/sàn đá riêng trạm 2:** `Ground_Checkpoint/AlignedWalkway` dùng `StoneWalkwayTile.png` thay vì `WoodDeckTile.png`. Vị trí và `BoxCollider2D` của `Ground_Checkpoint` **giữ nguyên**. Sprite sàn mới chỉ để vẽ, **không có Collider riêng**. Các đoạn sàn gỗ khác không đổi.
3. **Hai biển `?` có chủ đích:** mỗi trạm có `Beacon_Left` + `Beacon_Right`, tạo một lần duy nhất ở hai đầu. Đây là **hai biển dấu hỏi**, không phải hai trụ tinh thể.
4. **Sorting:** `AlignedWalkway = Ground/15`; glow `Props/35`; đế đá–tinh thể `Props/40`; hai dấu hỏi `Props/45`; bảng `THỬ THÁCH` `Props/50`. Nhân vật vẫn ở layer `Player`.
5. **Va chạm:** nhân vật đứng trên collider của nền, không đứng trên tinh thể, beacon, bảng, quầng sáng. `QuizTrigger_01/02/03` vẫn kích hoạt riêng như cũ.
6. **Giữ nguyên gameplay:** NPC Elder, 3 trạm toán, 8 xu, 3 mạng, chướng ngại vật, checkpoint, rương khóa cuối và chuyển Map 2.

## Cách dùng

1. **Giải nén vào một thư mục riêng** (không ghi đè từng file lên V10 để tránh lẫn cache hoặc đối tượng cũ).
2. Trong Unity Hub, `Add project from disk`, chọn thư mục chứa `Assets`, `Packages`, `ProjectSettings`. Unity 6.6 (`6000.6.1f1`) là phiên bản người dùng đã chạy V10.
3. Mở `Assets/Scenes/Level01_PirateIsland.unity`, nhấn **Play**.
4. Đi đến **THỬ THÁCH 2**. Kiểm tra chỉ có **một** cụm đá–tinh thể phía trên mặt sàn đá, hai biển `?` hai bên; nhân vật đứng trên phần mặt sàn chứ không bước lên collider của trụ.
5. Chọn `Environment > MathStation_02` ở Hierarchy khi đang chạy, xác nhận có `MathCrystal`, `MathCrystalGlow`, `Beacon_Left`, `Beacon_Right`, `MathSign` (mỗi object một bản); bên `Checkpoint_01`, SpriteRenderer phải **disabled**, nhưng `Checkpoint` và trigger Collider2D vẫn có.
6. Thử nhảy/đi bộ qua cả hai mép sàn đá; thử mất mạng và hồi sinh tại checkpoint. Giải đủ 3 trạm, nhặt đủ 8 xu, mở rương để chuyển Map 2.

## Kiểm tra & giới hạn

Đã kiểm tra **50/50** mục ở mức mã nguồn, asset và cấu trúc scene, xem `KIEM_TRA_V11.md`. File ZIP đã được kiểm tra toàn vẹn. **Chưa chạy được Unity Editor/Play Mode trong môi trường đóng gói**, nên cần xác nhận lần cuối bằng checklist trong Unity trước khi phát triển Map 2.
