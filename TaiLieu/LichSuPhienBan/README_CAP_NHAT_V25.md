# MATHRUNNER V25 — BẢN SỬA LỖI THEO ẢNH NGÀY 21/10/2026

Dự án được kế thừa từ bản V24. Không xóa các tính năng vàng, cửa hàng, dame, nâng cấp chạy/nhảy, thử thách toán và lịch sử.

## Những phần đã sửa trong mã nguồn

1. `Display 1 / No cameras rendering` ở MainMenu: bổ sung **camera thật, đang hoạt động** và AudioListener khi MainMenu không có camera render. Overlay Canvas vẫn hiển thị giao diện như cũ.
2. Map 1: đặt lại vị trí bắt đầu, sprite, transform và hoạt ảnh idle của Mèo Hải Tặc. Chỉ để một NPC Ông Lão. Việc này xử lý các nguyên nhân đã thấy ở mã nguồn, nhưng vẫn cần xác nhận trong Play Mode.
3. Map 3: dựng thêm thân tàu có ô cửa phát sáng dưới các boong, cabin ma ở khu vực cuối, NPC hồn ma được vẽ riêng thay cho NPC Map 2. Giữ các collider boong hiện có để không phá đường nhảy.
4. Thanh máu quái: sửa **pixelsPerUnit** của sprite trắng, bề ngang và độ dày. Đây là nguyên nhân thanh HP ở ảnh lớn hơn bình thường nhiều lần. Quái vẫn có 14/28/56 HP, thuyền trưởng 120 HP.
5. Bắt đầu game: mở hộp `TẠO HỒ SƠ NGƯỜI CHƠI`, nhập tên (tối đa 20 ký tự) rồi nhấn `BẮT ĐẦU CHƠI`. Không cho bỏ qua tên khi vào game từ menu.
6. Lịch sử: lưu tên với từng lần hoàn thành map, có nút `LỌC NGƯỜI CHƠI` chuyển giữa từng tên và tất cả. Tăng giới hạn lịch sử từ 30 lên 120, 4 lần/một trang cho dễ đọc. Lịch sử V24 vẫn giữ nguyên và hiển thị dưới nhãn `Người chơi cũ`.
7. Giao diện: phần đọc hướng dẫn / lịch sử / thành tích có nền tương phản hơn, điều chỉnh cỡ chữ, đồng hồ và nút cửa hàng tránh quá sát nhau. Kết quả các map hiển thị tên người chơi.

## Giới hạn phân loại hồ sơ

LỊCH SỬ hoàn thành map được phân loại **theo tên người chơi**. Các chỉ số tổng thành tích, vàng và nâng cấp vẫn giữ chung trên máy theo cơ chế V24 để tránh mất dữ liệu tích lũy trước đây. Tên được dùng để gắn từng lượt chơi chứ chưa tạo hệ thống tài khoản hoặc ví riêng từng người.

## Hướng dẫn mở đúng bản mới

- Đóng Unity nếu đang mở bản V24.
- Giải nén `MathRunner_V25.zip` vào **thư mục mới**, không ghi đè lẫn lộn vào bản V24.
- Unity Hub > `Add project from disk` > chọn thư mục `MathRunnerMenuFixed`.
- Mở `Assets/Scenes/MainMenu.unity`, chọn Play.
- Bấm `BẮT ĐẦU`, nhập ví dụ `Phát`, hoàn thành một map. Vào `THÀNH TÍCH > XEM LỊCH SỬ` và chọn bộ lọc `Phát`.
- Mở lại menu, bấm BẮT ĐẦU, nhập `Oanh`, hoàn thành map, quay lại LỊCH SỬ để lọc `Oanh` hoặc `TẤT CẢ`.
- Chuyển tới Map 3 trong luồng game, quan sát boong tàu, thân tàu, cabin cuối, NPC và thanh máu quái nhỏ nằm trên đầu.

## Checklist xác nhận Play Mode trên Unity 6.6

- [ ] Menu không còn `Display 1 / No cameras rendering`.
- [ ] Cảnh MainMenu không còn thông báo `There are no audio listeners`.
- [ ] Từ menu phải nhập tên trước khi vào Map 1.
- [ ] Mèo Hải Tặc xuất hiện đúng lúc mới vào, không bị mất sprite/lật sai khi chạy/chém.
- [ ] Map 1 chỉ có một Ông Lão đứng trên sàn và không có NPC treo giữa không trung.
- [ ] Map 3 nhìn khác Map 2 với thân tàu, ô cửa, cabin ma và người hướng dẫn riêng.
- [ ] Thanh HP nhỏ ngay trên quái thay vì một dải lớn che màn hình.
- [ ] Chém quái: trừ đúng HP, quái mạnh dần; thuyền trưởng cần nhiều lần chém.
- [ ] Mua chạy nhanh/nhảy cao bằng vàng, thuộc tính thay đổi khi điều khiển.
- [ ] Hoàn thành map với hai tên khác nhau; xem/tìm lịch sử theo tên.
- [ ] Hướng dẫn, thành tích, lịch sử, cửa hàng và HUD không bị cắt/chồng ở Game view 16:9.

## Mức độ kiểm thử

19/19 kiểm tra **tĩnh** đạt (cấu trúc tệp, ngoặc C#, GUID, tham chiếu sprite và dấu hiệu triển khai tính năng). CHƯA chạy Unity Editor Play Mode trong môi trường đóng gói. Đây không phải xác nhận mọi chức năng đã vượt qua kiểm thử tương tác thực tế.
