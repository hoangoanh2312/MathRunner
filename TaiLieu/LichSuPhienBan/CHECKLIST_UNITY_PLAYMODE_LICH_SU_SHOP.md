# CHECKLIST UNITY PLAY MODE – CẦN THỰC HIỆN TRÊN MÁY CÓ UNITY 6

**Trạng thái chung: CHƯA CHẠY PLAY MODE**, các ô bên dưới chưa đánh dấu.

- [ ] Mở project bằng Unity Hub 6000.6.1f1, Console không có lỗi C#.
- [ ] MainMenu hiển thị nút và trang THÀNH TÍCH, từ đó mở LỊCH SỬ và chuyển trang được.
- [ ] MainMenu → Map 1, sau đó hoàn thành Map 1 và Map 2, đi tới Map 3.
- [ ] Nhặt 1 xu → vàng tăng 10, xu và điểm vẫn tính như nguồn cũ.
- [ ] Chém hụt không tăng sát thương và không ghi nhận đòn trúng.
- [ ] Chém trúng quái → hiện thông báo, sát thương +1, đòn đánh áp dụng lên HP.
- [ ] Chém nhiều lần không vượt sát thương tối đa 10.
- [ ] Hạ quái thường → +20 vàng và tăng số quái hạ.
- [ ] Nhấn B khi chơi → cửa hàng mở, game dừng, ESC/B đóng → chơi tiếp.
- [ ] Pause → Shop → đóng Shop vẫn ở Pause, nhấn Tiếp tục mới chạy.
- [ ] Khi đang trả lời toán, B chọn đáp án thứ 2 thay vì mở cửa hàng.
- [ ] Thiếu vàng → không thể mua vật phẩm.
- [ ] Đủ 80 vàng → mua Kiếm Thép, trừ đúng 80, sát thương cơ bản +2.
- [ ] Không thể mua Kiếm Thép lần thứ hai.
- [ ] Đủ 100 vàng → mua Giáp, tối đa HP +1 và giữ qua chuyển scene.
- [ ] Mất máu → đủ 30 vàng mua Bình Máu hồi 1 HP, trừ đúng 30 vàng.
- [ ] Máu đầy → không thể mua Bình Máu.
- [ ] Boss có 18 HP, không chết do chỉ đứng gần bấm một nút ngoài hitbox; bị hạ sau các đòn đánh thật.
- [ ] Boss hạ → cộng 100 vàng, có thể tương tác rương sau khi đủ xu + toán.
- [ ] Mở rương cuối Map 3 → cộng đúng 250 vàng một lần, hiện 4 món và màn hình chiến thắng, KHÔNG có Map 4.
- [ ] Hoàn thành Map 1/2/3 → lịch sử thêm lượt tương ứng (không thêm lượt do restart khi chưa hoàn thành).
- [ ] Thoát và chạy lại: vàng, trang bị, tổng thành tích và lịch sử hoàn thành map vẫn có.
- [ ] Chơi lại Map 1 → sát thương tăng từ chém được reset, còn Kiếm/Giáp đã mua vẫn có.
- [ ] Kiểm tra tỷ lệ màn hình 16:9, 4:3: SHOP, Pause, lịch sử không chồng nút.
- [ ] Build desktop, kiểm tra PlayerPrefs qua lần chạy lại, Console không lỗi.

Ghi ảnh chụp từng màn hình và Console khi thực hiện. Bản ZIP chưa có ảnh chụp Unity Play Mode bởi chưa được chạy ở môi trường này.
