# MathRunner V32 – Menu → Map 1 / camera Map 3

Dựa trên V31. Không thay đổi dữ liệu tài khoản, vàng, cửa hàng, nâng cấp hay lịch sử.

## Sửa player khi chuyển cảnh
Thông tin tái hiện: mở Map 1 trực tiếp bình thường, Menu → Map 1 mới sai hình.
V32 khởi tạo lại Animator ở Start và sau bước setup của map, tránh giữ Animator đã bị tắt bởi nhánh dự phòng trong Awake.
Mỗi player sở hữu một texture mèo giải mã trực tiếp từ PNG gốc (lưu dạng TextAsset .bytes), cùng 47 vùng sprite theo metadata gốc. Không dùng chung texture/atlas với menu hoặc NPC. Sau khi Animator chọn khung hình, LateUpdate dùng khung tương ứng từ texture riêng trước khi căn chân. Giữ chuyển động, animation và collider cũ. Texture/material/sprite tạo lúc chạy được dọn khi player bị hủy.
Đây là biện pháp sửa luồng khởi tạo và tách tài nguyên hiển thị; chưa xác nhận nguyên nhân cuối cùng trong Unity của người dùng.

## Camera Map 3
Target vẫn là Player, không phải NPC. Tắt followY, khóa camera Y=0, offset Y=0; camera chỉ di chuyển ngang, smoothSpeed=5 như Map 1. Giữ giới hạn X của Map 3. Map 1–2 không đổi thiết lập.

## Mở và thử đúng lỗi
Giải nén vào thư mục mới, Unity Hub → Add project → MathRunnerMenuFixed.
Mở Assets/Scenes/MainMenu.unity, Play, Bắt đầu → nhập tên → vào Map 1.
Thử đứng/chạy/nhảy/chém, thoát về Menu rồi vào lại. So sánh với Play Map 1 trực tiếp.
Vào Map 3, chạy và nhảy: camera phải giữ nguyên độ cao, chỉ đi ngang theo player.
Có thể chọn Tools → MathRunner → Check V32 Player and Camera (Play Mode) để xem chẩn đoán trong Console. Nếu phát hiện lỗi, gửi dòng Console và Inspector PlayerVisual lúc đang Play.

## Giới hạn kiểm tra
Môi trường đóng gói không có Unity Editor: chưa chạy Menu → Map 1 thực tế, chưa biên dịch bằng Unity và chưa kiểm tra rendering/physics trong Play Mode. Kết quả kiểm tra offline ghi trong VALIDATION_V32.txt. Không coi kiểm tra cú pháp là đã xác nhận hết lỗi hiển thị.
