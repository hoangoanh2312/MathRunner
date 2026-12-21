# MathRunner V36 — bản sửa logic và hoàn thiện luồng chơi

## Mở dự án

1. Giải nén vào **thư mục mới**, không chép đè lẫn với V35.
2. Unity Hub → Add → chọn thư mục `MathRunner_V36` có `Assets`, `Packages`, `ProjectSettings`.
3. Phiên bản dự án ghi trong `ProjectSettings/ProjectVersion.txt`: **6000.6.1f1**. Để Unity tải đủ package khi mở lần đầu.
4. Mở `Assets/Scenes/MainMenu.unity`, chờ hết biên dịch và kiểm tra Console, rồi nhấn Play.
5. Chọn Chơi, nhập tên hồ sơ. Đây là hồ sơ cục bộ theo tên, không phải tài khoản trực tuyến có mật khẩu.

## Luật chơi đã thống nhất

| Nội dung | Quy tắc V36 |
|---|---|
| Di chuyển / nhảy | ←/→ hoặc A/D; SPACE/W/↑ để nhảy |
| Tấn công / tương tác | J/K để chém; E/F để tương tác; B mở shop; ESC tạm dừng |
| Câu hỏi | 10 giây, 4 đáp án duy nhất; A–D, 1–4 hoặc chuột |
| Sai hoặc hết giờ | Mất 1 tim; đọc lời giải, sau đó làm câu mới; không thể dò lần lượt 4 đáp án của cùng câu |
| Tim và mạng | Mỗi map bắt đầu với 3 mạng; mỗi mạng có 3 tim, hoặc 4 nếu có giáp |
| Rơi xuống vực | Mất 1 tim và quay về checkpoint; hết tim mất 1 mạng |
| Hết tim | Còn mạng: hồi đầy tim ở checkpoint. Hết cả 3 mạng: bảng thua, thử lại hoặc về menu |
| Map 1 | Giải 3 trạm để mở rương; thu xu là tùy chọn |
| Map 2 | Thu đủ 20 xu và giải 3 trạm |
| Map 3 | Thu đủ 20 xu, giải 3 trạm và hạ boss |
| Vàng | Mỗi xu +12; quái thường +20; boss +100; rương cuối +250 |
| Kiếm | Giá 80 vàng, tăng sát thương từ 1 lên 3. Chém trúng không tự tăng sát thương vĩnh viễn |
| Giáp / bình máu | Giáp giá 100, thêm 1 tim tối đa; bình giá 30, hồi ngay 1 tim; đầy tim không mất tiền |
| Chạy / nhảy | Tối đa cấp 3; giá chạy 60/120/180, nhảy 70/140/210 vàng |
| Lưu hồ sơ | Hoàn thành map mới chốt vàng, đồ và thống kê chiến đấu của lượt đó |
| Bỏ lượt / chơi lại / hết mạng | Hoàn tác về ví và đồ ở đầu map; các map đã hoàn thành vẫn giữ |
| Tắt ứng dụng giữa map | Lần mở tiếp theo khôi phục ví và đồ đã chốt trước lượt đang dở |
| Checkpoint | Chỉ là vị trí hồi sinh trong map đang chơi; không phải chức năng lưu để tiếp tục sau khi thoát |
| Thời gian | Tính cả giải toán và đọc lời giải; không tính bảng bắt đầu, NPC, shop, pause hay lúc ứng dụng mất focus |

Người chơi có thể chơi lại và **hoàn thành** map để nhận thưởng lần nữa. Không thể chỉ nhặt vàng rồi bấm restart để giữ vàng của lượt dở.

## Những điểm đã sửa

