# MathRunner V34

## Cập nhật
- Shop có icon gian hàng trên HUD và 5 ảnh minh họa vật phẩm. Loại bỏ dấu chấm ngăn cách trong shop.
- Nút mua hiển thị giá vàng. Bấm giá thực hiện giao dịch ngay, cập nhật ví và chỉ số.
- Món đã sở hữu, máu đầy, cấp tối đa hiển thị trạng thái tương ứng. Bấm vào vẫn có giải thích; không trừ vàng. Thiếu vàng cũng có thông báo.
- Sửa thứ tự lớp cửa hàng khi mở từ Pause, tìm nhân vật theo component, kiểm tra module nhập liệu UI.
- Map 2: căn mặt ván thực tế với collider thay vì mép hình PNG. Ảnh gỗ có khoảng trống lớn phía trên; không đổi tuyến nhảy.
- Thân quái sống có collider rắn riêng, chặn người chơi đi xuyên. Quái ngừng tiến sát khi hai thân đã chạm; hạ quái thì bỏ chặn. Kiếm vẫn đánh được qua vùng truy vấn và chỉ tính một lần mỗi nhát.
- Boss không gây sát thương khi chạm thân. Chỉ Strike có sát thương; giữ cảnh báo và bốn tư thế.
- Câu hỏi có 10 giây cho mỗi lần trả lời. Hết giờ xử lý như sai: mất 1 tim, hiển thị gợi ý, cho lại 10 giây nếu chưa hồi sinh. Không chọn đáp án trễ giờ; phím tương tác mở trạm không tự chọn E/F ngay trong cùng khung hình.
- 6 lựa chọn A–F / 1–6, gồm 1 đúng + 5 nhiễu khác nhau, không âm. Có nhiễu lệch đơn vị, chục và bước nhân.

## Mở dự án
Giải nén vào thư mục mới. Unity Hub > Add project > MathRunnerMenuFixed.
Dùng Unity 6000.6.1f1 theo ProjectVersion.txt. Mở Assets/Scenes/MainMenu.unity > Play.
Không cần xóa PlayerPrefs; vàng và nâng cấp cũ được giữ lại.

## Kiểm thử cần chạy trong Unity
1. Vào Map 1 từ menu, kiểm tra mèo; chuyển Map 2 rồi Map 3.
2. Shop: mua món chưa sở hữu với đủ vàng, xác nhận chỉ trừ đúng một lần và nhận hiệu lực.
3. Món đã sở hữu, thiếu vàng, cấp 3/3, máu đầy: bấm nút có giải thích, ví không thay đổi.
4. Khi thiếu tim, bấm giá bình máu: trừ 30 vàng và hồi 1 tim. Giáp tăng máu tối đa.
5. Mở shop từ Pause, dùng chuột mua/đóng; đóng shop vẫn ở Pause, bấm tiếp tục mới chạy.
6. Đi qua mọi sàn gỗ Map 2 và nhảy giữa sàn: chân mèo chạm mặt ván khi đứng, không dính vào mép bên.
7. Đi sát quái từ hai phía: không xuyên thân; chém hạ quái rồi đi qua. Kiểm tra ở tốc độ tối đa.
8. Đứng sát boss: không mất tim vì chạm, vệt chém trúng mới mất tim. Né ra ngoài vùng chém không mất tim.
9. Mở câu hỏi bằng E/F: không tự chọn đáp án ngay lúc mở; sáu nút đủ trên màn hình.
10. Không trả lời: sau 10 giây trừ đúng một tim, hiện gợi ý; không trừ liên tiếp trong thời gian phản hồi.
11. Trả lời ở giây cuối, nhấn nhiều phím cùng lúc: chỉ xử lý một lần; quá hạn tính hết giờ.
12. Đúng: cộng điểm một lần, đóng bảng và tiếp tục. Sai/hết giờ khi còn 1 tim: hồi sinh và không bị kẹt tạm dừng.
13. Thử màn hình 16:9 và cửa sổ nhỏ: không chồng icon, giá hoặc sáu đáp án.
14. Menu MathRunner > Validate V34 Answer Choices: chạy 5.511 trường hợp trực tiếp trên hàm sinh đáp án (không đụng dữ liệu lưu).

## Mức kiểm tra ở môi trường bàn giao
Có phân tích cú pháp C#, đối chiếu tài nguyên, kiểm tra cấu trúc ZIP và CRC.
Không có Unity Editor tại môi trường này: CHƯA biên dịch Unity, CHƯA chạy Play Mode, CHƯA chạy mục kiểm tra Editor nêu trên. Các mục gameplay cần thử trên máy thật; không xem kiểm tra cú pháp là bảo đảm hết lỗi.

## Ảnh shop
ShopAtlasV34.bytes chứa PNG RGBA được tạo bằng công cụ sinh ảnh tích hợp, cắt 6 ô lúc chạy.
Prompt: atlas trong suốt 3 cột x 2 hàng; kiếm hải tặc, giáp xanh đen viền vàng, bình máu đỏ, giày có cánh, ủng lò xo, gian hàng mái cam; minh họa game 2D, không chữ.
