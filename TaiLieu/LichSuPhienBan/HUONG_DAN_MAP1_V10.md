# MathRunner – Map 1 V10: sửa trụ thử thách 2, sorting, collider

Bản **V10 được chỉnh trực tiếp từ V9**, giữ nguyên hai scene, các nhiệm vụ, NPC, hệ thống trả lời câu hỏi, HUD và cấu hình Build Settings.

## Đã chỉnh

1. **Trụ thử thách 2 (đồng bộ cả trụ 1 và 3):** bỏ `MathStageDeck` bằng gỗ bị chồng lên sàn và đã thừa. Dùng sprite `StationStoneCrystal.png` tách sạch từ ảnh sprite nguồn: hình gồm **đế đá, tinh thể xanh và hạt phép thuật**, không lấy lại hình đang động của `Checkpoint_01`.
2. **Hiệu ứng:** thêm `StationCrystalGlow.png` và `MathCrystalGlowPulse.cs`. Quầng sáng xanh nằm phía sau tinh thể, nhấp nháy nhẹ. Đế đá được đặt bám theo `collider.bounds.max.y` của sàn, nhô lên phía trên mặt gỗ ~0,035 Unity unit.
3. **Sorting Layer / Order:** `AlignedWalkway` = `Ground / 15`; glow = `Props / 35`; đá và pha lê = `Props / 40`; dấu hỏi = `Props / 45`; bảng chữ = `Props / 50`. `Player` ở Sorting Layer `Player`, sau `Props`. Bảng chữ nâng lên không chồng lên đỉnh tinh thể.
4. **Đối tượng trùng:** `GetUniqueStation()` rà soát các đối tượng đang bật/tắt tên `MathStation_01/02/03` và tên kèm `(Clone)`. Mỗi trạm chỉ còn một root; mỗi root chỉ một `MathCrystal`, `MathCrystalGlow`, `Beacon_Left`, `MathSign`. Các đối tượng cũ `MathStageDeck`, `Beacon_Right`, `Torch_Left/Right` bị tắt và hủy nếu còn.
5. **Collider:** giữ `BoxCollider2D` trên sàn gốc, **không** cấp collider cho đế đá, pha lê, bảng hiệu hoặc ánh sáng. Collider còn sót ở trang trí bị tắt bởi `NormalizeMathStationColliders()`. Các vùng câu hỏi `QuizTrigger_01/02/03` vẫn là trigger riêng, không thay đổi.

## Các file thay đổi

- `Assets/Scripts/Level01RuntimeSetup.cs` — đồng bộ vị trí hiển thị, chống đối tượng trùng, sorting, collider.
- `Assets/Scripts/MathCrystalGlowPulse.cs` và `.meta` — mới.
- `Assets/Resources/MathRunner/StationStoneCrystal.png`, `StationCrystalGlow.png` và `.meta` — mới.

`Assets/Scenes`, `Packages`, `ProjectSettings`, toàn bộ sprite cũ và các script NPC/quiz/gameplay V9 **không thay đổi**.

## Mở trên Unity

Giải nén ZIP, dùng **Unity Hub > Add project from disk** trỏ tới thư mục có `Assets`, `Packages`, `ProjectSettings`. Chọn Unity **6000.6.1f1** hoặc bản tương thích. Mở `Assets/Scenes/Level01_PirateIsland.unity`, chạy **Play**.

## Checklist Play Mode

- [ ] Trụ 2: hình đế đá nằm **trên** sàn gỗ, tinh thể xanh và sáng nhấp nháy không bị che.
- [ ] Trụ 1 và 3: hình đồng bộ với trụ 2, không trùng trụ hoặc hai bảng `?`.
- [ ] Bật/tắt đối tượng `Environment/MathStation_02`, quan sát `MathCrystal`, `MathCrystalGlow`, `Beacon_Left`, `MathSign` chỉ có mỗi loại một bản.
- [ ] Người chơi đứng trên mặt gỗ, không đứng trên đế đá, tinh thể, banner, bảng `?`.
- [ ] Trạm 1/2/3: lần đầu tự mở, sau hồi sinh dùng E/F, chỉ cộng điểm khi giải đúng.
- [ ] NPC_Elder: không tự mở lời thoại lặp khi đi qua lại gần.
- [ ] Vẫn 8 xu, 3 mạng ban đầu, checkpoint hồi sinh, bẫy/slime hoạt động, rương chỉ mở sau 3/3 thử thách và chuyển Map 2.

**Giới hạn xác minh:** đã kiểm tra tĩnh mã, tài nguyên, đường dẫn và tính toàn vẹn gói ZIP. Chưa chạy Unity Editor/Play Mode ở môi trường đóng gói, cần thực hiện checklist trên Unity của người dùng.