- Tách choáng chiến đấu khỏi khóa điều khiển của UI, giữ lực đẩy ngang khi bị đánh.
- Bẫy kiểm tra cả lúc đứng trong vùng; miễn sát thương dùng thời gian game nên không bị tiêu hao trong pause/shop.
- Hết mạng có trạng thái thua thực sự; không thể đóng pause để tiếp tục sau thua/thắng.
- Thêm khôi phục ví/đồ của lượt chưa hoàn thành, bao gồm kiếm, giáp, cấp chạy/nhảy và thống kê chém/hạ quái.
- Đáp án sai có lời giải tính theo chính biểu thức đã sinh; câu mới được tạo sau thời gian đọc.
- Chặn nhấn nhanh, đáp án quá hạn và mở shop/pause chồng bảng toán, NPC, mở rương hoặc kết quả.
- Đóng shop mở từ Pause vẫn trở về Pause. Bỏ lượt hoặc restart có xác nhận mất tiến độ lượt hiện tại.
- Hướng dẫn NPC, bảng đầu map và mục tiêu HUD khớp điều kiện thật (20 xu ở Map 2/3).
- Cân quái Map 3 thành 3/6/9 HP, boss 45 HP theo sát thương 1/3 mới; nhát chém boss vẫn có báo đòn và thời gian né.
- Checkpoint Map 1 tìm mặt sàn để lưu vị trí an toàn, không lấy độ cao nhân vật đang nhảy.
- Thời gian hoàn thành tính cả câu hỏi, có thống kê sai/hết giờ/mất mạng trong lịch sử.
- Lọc lịch sử theo cùng chuẩn tên Unicode như ví và đồ; lịch sử hiển thị 2 lượt/trang để đủ chỗ.
- Menu cuối có lựa chọn **Về menu chính**, không dẫn nhầm về Map 1.
- UI dùng chế độ co giãn để giữ toàn bộ khung thiết kế trong các tỷ lệ cửa sổ khác nhau.
- Nếu thiếu scene chuyển tiếp, hiện lựa chọn về menu, không để nhân vật kẹt điều khiển.

Hồ sơ V35 vẫn dùng cùng khóa lưu, không chủ động xóa vàng/đồ đã có. Quy tắc chốt phần thưởng theo map áp dụng cho các lượt chơi V36.

## Kiểm tra và xuất bản trên Unity

Khi **dừng Play Mode**, chạy menu:

`MathRunner → V36 → Run Edit Mode Checks`

Bộ kiểm tra gọi code thật: 1.800 câu hỏi (đủ 3 map × 3 trạm), đối chiếu phép tính và lời giải bằng bộ phân tích độc lập; giao dịch, khôi phục lượt dở, tách hồ sơ; mạng/thua; bố trí xu và tuyến nhảy Map 2/3; tài nguyên bắt buộc và 4 scene trong Build Settings. Hồ sơ kiểm tra được xóa, tên đang dùng được trả lại. Cần chạy mục này trên Unity, không suy ra kết quả từ báo cáo kiểm tra tĩnh.

Trong Play Mode có mục `MathRunner → V36 → Check Current Play Mode State` để đối chiếu trạng thái map hiện tại.

Sau khi kiểm tra thực tế theo `01_CHECKLIST_TRUOC_KHI_NOP.md`, dùng:

`MathRunner → V36 → Build Windows x64`

Cần cài Windows Build Support trong Unity Hub. Nếu build thành công, kết quả nằm tại `Builds/Windows`. **Nộp cả thư mục này**, gồm `.exe`, thư mục dữ liệu và các thư viện đi kèm; không chỉ nộp riêng `.exe`.

## Mức kiểm chứng của gói bàn giao

Môi trường sửa mã không có Unity Editor: đã kiểm tra cú pháp C#, sự toàn vẹn tài nguyên, liên kết scene và hình học tuyến nhảy từ dữ liệu. **Chưa biên dịch bằng Unity, chưa chạy Play Mode, chưa tạo bản Windows và chưa đánh dấu các bước chơi thử là đạt.** Kết quả chính xác nằm trong `VALIDATION_V36.json`. Checklist và bộ kiểm tra Editor được kèm để thực hiện phần còn lại trên máy chạy Unity.

Tài liệu cũ được giữ trong `TaiLieu/LichSuPhienBan`, không dùng thay cho luật V36.
