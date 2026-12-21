# Checklist chạy thật trước khi nộp MathRunner V36

Các ô dưới đây **chưa được đánh dấu đạt** vì cần chạy Unity hoặc bản Windows thực tế.

## Chuẩn bị

- [ ] Mở dự án mới giải nén; Unity tải đủ package, Console không có lỗi biên dịch.
- [ ] `MathRunner → V36 → Run Edit Mode Checks` báo PASS.
- [ ] Mở MainMenu rồi chơi từ đầu; không chỉ mở thẳng scene Map 3.

## Hồ sơ và tiền

- [ ] Nhập tên mới A: 0 vàng, chưa có kiếm/giáp/nâng cấp.
- [ ] Thu ít nhất 7 xu, mua kiếm: trừ đúng 80 vàng, sát thương 3; không mua trùng.
- [ ] Bấm restart, chọn Hủy: quay về Pause và tiếp tục đúng trạng thái.
- [ ] Restart, chọn Đồng ý: ví/đồ trở về đầu map, không giữ vàng vừa nhặt.
- [ ] Hoàn thành map rồi qua map tiếp: đồ và vàng vừa chốt được giữ.
- [ ] Thoát về menu, chọn tên B: không dùng chung đồ/vàng với A; chọn lại A giữ dữ liệu đã chốt.
- [ ] Đang giữa map nhặt vàng/mua đồ rồi thoát ứng dụng; mở lại: trở về dữ liệu trước lượt dở.
- [ ] Không đủ vàng, đã sở hữu, đầy máu hoặc nâng cấp tối đa: không bị trừ tiền.

## Chiến đấu và thua

- [ ] Quái còn sống chặn thân; chém chết thì hết chặn, chỉ thưởng một lần.
- [ ] Bị quái đánh: mất 1 tim, lùi theo chiều phù hợp và nảy nhẹ; hết choáng điều khiển lại được.
- [ ] Sau khi bị đánh, mở shop/pause rồi tiếp tục: không kẹt điều khiển hoặc mất hiệu ứng miễn thương ngay trong pause.
- [ ] Đứng trong bẫy đủ lâu: tiếp tục mất tim theo nhịp miễn sát thương; không đứng an toàn mãi trong gai.
- [ ] Rơi xuống vực: mất 1 tim, về checkpoint an toàn; camera vẫn theo mèo.
- [ ] Hết tim: mất 1 mạng và hồi đầy tim. Lần hết mạng thứ 3 hiện bảng thua.
- [ ] Sau thua, không thể mở shop, tiếp tục game hoặc nhặt vàng; Enter thử lại, ESC về menu.
- [ ] Boss chỉ gây sát thương trong nhát chém; ra khỏi vùng chém thì né được. Còn nửa máu có đòn liên tiếp.
- [ ] Đánh boss với kiếm sát thương 3 cần 15 lần trúng, không tự tăng lên sát thương 10.

## Câu hỏi

- [ ] Đứng gần từng trạm và nhấn E/F mới mở; mỗi map có đúng 3 trạm.
- [ ] A–D, 1–4, bàn phím số và chuột chọn đúng vị trí đáp án.
- [ ] Câu đúng chỉ thưởng 100 điểm và đánh dấu trạm một lần, dù bấm nhanh.
- [ ] Sai hoặc hết 10 giây chỉ mất 1 tim mỗi lượt trả lời; hiện lời giải rồi đổi câu mới.
- [ ] Hết tim khi đang làm toán: đóng câu hỏi và hồi sinh; hết cả mạng thì hiện bảng thua.
- [ ] Không mở shop/pause chồng bảng toán; NPC không tự đóng ngay khung hình vừa mở.
- [ ] Alt+Tab khi đang làm toán: thời gian câu hỏi không trôi trong lúc mất focus.

## Hoàn thành 3 map

- [ ] Map 1: giải đủ 3 trạm mở rương, không bắt buộc đủ xu; qua Map 2.
- [ ] Map 2: thiếu xu hoặc thiếu trạm thì rương báo đúng; đủ 20 xu và 3 trạm mới qua Map 3.
- [ ] Cả 20 xu của Map 2 và Map 3 đều nhìn thấy, thu được và không bị kẹt trong nền/bẫy.
- [ ] Map 3: thiếu xu/trạm/boss thì chưa mở rương; đủ điều kiện nhận thưởng và bảng thắng.
- [ ] Bảng thắng cuối ghi đúng 3/3 map và kết quả thật; Về menu chính mở MainMenu.
- [ ] Chơi lại Map 3 cập nhật lại tổng hành trình, không cộng chồng kết quả cũ vào cùng hành trình.
- [ ] Lịch sử đúng tên, xu, điểm, thời gian, số sai/hết giờ/mất mạng; bộ lọc và phân trang hoạt động.

## Giao diện và bản nộp

- [ ] Thử 1280×720, 1920×1080 và cửa sổ 4:3: các bảng/nút nằm trong màn hình, chữ Việt không lỗi.
- [ ] Icon shop đủ ở cả 3 map; đóng shop từ Pause vẫn giữ Pause.
- [ ] Âm lượng/nhạc/hiệu ứng lưu lại sau mở game; pause/tiếp tục không làm mất tiếng ngoài ý muốn.
- [ ] Build Windows x64 thành công, mở bản build từ MainMenu và chơi lại ít nhất một lượt.
- [ ] Nộp mã nguồn ZIP và toàn bộ thư mục build theo yêu cầu thầy; bản nén mã nguồn không chứa PlayerPrefs cá nhân hay Library/Temp của Unity.
