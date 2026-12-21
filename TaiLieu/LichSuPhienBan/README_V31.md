# MathRunner V31 – sửa hiển thị player/NPC

Tiếp nối V30, giữ thiết kế Map 3.

- Cấp spriteID riêng, ổn định cho từng sprite ở mọi texture; loại bỏ mã trùng giữa sheet mèo/NPC/đồ vật. Giữ nguyên GUID asset và internalID để các animation/prefab vẫn tham chiếu đúng.
- PlayerController chỉ nhận sprite từ sheet mèo hoặc ảnh mèo dự phòng; nếu có sprite khác sẽ tắt Animator lỗi và dùng mèo dự phòng, thay vì tiếp tục hiển thị NPC.
- Không tự bật lại Animator đã tắt vì sprite sai khi khởi tạo.

Cách mở: dừng Play, đóng project cũ, giải nén V31 vào THƯ MỤC MỚI. Unity Hub → Add project → MathRunnerMenuFixed, chờ import hoàn tất, mở Assets/Scenes/MainMenu.unity và Play. Không chép đè lên Library/cache của bản cũ.

Video đang để Game Scale 2.3x nên HUD bị cắt: đưa Scale về mức nhỏ nhất vừa khung (thường 1x), chọn 16:9 và Play Maximized nếu muốn khung rộng.

Kiểm thử cần làm trong Unity: vào Map 1, kiểm tra mèo khi đứng/chạy/nhảy/chém; NPC chỉ hiển thị một nhân vật trong mỗi sprite. Lặp lại sau chơi lại và chuyển Map 2/3. Nếu còn lỗi, gửi video kèm Console và Inspector Player/PlayerVisual.

Chưa chạy Unity Play Mode hoặc Unity compiler trong môi trường đóng gói. Đã kiểm tra cú pháp C#, định danh sprite duy nhất và tham chiếu sprite trong animation/prefab.
