# Thiết kế Map 3 — Tàu Ma Hải Tặc: Kho Báu Huyền Thoại

## 1. Vai trò của Map 3

Map 3 là **bản đồ cuối cùng** của MathRunner. Đây là hồi kết câu chuyện: Pirate Cat vượt qua tàu ma, giải quyết các thử thách học toán và mở rương cuối để tìm thấy Ngọc Tri Thức. Không có Map 4.

Tên scene đề xuất: `Level03_GhostShip.unity`  
Tên hiển thị: `TÀU MA HẢI TẶC`  
Phong cách: 2D side-scrolling platformer, đêm biển, gỗ tàu cũ, vải buồm rách, ánh trăng xanh tím, đuốc/đèn lồng vàng, sương mờ và hiệu ứng ma thuật vừa phải.

## 2. Bố cục màn chơi

Màn nên cuộn ngang từ trái sang phải, có điểm bắt đầu rõ, lối đi đọc được và độ khó tăng dần. Tránh đặt collider trang trí khiến nhân vật đứng trên hình vô hình.

### Khu 1 — Cầu cảng và cửa lên tàu
- Điểm spawn an toàn; một bảng giới thiệu nhiệm vụ ngắn hoặc NPC hướng dẫn nếu prefab NPC hiện có phù hợp.
- Mặt cầu gỗ rộng, vài thùng trang trí không có collider chặn đường, xu đặt theo cung nhảy dễ hiểu.
- Hướng người chơi lên boong tàu; có thể đặt checkpoint đầu màn.

### Khu 2 — Boong tàu ma
- Sàn gỗ chính, đoạn sàn đứt, platform gỗ/đá để nhảy, cột buồm và dây thừng làm trang trí.
- Thùng hoặc chướng ngại vật bố trí tránh được bằng nhảy; không che khuất nhân vật.
- Trạm toán số 1 ở sau một đoạn platform cơ bản.

### Khu 3 — Khoang hàng
- Hạ cao độ hoặc tạo lối đi ở tầng dưới nhưng phải dễ hiểu lối vào/ra.
- Thùng hàng, sàn cao thấp, khoảng trống và bẫy rõ hình; có thể dùng slime hoặc hazard hiện có trước khi tạo loại quái mới.
- Bố trí xu có chủ đích; checkpoint gần khu khó.
- Trạm toán số 2.

### Khu 4 — Phòng thuyền trưởng
- Bối cảnh gỗ tối, bản đồ cũ, đèn lồng, cửa/khóa và rương phụ trang trí.
- Trạm toán số 3 hoặc một thử thách cuối kết hợp toán.
- Khuyến nghị có thuyền trưởng ma làm encounter cuối nếu có thể dùng hệ thống chiến đấu hiện có một cách ổn định. Ưu tiên 1–2 hành vi dễ đọc (báo trước đòn, người chơi né/nhảy qua) hơn là hệ thống boss quá phức tạp.
- Không được bắt người chơi đánh boss vô hạn hoặc khóa tiến trình khi chết/hồi sinh.

### Khu 5 — Khoang kho báu cuối
- Bệ cuối rộng, rương là trọng tâm bố cục, không đặt sát mép đến mức nhân vật dễ rơi.
- Rương chỉ mở khi đã hoàn thành yêu cầu các thử thách/toán và encounter cuối (nếu được triển khai).
- Mở rương bằng animation hiện có nếu phù hợp; thêm FX/âm thanh. Sau hiệu ứng, hiện màn hình chiến thắng.

## 3. Kho báu kết thúc

Nội dung kho báu đã thống nhất ở mức thiết kế:

1. **Vàng và đá quý** — phần thưởng trực quan, có thể là sprite/FX bật lên khi rương mở.
2. **Vương miện Hải Tặc** — tượng trưng cho việc chinh phục hành trình.
3. **Ngọc Tri Thức** — viên ngọc xanh phát sáng là báu vật chính, biểu tượng của kiến thức và việc vượt qua câu hỏi toán.

Nếu chưa có các asset này, cần tạo sprite PNG nền trong suốt hoặc dùng asset tạm có chủ đích; không tuyên bố các asset đã có trong V8. Không lấy ảnh tham khảo trực tuyến làm asset runtime nếu chưa kiểm tra quyền sử dụng và kích thước.

## 4. Trình tự kết thúc

