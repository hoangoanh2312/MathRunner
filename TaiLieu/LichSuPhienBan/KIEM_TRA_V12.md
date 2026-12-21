# KIỂM TRA V12

## Kiểm tra tĩnh đã thực hiện
- Có gọi `NormalizeStationDecor()` sau `MakeWalkableSurfacesVisible()`.
- `Platform_Wood_01`, `Ground_Checkpoint`, `Ground_NPC` đều dùng sprite `StoneWalkwayTile`.
- `Crate_01`, `Crate_02` được vô hiệu hóa collider, ẩn SpriteRenderer và `SetActive(false)`.
- `Checkpoint_01` vẫn giữ trigger checkpoint nhưng ẩn phần sprite trùng.
- `MathStation_01..03` vẫn giữ tinh thể, glow, sign và 2 beacon dấu hỏi.

## Lưu ý
Chưa xác thực Play Mode trong môi trường này. Cần mở Unity để test trực tiếp chuyển động và va chạm.
