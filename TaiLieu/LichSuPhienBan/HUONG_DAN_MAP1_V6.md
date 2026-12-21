# Hướng dẫn kiểm thử Math Runner – Map 1 V6

## Mở project
1. Giải nén ZIP vào thư mục mới.
2. Unity Hub → **Add project from disk**.
3. Chọn thư mục chứa `Assets`, `Packages`, `ProjectSettings`.
4. Mở bằng Unity **6000.6.1f1**.
5. Mở `Assets/Scenes/Level01_PirateIsland.unity`.
6. Chờ Unity import các WAV/PNG mới, Console hết compile rồi bấm Play.

## Kiểm tra theo thứ tự
- Màn đầu: 4 thẻ điều khiển A/D, SPACE, J, E; nút Bắt đầu.
- HUD: HP, xu, toán, điểm, thời gian; nút Pause không che đồng hồ.
- Đi khoảng 5–6 world unit từ điểm xuất phát mới gặp **Ông Lão**.
- Chạm Ông Lão: hộp thoại hiện; phải bấm **OK** (hoặc Enter/E) mới đóng.
- Không còn Merchant/Priestess ở cuối Map 1.
- Trạm toán không còn hai ngọn lửa lớn; có bệ xanh-vàng, pha lê, biển trạm và cờ `?`.
- Chọn sai: nút sai đỏ trong chốc lát, sau đó hết đỏ; dòng dưới đưa gợi ý và mất 1 tim.
- Chọn đúng: nút xanh rồi đóng bảng.
- Chạm slime/bẫy: xuất hiện sao choáng quanh đầu; nhân vật bị khóa ngắn và nhấp nháy trong 5 giây bất tử.
- Nghe được nhạc nền và SFX khi nhảy/nhặt xu/bị thương/trả lời/chém/mở rương.
- Pause: có Tiếp tục và Bật/Tắt âm thanh.
- Giải đủ 3/3 toán rồi chạm rương → tự chuyển Map 2, không có Chơi lại.

> Bản ZIP đã được kiểm tra cấu trúc, cú pháp cân bằng và tính toàn vẹn file. Play Mode cuối cùng cần chạy trực tiếp trên Unity ở máy để xác nhận cảm giác hình ảnh/âm thanh.
