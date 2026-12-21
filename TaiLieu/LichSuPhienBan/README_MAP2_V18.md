# MATHRUNNER — MAP 2 V18 (MỨC 2 / TRUNG BÌNH)

## Nguồn dự án
- Bắt đầu từ `MathRunner_DA23TTA_Map2_V17_HoanThien.zip`.
- Unity: 6000.6.1f1.
- Map 1: `Assets/Scenes/Level01_PirateIsland.unity` (giữ scene, prefab nhân vật, tài nguyên và mã dựng Map 1).
- Map 2: `Assets/Scenes/Level02_PirateCave.unity`.
- Build Settings có đủ hai scene, không có Map 3.

## Thay đổi V18
1. Rương Map 2 chỉ mở khi **đủ 8/8 xu VÀ giải 3/3 trạm toán**. Mã `CanOpenTreasure` Map 1 giữ nguyên, thêm `CanOpenMap2Treasure` và hướng dẫn số xu/trạm còn thiếu.
2. Trạm toán Map 2 **bắt buộc nhấn E hoặc F** ngay lần đầu; không còn tự bật khi người chơi đứng gần. Map 1 vẫn giữ tương tác cũ.
3. NPC đầu Map 2 chỉ nói chuyện một lần trong một lượt chơi, chân dung được hiển thị trong hộp thoại, giảm kích thước NPC.
4. Thay mới sprite đồng xu, slime, checkpoint, rương và bẫy pha lê riêng cho Map 2; các trụ toán, biển dấu hỏi, nền hang động và đuốc riêng từ V16 vẫn được giữ.
5. Bố cục ba trụ toán/biển được thu lại để không lấn đường đi; hình trang trí không có collider vật lý.
6. Checkpoint Map 2 đặt điểm hồi sinh cố định, trên mặt sàn an toàn. Tiến độ xu và toán giữ nguyên khi chết/hồi sinh.
7. Tăng độ khó toán trạm 1 Map 2 cho phù hợp mức trung bình (cộng/trừ hai–ba chữ số, tránh trường hợp dễ bất thường).
8. Thêm `.meta` có GUID riêng cho toàn bộ ảnh mới và những PNG mỹ thuật Map 2 trước đây chưa có `.meta`.
9. Thêm hiệu ứng nhấp nháy nhẹ cho vật phẩm và đuốc, không sửa collider.

## Tài nguyên và mã mới
- `Assets/Resources/MathRunnerMap2/Map2_PirateCoin_V18.png`
- `Assets/Resources/MathRunnerMap2/Map2_CaveSlime_V18.png`
- `Assets/Resources/MathRunnerMap2/Map2_CaveCheckpoint_V18.png`
- `Assets/Resources/MathRunnerMap2/Map2_TreasureChest_V18.png`
- `Assets/Resources/MathRunnerMap2/Map2_AmethystSpikes_V18.png`
- `Assets/Scripts/Map2GuideDialogue.cs`
- `Assets/Scripts/Map2CheckpointTrigger.cs`
- `Assets/Scripts/Map2VisualPulse.cs`

**Các file mã cập nhật:** `GameManager.cs`, `QuizTrigger.cs`, `QuizManager.cs`, `Map2FinishChest.cs`, `Level02RuntimeSetup.cs`, `HUDController.cs`. Các nhánh thay đổi dùng cho Map 2 được kiểm soát theo scene.

## Cách mở
1. Giải nén ZIP sang **thư mục mới**, không ghi đè lên V17/V12.
2. Unity Hub → Add → Add project from disk → chọn thư mục `MathRunner_DA23TTA_Map2_V18` chứa `Assets`, `Packages`, `ProjectSettings`.
3. Mở `Assets/Scenes/Level01_PirateIsland.unity` và nhấn Play; giải toán/map rồi mở rương để chuyển Map 2.
4. Cũng có thể mở trực tiếp `Assets/Scenes/Level02_PirateCave.unity` để kiểm tra độc lập.

## Điều khiển
- A/D hoặc ←/→: di chuyển.
- Space, W hoặc ↑: nhảy.
- J/K: tấn công.
- E/F: tương tác trạm toán Map 2.
- Esc: Pause.

## Cần kiểm chứng bằng Unity Play Mode
- Chuyển Map 1 → Map 2, reset xu/toán/HP, HUD/Pause và âm thanh.
- Đi hết 13 bề mặt, xem chân nhân vật có nằm đúng trên hình mặt sàn.
- Bẫy và 3 slime không rơi khỏi bệ, kẻ địch nhận đòn tấn công đúng.
- Hồi sinh sau checkpoint không bị kẹt trong collider, không mất tiến độ xu/toán.
- Rương khóa nếu mới 7/8 xu và 3/3 toán; khóa nếu 8/8 xu và 2/3 toán; chỉ mở với 8/8 + 3/3.
- Màn kết thúc: điểm, thời gian, chơi lại và về Map 1.
- Kiểm tra Console, hình nền, hiệu ứng, sự cân đối NPC/trụ/biển trên nhiều độ phân giải.

**Kết quả kiểm tra hiện tại:** `MAP2_V18_STATIC_TESTS.md` có 91/91 kiểm tra tĩnh đạt. Chưa có Unity Editor trong môi trường xây dựng, do đó **chưa chạy Play Mode** và chưa thể cam kết không còn lỗi hình học/va chạm khi chơi thực tế.

`MAP2_V18_ASSET_PREVIEW.png` là ảnh xem trước các sprite riêng mới, **không phải ảnh chụp Gameplay**.
