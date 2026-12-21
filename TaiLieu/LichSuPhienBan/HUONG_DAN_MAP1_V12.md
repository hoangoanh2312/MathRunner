# HƯỚNG DẪN MAP 1 V12

## Mục tiêu bản V12
Hoàn tất việc chuẩn hóa 3 trạm toán theo cùng một phong cách như Thử thách 2, loại bỏ khả năng nhân vật đứng trên đồ trang trí bằng gỗ và xóa tình trạng lệch hình tại Thử thách 1.

## Thay đổi chính
1. Ba trạm toán dùng cùng kiểu nền đá (stone walkway) thay cho nền gỗ tại khu vực trạm.
2. Tắt hoàn toàn Crate_01 và Crate_02 (ẩn hình + tắt collider + SetActive(false)).
3. Giữ cụm tinh thể, hiệu ứng và hai bảng dấu hỏi ở mỗi trạm.
4. Không thay đổi logic checkpoint, NPC, xu, slime, bẫy, rương và chuyển Map 2.

## Cách kiểm tra
- Mở scene `Assets/Scenes/Level01_PirateIsland.unity`.
- Chạy Play.
- Đến Thử thách 1, 2, 3.
- Xác nhận người chơi chỉ đứng được trên nền đá/nền chính, không đứng trên thùng gỗ hay đồ trang trí.
