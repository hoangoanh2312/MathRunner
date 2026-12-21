# MathRunner – Map 1 V11 (Sửa trụ thử thách 2)

Đây là bản sửa tiếp theo V10. Giải quyết trụ tinh thể trùng do visual `Checkpoint_01`, thay nền gỗ trạm 2 bằng nền đá không thay đổi collider, dùng **hai** dấu hỏi mỗi trạm và giữ lại toàn bộ gameplay Map 1 V9/V10. Không thay đổi script giải toán, NPC, rương hoặc chuyển Map 2.

Hướng dẫn chạy/kiểm tra: [`HUONG_DAN_MAP1_V11.md`](HUONG_DAN_MAP1_V11.md). Báo cáo kiểm tra mã nguồn: [`KIEM_TRA_V11.md`](KIEM_TRA_V11.md).

Mở Unity bằng thư mục chứa `Assets`, `Packages`, `ProjectSettings`. Scene: `Assets/Scenes/Level01_PirateIsland.unity`.

**Cần kiểm tra trực tiếp bằng Play Mode** trước khi coi gameplay Map 1 hoàn tất và triển khai Map 2.


## Cập nhật V12
- Chuẩn hóa cả 3 trạm toán theo mẫu nền đá như Thử thách 2.
- Xóa ảnh/collider của Crate_01 và Crate_02 để tránh đứng lên đồ gỗ.
