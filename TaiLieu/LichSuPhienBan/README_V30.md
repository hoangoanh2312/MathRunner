# MathRunner V30 – Map 3 Tàu Ma

Nâng cấp từ file MathRunner_V28.zip được cung cấp. Không bao gồm một bản V29 chưa được cung cấp.

## Mở game
Giải nén, Unity Hub → Add project from disk → MathRunnerMenuFixed.
Phiên bản project: Unity 6000.6.1f1. Mở Assets/Scenes/MainMenu.unity rồi Play.
Map 3 được dựng bởi Level03RuntimeSetup khi chạy, vì vậy các hình mới xuất hiện trong Play Mode.

## Đã thay đổi
- Nền biển trăng xanh, boss thuyền trưởng giáp lớn và mặt sàn gỗ mới từ các PNG riêng.
- Viền sàn vàng, ánh đèn ấm và quầng sáng quanh rương. Giữ 15 đoạn đường đi, 8 xu, 3 trạm toán.
- Boss cao 3 đơn vị, thanh máu rộng hơn; động tác lấy đà/vung chém bằng transform, có vạch cảnh báo trên sàn. Đây không phải animation skeletal nhiều khung.
- Giữ sát thương chỉ trong thời gian chém, mỗi người chơi chỉ trúng một lần mỗi đòn; thân boss không gây sát thương.
- NPC Map 3 không tự bật hội thoại khi chạm; đến gần và nhấn E.
- Rương kiểm tra khoảng cách trực tiếp, không phụ thuộc cờ trigger. E/F luôn phản hồi điều kiện còn thiếu kể cả ngay sau lời nhắc.
- Giữ HUD biểu tượng V28, cửa hàng, nâng cấp, lịch sử, điểm và điều kiện thắng.

Thiết kế được áp dụng theo tinh thần ảnh phác họa; bố cục màn dài và các đối tượng cũ vẫn được giữ. Không phải bản sao từng pixel của ảnh.

## Kiểm thử tại máy người dùng
Chưa chạy Unity Editor, chưa build và chưa kiểm thử Play Mode tại môi trường tạo ZIP.
1. Chờ import xong, kiểm tra Console không có lỗi biên dịch.
2. Tools → MathRunner → Audit Final Map 3 để kiểm tra sprite import.
3. Vào Map 3: kiểm tra nền, sàn, độ cao bước nhảy và boss quay đúng hướng.
4. Đi xuyên vùng NPC không bị dừng; nhấn E mở hội thoại; Đóng phải tiếp tục đi được.
5. Tới rương lúc thiếu xu/trạm/boss, nhấn E nhiều lần: mỗi lần đều hiện lý do thiếu.
6. Thu đủ 8 xu, giải đủ 3 trạm, hạ boss: E/F mở rương và hiện kết quả một lần.
7. Kiểm tra chạm thân boss ngoài lúc chém không mất tim; tránh khỏi vạch cảnh báo trước khi đòn chém bắt đầu.
8. Kiểm tra pause giữa đòn, chết/hồi sinh, chơi lại và cửa hàng/lịch sử.

## Tài nguyên mới
MoonlitSeaV30.png, CaptainV30.png, DeckV30.png: ảnh tạo cho bản này. PNG được giữ nguyên; sprite UV cắt phần viền trong suốt để bám mặt sàn. Các ảnh concept không được dùng làm một nền chứa sẵn nhân vật/UI.
