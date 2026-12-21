# MATH RUNNER V26 – bản sửa trên nguồn V25

**Ngày đóng gói:** 22/10/2026. Dự án Unity 6000.6.1f1.

## Nội dung đã chỉnh trong mã nguồn

- **Nhân vật mèo:** cố gắng khôi phục `PlayerVisual` từ prefab khi thiếu SpriteRenderer/sprite, buộc hiển thị sprite và trạng thái Idle ngay khi vào cảnh. Chỉnh thứ tự hiển thị. Không thêm mèo thứ hai nếu prefab gốc vẫn hợp lệ.
- **Nhảy và tốc độ:** lực nhảy cơ bản 10 → 8,3, tốc độ cơ bản 6 → 5,6. Mỗi cấp chạy cộng 6% thay cho +1,1 đơn vị, mỗi cấp nhảy cộng 6,5% thay cho +1,45 đơn vị. Giới hạn tốc độ tổng tối đa 7,25 và lực nhảy tối đa 10,2. Thưởng trạm toán tăng nhẹ, tối đa 2 bậc, không cộng dồn vô hạn. Lướt không trung khi giữ SPACE được giới hạn tối đa 0,16 giây mỗi cú nhảy.
- **Camera:** snap lại theo mèo sau khi chuẩn hóa vị trí xuất hiện trong Map 1, chỉnh điểm ngắm/cảm giác bám ở Map 3. Camera bám theo Player hiện có vẫn được giữ nguyên.
- **Giao diện:** giảm kích thước HUD trên, thu gọn nhóm HP/xu/toán/điểm, tách nút Shop và timer, hiển thị tên người chơi; chỉnh văn bản cửa hàng để khớp khả năng nâng cấp mới.
- **Map 3:** bổ sung các cụm cảnh quan riêng tại mũi tàu hỏng, boong ma và đuôi tàu/thuyền trưởng; giữ 15 sàn chơi và 8 xu, 3 trạm toán, checkpoint, rương cuối. Thu nhỏ thanh HP quái. HP quái tăng 18 → 36 → 64; thuyền trưởng có 150 HP.
- **Lịch sử:** giữ cơ chế nhập tên trước khi chơi, lịch sử theo tên người chơi từ V25, giữ số vàng, cửa hàng, tăng sát thương. Không xóa dữ liệu PlayerPrefs.

## Mở dự án và chạy

1. Giải nén ZIP **vào thư mục mới**, không ghi đè V25.
2. Trong Unity Hub, Add Project, chọn thư mục `MathRunnerMenuFixed`.
3. Dùng Unity **6000.6.1f1** hoặc phiên bản tương thích đã cài của Unity 6.6.
4. Mở `Assets/Scenes/MainMenu.unity`, bấm Play.
5. Nhập tên, chạy Map 1 → Map 2 → Map 3. Dùng A/D di chuyển, SPACE nhảy, J/K chém, E/F tương tác, B mở cửa hàng.

**Lưu ý:** Dòng `Display 1` trên thanh Game View của Unity là bộ chọn màn hình hiển thị, bình thường không phải lỗi. Nếu màn hình Game thực sự đen, kiểm tra Game View/Camera và Unity Console.

## Kiểm tra trước khi bàn giao

- Đã đọc, sửa mã nguồn gốc V25 và soát cú pháp dấu ngoặc ở 35 tệp C#.
- 19 tên ảnh tài nguyên mà `Level03RuntimeSetup` truy cập bằng `Art(...)` đều có tệp PNG.
- Ước lượng khoảng nhảy vật lý trên 14 bước chuyển sàn Map 3: không có khoảng trống nào vượt quá quãng nhảy cơ bản trong phép tính giản lược (không thay thế kiểm thử chơi thực tế).
- Có kiểm tra tính toàn vẹn ZIP (CRC).

**Chưa chạy Unity Editor / Play Mode trong môi trường tạo ZIP**, nên không thể xác nhận 100% hoạt ảnh, vật lý, camera hay UI khi chạy thực. Sau khi mở, nếu có lỗi, hãy chụp Unity Console cùng Game View để khoanh đúng nguyên nhân.

Báo cáo tự động: `BAO_CAO_KIEM_TRA_TINH_V26_20261022.json`.
