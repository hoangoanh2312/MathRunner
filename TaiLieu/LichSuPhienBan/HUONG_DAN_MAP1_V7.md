# MathRunner - Map 1 V7

Bản V7 được tạo trực tiếp từ `MathRunner_DA23TTA_Map1_HoanThien_V6(1).zip`.

## Nội dung chỉnh sửa

- Căn lại hộp thoại NPC Ông Lão: tên NPC, nội dung và nút OK nằm gọn trong khung, không còn chữ tràn/lệch sang trái.
- Nội dung hội thoại dùng vùng text rộng hơn, căn trên-trái và giãn dòng ổn định.
- Hai biển dấu `?` của mỗi trạm toán dùng cùng một baseline Y, vị trí X đối xứng tuyệt đối và cùng scale.
- Giữ nguyên gameplay, câu hỏi toán, âm thanh, Map 2 và toàn bộ logic của V6.

## Kiểm thử trong Unity

1. Mở `Assets/Scenes/Level01_PirateIsland.unity`.
2. Play và đi đến Ông Lão: kiểm tra tiêu đề/nội dung/OK không chồng nhau.
3. Đi tới cả 3 trạm toán: hai dấu `?` phải cùng chiều cao, cân đối hai bên.
4. Kiểm tra Console = 0 Error.
