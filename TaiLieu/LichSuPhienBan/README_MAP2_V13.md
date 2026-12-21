# MathRunner_DA23TTA — Map 2: Hang Động Hải Tặc (V13)

## Trạng thái và lưu ý quan trọng
Bản V13 là **source gameplay Map 2 đã được tích hợp và vượt kiểm tra tĩnh**, KHÔNG phải bản đã được chứng nhận qua Unity Play Mode. Môi trường đóng gói không cài Unity Editor nên không thể xác nhận chuyển động, collider, lỗi Console, hoặc Build thực tế. Vui lòng chạy checklist phía dưới trước khi chốt nộp.

Nguồn Map 1 là **V12 đã được người dùng xác nhận ổn**. Tài liệu bàn giao và gói ảnh V8 được sử dụng làm tham chiếu (không ghi đè scene Map 1 bằng V8).

## Mở dự án
1. Giải nén ZIP trong thư mục riêng, **không trộn với V12**.
2. Trong Unity Hub chọn Add project from disk → thư mục `MathRunner_DA23TTA_Map2_V13` có `Assets`, `Packages`, `ProjectSettings`.
3. Dùng Unity 6.6 (6000.6.1f1) tương ứng project; chờ import.
4. Mở `Assets/Scenes/Level01_PirateIsland.unity`, giải ba trạm toán rồi mở rương để vào Map 2.
5. Hoặc mở trực tiếp `Assets/Scenes/Level02_PirateCave.unity`, bấm **Play**, Enter/Space trên màn hướng dẫn.
6. **Lưu ý:** Map 2 dùng runtime builder. Scene Hierarchy ngoài Play có camera và light; khi vào Play sẽ tạo `Level02_RuntimeWorld` chứa platform, player, trạm toán, checkpoint và rương. Đây là chủ ý kiến trúc, không phải thiếu asset.

## Nội dung Map 2 được xây dựng trong mã
- Nền hang động riêng (`PirateCaveBackground.png`), KHÔNG dùng nền vịnh nhiệt đới.
- 13 bề mặt có collider riêng, gồm nền đá, bệ gỗ, cầu gãy, khối đá nhảy.
- Mặt sàn hình và collider cùng cạnh trên, đồ trang trí không có collider rắn.
- Pirate Cat từ prefab animation gốc, di chuyển A/D, mũi tên; nhảy Space/W/Up; đánh J/K.
- 8 xu, 3 slime, 2 bẫy gai, 1 checkpoint giữa màn.
- 3 trạm toán dùng pha lê + **hai bảng dấu hỏi** mỗi trạm, câu hỏi Map 2 khó hơn Map 1.
- Rương cuối sau 3 trạm toán: màn kết quả, nút **Chơi lại Map 2** hoặc **Về Map 1**. Không tạo Map 3.
- HUD, HP, âm thanh, Start, Pause, Resume, Restart, quiz, respawn dùng lại từ hệ thống gốc.
- Map 1 scene và script Level01RuntimeSetup giữ nguyên byte-for-byte; các script dùng chung bổ sung nhánh Map 2.

## Checklist Play Mode bắt buộc (chưa được thực hiện trong môi trường này)
- [ ] Test vào Map 2 qua rương Map 1; kiểm tra Start/HUD/Timer/HP=3/Coins=0/8/Math=0/3.
- [ ] Mở trực tiếp scene Map 2; Player di chuyển và nhảy bình thường.
- [ ] Đi hết 13 bệ, đặc biệt cầu gãy x khoảng 32–38 và các bệ nhảy x 70–76, không có khoảng cách nhảy bất khả thi.
- [ ] Chân nhân vật đứng trùng mặt sàn đá/gỗ, không có collider trang trí vô hình. Console có `[Map2 Geometry] 13 visible floors aligned...`.
- [ ] Nhặt đủ 8 xu; kiểm tra HUD và điểm.
- [ ] Thử đánh slime bằng J/K, chạm slime và gai; xác nhận trừ HP và bất tử ngắn hạn.
- [ ] Chết/rơi trước checkpoint → về spawn; kích checkpoint giữa màn → rơi/chết → về checkpoint mà không kẹt trong mặt đất.
- [ ] Giải đúng/sai 3 câu; không cộng lặp, thử sai mất tim, thời gian Pause đúng.
- [ ] Thử rương khi chưa đủ 3 toán → bị khóa; giải đủ → rương mở, hiện màn chiến thắng có 2 nút.
- [ ] Restart Map 2 reset HP, xu, toán, checkpoint, timer, slime, rương; quay Map 1 và chơi lại không lỗi.
- [ ] Console không có lỗi exception/NullReference/asset missing, Build Settings có 2 scene và thực hiện build/test Windows nếu cần.

## File thay đổi chính so với V12
**Tạo mới**: `Assets/Scripts/Level02RuntimeSetup.cs`, `Assets/Scripts/Map2FinishChest.cs` (kèm `.meta`); các prefab ảnh runtime và nền/tile gai trong `Assets/Resources/MathRunnerMap2/`.

**Chỉnh sửa script dùng chung, có nhánh bảo vệ Map 1**: `MathRunnerBootstrap.cs` (sceneLoaded), `GameManager.cs` (kết thúc Map 2), `HUDController.cs` (màn khởi động và kết quả riêng, nhãn Pause), `PlayerHealth.cs` (thứ tự khởi tạo runtime), `QuizManager.cs` (câu hỏi khó hơn chỉ trong Map 2).

**Không chỉnh sửa**: `Assets/Scenes/Level01_PirateIsland.unity`, `.meta` của scene, `Assets/Scripts/Level01RuntimeSetup.cs`, các controller/clip gốc, GUID cũ, và Build Settings vốn đã có 2 scene.

## Tự kiểm tra mã tĩnh
Chạy `python validate_map2_static.py` (cần Pillow); đây **không phải** bài kiểm thử Play Mode trong Unity.
