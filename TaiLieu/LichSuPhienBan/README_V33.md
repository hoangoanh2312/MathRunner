# MathRunner V33 – tạo hình Map 3 và boss chủ động đánh

Dựa trên V32. Giữ sửa mèo Menu → Map 1 và camera Map 3 chỉ đi ngang.

## Hình ảnh mới
- Quái ma tròn đổi thành thủy thủ ma có mũ, áo, mắt sáng và dao.
- NPC dẫn đường đổi thành hoa tiêu ma cầm đèn vàng và bản đồ; E vẫn mở hội thoại.
- Boss có 4 tư thế riêng trong CaptainPosesV33: chờ, giơ kiếm, vung chém, thu kiếm. Giữ kích thước thân và căn chân theo từng tư thế. Thanh máu dày, vàng-đỏ và ánh tím phía sau.

## Đánh boss
Trong phạm vi 8 đơn vị, boss tiến gần người chơi trong giới hạn boong đấu. Boss không tuần tra qua lại bằng EnemySlime nữa.
Khoảng cách <=3.15 và độ lệch cao <=1.9: giơ kiếm/cảnh báo 0.9 giây → chém 0.4 giây → thu kiếm 0.55 giây → nghỉ 1.05 giây.
Dưới hoặc bằng nửa HP: hai đòn, có cảnh báo trước từng nhát. Có thông báo khi vào giai đoạn này. Hướng chém khóa suốt mỗi lần lấy đà để người chơi có thể né phía sau.
Chỉ trạng thái Strike kiểm tra vùng sát thương. Chạm thân boss không gây mất tim. Mỗi PlayerHealth chỉ nhận một lần gọi sát thương mỗi nhát; thời gian bất tử của player vẫn giữ nguyên.
Không rung camera, không tự bật theo dõi dọc. Không thay đổi vàng/giá/nâng cấp/lịch sử/rương/trạm toán.

## Mở
Giải nén vào thư mục mới → Unity Hub → Add → MathRunnerMenuFixed → Assets/Scenes/MainMenu.unity → Play.

## Cần thử trong Unity
1. Menu → Map 1: hình mèo và animation vẫn đúng.
2. Map 3: quái/NPC đúng hình mới; tương tác NPC bằng E.
3. Tới khu boss: đứng cách khoảng 4–6 đơn vị, boss tiến gần và dừng lấy đà. Kiếm giơ lên rõ trước đòn.
4. Đứng ngoài tầm chém hoặc né ra sau lưng boss trước khi chém: không mất tim. Đứng trong vùng chém: mất tim nếu không đang bất tử.
5. Chạm thân ở lúc chờ/thu kiếm/nghỉ: không mất tim. Dưới nửa HP: nhìn thấy hai nhát với khoảng nghỉ và báo đòn.
6. Pause ở lúc lấy đà/chém: hoạt ảnh và sát thương dừng; tiếp tục bình thường khi Resume.
7. Hạ boss lúc đang chém: hiệu ứng dừng; đủ 8 xu/3 trạm thì rương mở như cũ.

## Kiểm tra đã làm
Xem VALIDATION_V33.txt. Không có Unity Editor trong môi trường tạo ZIP, nên chưa biên dịch bằng Unity hoặc chạy Play Mode. Không khẳng định kết quả hiển thị/va chạm đã được kiểm thử thực tế.
