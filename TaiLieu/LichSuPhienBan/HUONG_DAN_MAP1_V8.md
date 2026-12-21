# MathRunner_DA23TTA — Map 1 V8

## Sửa dứt điểm từ V7

- Sửa metadata Unity cho `MathSign_1..3` và `WoodDeckTile`: kích thước sprite giờ khớp PNG thật; thêm metadata ổn định cho beacon, hiệu ứng choáng, audio và các script còn thiếu `.meta`.
- Chuẩn hóa collider của toàn bộ mặt đi được (bến đầu, platform gỗ, đảo cỏ, cầu, các bãi slime/bẫy/checkpoint/NPC/rương) thành collider đặc, đúng kích thước/offset; chỉ các zone tương tác như bẫy, xu, checkpoint, NPC, quiz và rương mới dùng trigger.
- Canh lại X từng trạm toán theo tâm collider mặt sàn thực tế thay vì giá trị X lệch nửa đơn vị; hai biểu tượng `?` dùng chung baseline, cùng scale và đối xứng X. Chân biểu tượng chạm sàn, biển `THỬ THÁCH` được đặt theo chiều cao sprite để sát đỉnh hai biểu tượng.
- Vô hiệu hóa collider ngoài ý muốn trên phần trang trí của trạm toán để người chơi không thể đứng lên biển/cờ/pha lê vô hình.
- Chuẩn hóa collider trigger NPC/rương; canh đáy hình rương theo mặt sàn cuối, tránh bị chìm vào bến.
- Giữ nguyên điều khiển, hệ xu, slime/bẫy, checkpoint, câu hỏi và quy tắc mở rương; rương vẫn chỉ hoàn tất Map 1 sau khi giải đủ 3 thử thách và tự chuyển `Level02_PirateCave`.
- Pause có Tiếp tục, bật/tắt âm thanh và Chơi lại Map 1; HUD/quiz/NPC dialog vẫn được tạo runtime, tự co theo CanvasScaler.

## Kiểm thử cần chạy trong Unity 6000.6.1f1

1. Mở `Assets/Scenes/Level01_PirateIsland.unity`, chờ Unity import xong; Console không có lỗi sprite rect hoặc lỗi biên dịch.
2. Play: kiểm tra chân nhân vật tiếp đất trên các thanh gỗ/cỏ/cầu, không đứng trên banner/cờ `?`/pha lê; đi xuyên trigger NPC và rương nhưng không bị collider trang trí chặn.
3. Đi qua đủ 3 trạm: từng banner căn giữa bệ, hai cờ `?` cùng chiều cao và đối xứng, prompt hiện khi đứng trên sàn; câu hỏi mở và đúng/sai vẫn hoạt động.
4. Kiểm tra HP/xu/toán/điểm/đồng hồ; Pause bằng nút và ESC, tiếp tục, tắt/bật tiếng, chơi lại.
5. Giải đủ 3 trạm, chạm rương cuối: panel kết quả hiện rồi tự mở `Level02_PirateCave`. Build Settings đã có cả Map 1 và Map 2.

> Ghi chú: gói đã được kiểm tra cấu trúc/metadata/mã tĩnh trong môi trường này; bước Play Mode và Console vẫn cần xác nhận trên Unity Editor.
