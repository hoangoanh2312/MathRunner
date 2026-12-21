# MathRunner — V15: sửa nền Map 2 đen / vô hình

## Triệu chứng thực tế trong video V14
Trong Level02_PirateCave, HUD, Pirate Cat, xu, đuốc vẫn hiển thị, nhưng nền hang động và các nền sàn đá/gỗ không hiển thị (màn đen). Nhân vật vẫn tương tác được với collider vô hình.

## Nguyên nhân và thay đổi
- Scene Map 2: `Global Light 2D` chỉ có `m_ApplyToSortingLayers: 00000000` (Default). Sprite nền và sàn dùng `Background` và `Ground` nên không được chiếu sáng bằng Sprite-Lit shader.
- Mở rộng lớp được chiếu sáng tại `Assets/Scenes/Level02_PirateCave.unity`: Default, Background, Ground, Props, Enemies, Player, Foreground, UI.
- `Assets/Scripts/Level02RuntimeSetup.cs`: dùng unlit sprite material riêng cho nền hang và mặt sàn Map 2, không phụ thuộc ánh sáng, vẫn dùng SpriteRenderer và collider tách biệt.
- Không sửa Level01_PirateIsland hoặc Level01RuntimeSetup.
- Độ khó Map 2 V14 Mức 2 (13 bệ, 8 xu, 3 slime, 2 cụm gai, 3 thử thách, checkpoint, rương) giữ nguyên.

## Hướng dẫn mở dự án
1. Giải nén V15 vào thư mục MỚI (không ghi đè V14).
2. Unity Hub -> Add project from disk -> chọn thư mục `MathRunner_DA23TTA_Map2_V15_FixBackground` chứa `Assets`, `Packages`, `ProjectSettings`.
3. Mở `Assets/Scenes/Level02_PirateCave.unity`; Play.
4. Phải thấy nền hang động xanh tối có tinh thể phát sáng và các bệ đá/gỗ ngay sau khi vào màn. Kiểm tra chân nhân vật chạm mặt bệ nhìn thấy (không đứng trong không trung).
5. Đi qua Map 2; kiểm tra nhảy, xu, slime, bẫy, checkpoint, ba câu toán, HUD/Pause, rương cuối, restart.
6. Mở Map 1 và mở rương để kiểm tra chuyển Map 2 không làm mất nền.

## Trạng thái kiểm tra
Đã kiểm tra tĩnh source, tài nguyên, sorting layer, giữ nguyên mã Map 1, và toàn vẹn ZIP. **Chưa chạy Unity Play Mode** trong môi trường đóng gói; bản V15 cần bạn xác nhận bằng cách chạy game trên Unity Editor.
