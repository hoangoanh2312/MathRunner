# MathRunner V35

Giải nén vào thư mục mới. Unity Hub > Add Project > MathRunnerMenuFixed.
Mở Assets/Scenes/MainMenu.unity và nhấn Play (Unity 6000.6.1f1).

## Hồ sơ riêng theo tên
- Nhập tên tại menu để đăng nhập hồ sơ cục bộ.
- Vàng, kiếm, giáp, cấp chạy/nhảy, số quái và thành tích tách theo từng tên.
- Tên mới có 0 vàng, chưa sở hữu đồ. Đăng nhập lại cùng tên giữ đồ/vàng của hồ sơ đó.
- Không phân biệt hoa/thường hoặc khoảng trắng đầu/cuối; dấu tiếng Việt vẫn phân biệt tên.
- V35 bắt đầu bộ hồ sơ riêng mới: dữ liệu ví dùng chung từ V34 được giữ nguyên trong vùng lưu cũ, không tự gán cho bất kỳ tên nào. Lịch sử cũ vẫn xem được.

## Giao diện và điều khiển
- Bảng bắt đầu có ảnh mèo, thẻ thao tác màu, hướng dẫn ←/→.
- Di chuyển: ←/→ hoặc A/D. Nhảy: SPACE/W/↑. Chém: J/K. Tương tác: E/F.
- Hội thoại Map 3 có avatar người hoa tiêu; OK bằng chuột, ENTER hoặc ENTER bàn phím số.
- Tạm dừng bằng ESC, các nút được căn cùng chiều rộng và khoảng cách. B mở cửa hàng.
- Bảng toán có 4 đáp án A–D / 1–4 và thanh đếm ngược 10 giây. Các đáp án là số gần nhau, có đúng một đáp án đúng.
- Câu hỏi khó hơn theo map: cộng/trừ có nhớ, nhân, phép tính nhiều bước và ngoặc.

## Vàng và chiến đấu
- Mỗi map có 20 xu phân bố theo chiều dài tuyến đi, đặt trên các mặt sàn có thể đứng.
- Mỗi xu cộng 12 vàng đúng một lần. Mua đồ bằng nút giá.
- Map 1: giải 3 trạm để mở rương. Map 2: đủ 20 xu và 3 trạm. Map 3: đủ 20 xu, 3 trạm và hạ boss.
- Quái thường có nhịp báo đòn ngắn khi áp sát, đánh mất tim và đẩy lùi, rồi đổi hướng để tạo khoảng trống.
- Thân quái còn sống vẫn chặn đường; hạ quái thì bỏ chặn.
- Boss giữ quy tắc: chạm thân không mất tim, chỉ nhát chém trúng mới gây sát thương.
- Sửa việc điều khiển ghi đè lực đẩy sau khi bị đánh; giảm thời gian choáng và miễn sát thương xuống nhịp ngắn.
- Ảnh shop thuộc từng Canvas, được nạp lại khi chuyển scene để tránh icon trắng/mất ở Map 3.

## Kiểm tra trên máy
1. Đăng nhập A, thu vàng và mua kiếm. Về menu đăng nhập B: vàng 0, kiếm chưa mua. Quay lại A: đồ/vàng A còn đúng.
2. Mua đồ trong cả Map 1, 2, 3; kiểm tra ảnh và giá sau chuyển scene, kể cả mở từ Pause.
3. Đóng shop mở từ Pause phải quay lại Pause; tiếp tục mới chạy game.
4. Gặp quái thường, để nó áp sát: sau báo đòn phải có mất tim/đẩy lùi, không kẹt đứng mãi. Thử lúc chưa mua giáp và sau mua giáp.
5. Chạm boss không mất tim; đứng trong nhát chém thì mất tim; né ra ngoài thì không.
6. Câu hỏi chỉ có 4 đáp án. Đếm 10 giây; hết giờ/sai mất một tim; không xử lý hai lần khi bấm nhanh hoặc quá hạn.
7. Bấm E mở hội thoại Map 3: avatar hiện đúng, không tự đóng ngay khung hình mở. Enter/chuột đóng được và trả điều khiển.
8. Đi hết từng map để kiểm tra 20 xu trên tuyến đều thu được; rương báo đúng điều kiện còn thiếu.
9. Thử cửa sổ 16:9, nhỏ và lớn; các nút không chồng nhau. Game view nên để Scale 1x để xem toàn khung.

## Kiểm tra Editor kèm theo
Chạy khi dừng Play Mode:
- MathRunner > Validate V35 Answer Choices: gọi trực tiếp hàm sinh đáp án, kiểm tra 4 lựa chọn khác nhau và chỉ một đáp án đúng, khoảng cách tối đa 3.
- MathRunner > Validate V35 Separate Accounts: kiểm tra hai hồ sơ thử độc lập và giao dịch kiếm thật qua PlayerPrefs; xóa hồ sơ thử và trả lại tên đang dùng sau kiểm tra.

Môi trường bàn giao đã phân tích cú pháp C#, đối chiếu liên kết tài nguyên và kiểm tra ZIP/CRC.
Chưa có Unity Editor ở môi trường này: chưa biên dịch Unity, chưa chạy Play Mode, chưa chạy hai mục kiểm tra Editor. Cần thử các bước gameplay phía trên trên máy chạy Unity.
