# Checklist Play Mode — MathRunner Main Menu

> Chưa có kiểm thử Unity Editor thực tế. Đánh dấu các ô này **sau khi chạy Play Mode** trên máy có Unity 6000.6.1f1.

## 1. Biên dịch, import
- [ ] Unity Console không có lỗi biên dịch.
- [ ] Mở `Assets/Scenes/MainMenu.unity`, Play thấy nền bến cảng, mèo hải tặc, logo và đủ **năm nút**.
- [ ] Nếu dùng Tools → MathRunner → Build Editable Main Menu, các nút tồn tại trong Hierarchy trước khi Play và vẫn hoạt động sau khi lưu/mở lại scene.
- [ ] Tools → MathRunner → Audit Main Menu báo đủ asset/scene.

## 2. Điều khiển giao diện
- [ ] Rê chuột vào nút → đổi màu, phóng nhẹ. Nhấn nút → thu nhỏ tức thời.
- [ ] Điều hướng bằng các phím mũi tên, Enter kích hoạt được nút.
- [ ] HƯỚNG DẪN mở bảng, đọc đầy đủ tiếng Việt, ĐÓNG/Esc đóng được.
- [ ] CÀI ĐẶT mở được, nhạc bật/tắt thay đổi nguồn nhạc thật, hiệu ứng bật/tắt hoạt động khi nhấn nút.
- [ ] Kéo thanh nhạc/SFX thay đổi đúng âm lượng; đóng mở bảng vẫn giữ giá trị; **thoát và chạy lại** vẫn lưu.
- [ ] THÀNH TÍCH mở được; tài khoản chơi mới hiển thị 0, không có điểm giả.
- [ ] THOÁT hiện HỦY/THOÁT; HỦY trở lại menu; THOÁT chỉ dừng Play trong Editor.

## 3. Chuyển cảnh/tương thích
- [ ] BẮT ĐẦU tải `Level01_PirateIsland`, không NullReference, HUD hiện bình thường.
- [ ] Trong Map 1 giải toán với E rồi A/B/C/D, điểm và HP vẫn cập nhật.
- [ ] Pause → VỀ MÀN HÌNH CHÍNH trở lại MainMenu.
- [ ] Sau khi hoàn thành Map 1, Map 2 và Map 3 vẫn chuyển màn theo game.
- [ ] Khi hoàn thành một map thực tế, quay menu thấy thành tích tăng, khởi động lại app vẫn còn.
- [ ] Nút BẮT ĐẦU của lượt chơi mới không sử dụng sai trạng thái xu/toán/HP cũ.

## 4. Tỉ lệ màn hình / đóng gói
- [ ] Game View 1280×720 (16:9): chữ và 5 nút không tràn.
- [ ] Game View 1920×1080 (16:9): nội dung vẫn cân đối.
- [ ] Game View 1600×900 (16:9): không che phần quan trọng.
- [ ] Game View 1024×768 (4:3): kiểm tra thêm vì thiết kế ưu tiên 16:9.
- [ ] Build độc lập Windows: scene đầu là MainMenu, Start/Settings/Achievements/Exit hoạt động.

Nếu có lỗi, gửi ảnh Console, Game View và scene đang mở. Không đánh dấu đạt nếu chưa chạy.
