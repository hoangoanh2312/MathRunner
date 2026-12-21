# MATH RUNNER – CẬP NHẬT CAMERA, NHÂN VẬT, MAP 3 VÀ NÂNG CẤP (21/10/2026)

## Mở dự án

1. Giải nén ZIP rồi mở **thư mục `MathRunnerMenuFixed`** bằng Unity Hub.
2. Bản gốc khai báo Editor **Unity 6000.6.1f1**. Khi dùng bản khác, Unity có thể cần chuyển đổi project.
3. Mở `Assets/Scenes/Level01_PirateIsland.unity` rồi nhấn Play. Game chuyển Map 1 → 2 → 3.
4. Để kiểm tra Map 3 trực tiếp, mở `Assets/Scenes/Level03_GhostShip.unity` và nhấn Play.
5. Trong menu Editor: **Tools → MathRunner → Audit Final Map 3** để kiểm tra scene và tài nguyên đã import. Chức năng này không thay thế kiểm tra Play Mode.

**Lưu ý:** Chữ `Display 1` trên thanh Game View là bộ chọn màn hình của Unity Editor, không phải lỗi của nhân vật hay camera. Có thể chọn tỷ lệ 16:9 trong Game View để xem bố cục ổn định.

## Thay đổi

- **Camera:** bám ngang mượt, về đúng vị trí khi bắt đầu màn hoặc hồi sinh; Map 3 thêm bám dọc giới hạn, giảm mất nhân vật khỏi khung. Map 1/Map 2 giữ chiều cao camera cố định.
- **Nhân vật:** bật SpriteRenderer, chuyển sprite Map 2/3 sang vật liệu Unlit để không phụ thuộc hệ thống đèn; thêm dự trữ lệnh nhảy 0,13 giây và coyote time 0,11 giây để không bỏ qua nhảy ở mép sàn, đặt lại trọng lực sau hồi sinh.
- **Map 3 – Tàu ma:** thêm 5 ảnh tự tạo (lan can tàu, đèn ma, cờ hải tặc, sương biển, bánh lái), nhiều cụm trang trí có chuyển động nhẹ, sương trăng, cùng hệ thống thanh HP cho quái và boss. Tất cả vật trang trí mới không có Collider. Giữ 15 sàn va chạm, 8 xu, 3 trạm toán, checkpoint, boss và rương cuối.
- **Quái Map 3:** máu lần lượt **14 → 28 → 56 HP**, tuần tra nhanh dần. Thuyền Trưởng Ma **120 HP**, có thanh máu nổi và di chuyển nhanh hơn. Các map trước giữ logic combat cũ.
- **Cửa hàng B:** có thêm **Giày Gió** (60/120/180 vàng, tối đa cấp 3, +1,1 tốc độ/cấp) và **Ủng Lò Xo** (70/140/210 vàng, tối đa cấp 3, +1,45 lực nhảy/cấp). Nâng cấp tồn tại qua các map và lượt chơi theo PlayerPrefs.
- **Phần thưởng toán:** mỗi trạm giải đúng sẽ cộng 1 cấp tăng cơ động tạm thời trong map (+0,6 tốc độ, +0,35 lực nhảy), tối đa 3; giữ SPACE/W/↑ khi đang rơi nhẹ để lướt xa hơn. Phần thưởng được reset khi vào màn khác.
- **Vàng và lịch sử:** nhặt mỗi xu nhận **+12 vàng**, đồng thời giữ phần thưởng đánh quái và kho báu; lịch sử có thêm cấp chạy/nhảy, cấp sức mạnh toán khi hoàn thành map.

## Điều khiển

| Phím | Tác dụng |
|---|---|
| A/D hoặc ←/→ | Di chuyển |
| SPACE / W / ↑ | Nhảy; giữ khi rơi sau khi giải toán để lướt |
| J/K | Chém kiếm |
| E/F | Tương tác trạm toán, rương |
| B | Cửa hàng |
| ESC | Tạm dừng / đóng cửa hàng |

## Danh sách kiểm tra trong Unity Play Mode

- [ ] Map 1, 2 và 3 đều bắt đầu game, nhân vật xuất hiện nguyên vẹn, có thể chạy A/D và nhảy SPACE.
- [ ] Camera không giật khi spawn và hồi sinh; camera Map 3 bám dọc trong giới hạn.
- [ ] Nhân vật đứng trên sàn thật, không đứng được trên đèn/cờ/lan can/sương của Map 3.
- [ ] Có thể nhặt đủ 8 xu ở Map 3; lượng vàng tăng 12 khi nhặt mỗi xu.
- [ ] Nhấn B, mua 1 cấp chạy, kiểm tra tăng tốc độ; mua 1 cấp nhảy, kiểm tra nhảy cao; đóng và mở lại shop không trừ vàng hai lần.
- [ ] Giải đúng trạm toán bằng E và câu A/B/C/D, kiểm tra thông báo tăng cơ động; khi rơi giữ SPACE để lướt.
- [ ] Chém quái 1/2/3, các thanh HP giảm, quái sau có máu nhiều hơn; boss có 120 HP, đòi nhiều cú chém.
- [ ] Hoàn thành Map 3: yêu cầu đủ toán/xu/boss, mở rương bằng E; lưu lịch sử và vàng chính xác.
- [ ] Thoát Unity, mở lại project: cấp chạy/nhảy, vàng và lịch sử vẫn còn.
- [ ] Kiểm tra Console đỏ: không có exception, không có thiếu sprite.

## Kiểm tra thực hiện khi đóng gói

Đã kiểm tra tĩnh tệp dự án, các tham chiếu tài nguyên, tệp `.meta`, cấu trúc script và tính toàn vẹn ZIP. **Chưa chạy Unity Editor hoặc Play Mode** trong môi trường đóng gói này nên chưa thể xác nhận hoạt ảnh/camera/collider trực quan trên máy người dùng. Danh sách trên cần thực hiện trước khi nộp.