1. Người chơi vào vùng tương tác rương cuối.
2. Xác minh mọi điều kiện đã đạt. Nếu thiếu điều kiện, hiện thông báo rõ ràng thay vì im lặng.
3. Chặn tương tác lặp, dừng input/di chuyển của nhân vật và phát âm thanh mở rương.
4. Chạy animation rương; tạo ánh sáng/particle vàng, vàng và đá quý xuất hiện, Ngọc Tri Thức xanh phát sáng và vương miện hiện ra.
5. Hiện title **“HẢI TẶC HUYỀN THOẠI!”** và thông điệp:
   “Bạn đã tìm thấy Ngọc Tri Thức và chinh phục hành trình MathRunner. Sự nhanh nhẹn, lòng dũng cảm và trí thông minh đã giúp bạn trở thành huyền thoại hải tặc!”
6. Hiển thị thống kê có nguồn dữ liệu thật: điểm, xu, thời gian và số thử thách đã hoàn thành. Không hiển thị giá trị giả hoặc số chia cho 0.
7. Hiện nút **Chơi lại Map 3** và **Menu/Thoát**. Không chuyển scene khác như một Map 4. Nếu dự án chưa có menu scene, phải tạo menu đơn giản hoặc định nghĩa rõ thao tác thoát phù hợp cả Editor lẫn bản build.

## 5. Học toán

- Giữ giao diện trắc nghiệm và phản hồi đúng/sai cùng phong cách Map 1.
- Đề xuất ba trạm tăng dần độ khó; chỉ dùng các phép toán nguyên phù hợp trình độ bài tập đã có trong dự án, không tự đổi sang kiến thức nâng cao khi chưa được yêu cầu.
- Đúng: phản hồi tích cực và ghi nhận tiến độ một lần.
- Sai: phản hồi rõ, gợi ý ngắn và cho thử lại hoặc áp dụng quy tắc HP giống hệ thống hiện có; tránh trừ HP liên tục mỗi frame.
- Trạng thái trạm phải không bị nhân đôi khi OnTriggerStay chạy nhiều lần hoặc sau khi nhân vật hồi sinh.

## 6. Tài nguyên đang có trong source V8

Có thể kiểm tra để tái sử dụng:
- `Assets/Art/Characters/Player/PirateCat_SpriteSheet.png`
- `Assets/Art/Characters/NPC/NPC_SpriteSheet.png`
- `Assets/Art/Platforms/Pirate_Platforms.png`
- `Assets/Art/Props/Gameplay_PropsEffects.png`
- `Assets/Art/Tiles/PirateIsland_TilesProps.png`
- `Assets/Resources/MathRunner/MathSign_1.png`, `MathSign_2.png`, `MathSign_3.png`
- `Assets/Resources/MathRunner/Level02Background.png` (nền vịnh/đảo nhiệt đới; không phải nền tàu ma)
- `Assets/Prefabs/Props/Chest.prefab`, `Coin.prefab`, `Checkpoint.prefab`, các prefab platform/bridge/crate/stone block
- Animation: Chest_Open, Chest_Closed, Coin_Rotate, Torch_Fire, Slime_Idle; audio ở `Assets/Resources/MathRunnerAudio/`

Cần tạo/bổ sung nếu chưa có trong source mới:
- Nền tàu ma/biển đêm và tile/platform tàu ma riêng.
- Sprite hoặc animation thuyền trưởng ma (nếu boss được dùng).
- Sprite phần thưởng vương miện và Ngọc Tri Thức.
- FX ánh sáng/ma thuật/đá quý và giao diện kết thúc phù hợp.

## 7. Quy tắc kỹ thuật và nghiệm thu

- Giữ scale/pixel density nhất quán với Pirate Cat hiện tại.
- Các bề mặt đi được dùng collider đặc đúng bề mặt; xu, checkpoint, NPC, quiz, vùng hazard và rương dùng trigger khi phù hợp; vật trang trí không có collider vô hình.
- Mọi script mới có `.meta`, GUID không trùng; không sửa GUID của asset cũ một cách không cần thiết.
- Dùng scene name hằng số hoặc cấu hình rõ ràng; kiểm tra scene có trong Build Settings trước khi LoadScene.
- Map 1 tiếp tục chuyển tới Map 2. Map 2 phải chuyển tới Map 3. Map 3 kết thúc trong màn hình chiến thắng, không chuyển tới Map 4.
- Chạy checklist trên Unity Editor: compile/Console sạch, vào scene, di chuyển/nhảy, collider, trạm toán, HUD/Pause, checkpoint/death, rương và kết thúc, chơi lại.
- Nếu môi trường không có Unity Editor, báo rõ chỉ kiểm tra tĩnh và cung cấp các bước Play Mode cần người dùng xác nhận.
