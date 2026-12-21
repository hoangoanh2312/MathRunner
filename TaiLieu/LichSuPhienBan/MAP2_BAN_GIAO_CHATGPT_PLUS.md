# BÀN GIAO CHATGPT PLUS MỚI — MATHRUNNER_DA23TTA / TRIỂN KHAI MAP 2

## 1. Nguồn sự thật và phiên bản
- Dự án: `MathRunner_DA23TTA`, Unity `6000.6.1f1`.
- Bản mới nhất để tiếp quản: `MathRunner_DA23TTA_Map1_HoanThien_V8.zip` (người dùng cần tải lên cuộc chat mới).
- Gói ảnh tham khảo riêng: `MathRunner_Map2_Assets_And_Handoff_V8.zip`.
- Tài liệu này là brief triển khai; không thay thế source Unity. Luôn kiểm tra file thật trong ZIP trước khi sửa.
- Giữ project trong cấu trúc hiện có; không đổi tên scene Map 1, không xóa/đổi GUID `.meta` vô cớ, không phá gameplay Map 1.

## 2. Trạng thái thật hiện tại — ĐỌC KỸ
Map 1: `Assets/Scenes/Level01_PirateIsland.unity`.
Map 2: `Assets/Scenes/Level02_PirateCave.unity`.
Build Settings trong V8 đã có cả hai scene theo đúng tên.

**Map 2 CHƯA PHẢI MỘT LEVEL CÓ THỂ CHƠI.** Kiểm tra scene hiện tại chỉ thấy `Main Camera` và `Global Light 2D`. `MathRunnerBootstrap.cs` tạo `Level02EntrySystem` khi vào scene; `Level02Entry.cs` dựng hình nền và panel chữ “MAP 2 ĐÃ MỞ KHÓA / HANG ĐỘNG HẢI TẶC”. Không có Player, platform/floor collider, coin, enemy, hazard, checkpoint, HUD hoặc gameplay Map 2. Chưa được gọi đây là Map 2 hoàn chỉnh.

`Assets/Resources/MathRunner/Level02Background.png` (1672x941) hiện là cảnh vịnh/đảo nhiệt đới có cầu cảng và xác tàu — **không phải hang động**. Hãy xem đây là nền tạm hoặc thay bằng art hang động phù hợp. Không dùng ảnh tham khảo tổng thể đảo làm nền hang động mà không cân nhắc.

## 3. Hướng thiết kế Map 2 đề xuất
Tên: **Hang Động Hải Tặc (Pirate Cave)**.
Mục tiêu: level platformer đi cảnh ngang tiếp nối trực tiếp sau khi người chơi giải đủ 3 thử thách và mở rương cuối Map 1.

Bố cục gameplay nên đọc được từ trái sang phải:
1. **Cửa hang / điểm spawn:** Player xuất hiện trên sàn đá an toàn, có biển/cổng hang và đuốc làm điểm định hướng.
2. **Khu tập nhảy:** các bệ đá và khối gạch nổi xếp bậc, có khoảng trống nhảy rõ ràng; cho người chơi học nhịp nhảy.
3. **Cầu gỗ gãy + khối gạch nhảy:** tận dụng bridge/platform asset hiện có; tạo đường nhảy khác độ cao, không đặt collider lệch hình. Đây là điểm nhấn của Map 2.
4. **Khu nguy hiểm:** gai/bẫy và slime tuần tra; đặt xu theo đường nhảy hợp lý. Dùng tấn công J/K để đánh slime nếu cơ chế hiện hữu hoạt động.
5. **Checkpoint giữa màn:** vị trí dễ nhận biết trước đoạn khó; khi chết/rơi phải respawn ở checkpoint, không đặt nhân vật bên trong collider.
6. **Khu thử thách toán:** đề xuất 3 trạm/câu hỏi mức khó nhỉnh hơn Map 1. Có thể tái dùng Quiz/HUD nhưng phải kiểm tra reset trạng thái theo scene và tránh giữ điểm giải toán của Map 1 nếu không chủ đích.
7. **Kho báu cuối hang:** rương cuối, hiệu ứng/đèn pha lê. Khi hoàn thành điều kiện, hiện panel chiến thắng Map 2 và cho chơi lại Map 2 hoặc quay về màn phù hợp. Không tự tạo đường sang Map 3 vì chưa có scene Map 3.

Đây là đề xuất thiết kế cho phần chưa làm, không phải mô tả tính năng đã có.

## 4. Gameplay và điều khiển cần giữ
Kiểm tra source thật trước khi tái sử dụng, không viết lại bừa:
- Di chuyển: A/D hoặc phím mũi tên trái/phải.
- Nhảy: Space, W hoặc mũi tên lên.
- Tấn công: J/K.
- Giữ chuyển động, animation, HP/respawn, xu, slime, bẫy, checkpoint, âm thanh, camera follow và pause/HUD nếu phù hợp.
- V8 dùng `PlayerController` với `moveSpeed` mặc định được cấu hình ở Map 1 là 6, `jumpForce` 10 và gravityScale 3. Khi bố trí bệ, cần thử thực tế trong Play Mode; làm khoảng nhảy thân thiện, tăng độ khó từ từ.
- Collider sàn phải bám mặt trên của sprite/platform, collider trang trí phải tắt; không để nhân vật đứng trên hộp/biển/đuốc vô hình.
- Không phá hoặc thay đổi Map 1 trong lúc triển khai Map 2.

## 5. Ảnh/tài nguyên đã xuất kèm gói tham khảo
- `01_Level02Background.png`: nền vịnh nhiệt đới đang dùng; chưa đúng chủ đề hang động.
- `02_PirateIsland_ReferenceMap.png`: bản tham khảo toàn đảo.
- `03_Pirate_Platforms.png`: cầu dây, bệ gỗ, bệ cỏ, tường đá, thùng/khối.
- `04_Gameplay_PropsEffects.png`: coin, chìa khóa, rương, đuốc, tinh thể, slime, gai và hiệu ứng.
- `05_PirateCat_SpriteSheet.png`: nhân vật chính.
- `06_NPC_SpriteSheet.png`: NPC.
- `07_PirateIsland_TilesProps.png`: tile/props đảo nhiệt đới, cầu cảng, cây, nhà, đền, lâu đài.
- `08..10_MathSign_*.png`, `11_MathBeacon.png`: biển toán và đèn hiệu.
- `12_DizzyStar.png`: hiệu ứng sao choáng.
- `previews/Map2_Asset_Contact_Sheet.png`: bảng tổng hợp để xem nhanh.

**Tài nguyên còn thiếu cho chủ đề hang động:** nền hang tối, tile đá hang động, trần hang/măng đá, vùng nước hoặc dung nham nếu thiết kế cần, props kho báu/hầm mỏ và boss/đối thủ lớn nếu được duyệt. Không giả vờ rằng các ảnh này đã có. Trước tiên hãy dùng đúng asset có sẵn để dựng prototype, sau đó đề xuất/tạo bổ sung art cần thiết.

## 6. Cách triển khai an toàn theo từng giai đoạn
### Giai đoạn A — Khảo sát trước khi sửa
1. Đọc `README_HOAN_THANH.md`, `HUONG_DAN_MAP1_V8.md`, `KIEM_TRA_V8.md`.
2. Đọc `Level02Entry.cs`, `MathRunnerBootstrap.cs`, `PlayerController.cs`, `GameManager.cs`, `HUDController.cs`, `QuizManager.cs`, `FinishChest.cs`, `Checkpoint.cs`, `EnemySlime.cs`, `Hazard.cs`, `CameraFollow.cs`.
3. Liệt kê chính xác các script cần tái sử dụng và các script cần viết mới cho Level 2; xác nhận prefab reference/GUID.
4. Báo lại hiện trạng trước khi thay đổi file.

### Giai đoạn B — Dựng playable blockout
1. Tạo `Level02RuntimeSetup.cs` hoặc kiến trúc tương đương để tạo Player, các mặt sàn, camera follow, coin, slime, hazard, checkpoint, HUD/Pause và logic kết thúc.
2. Bố trí platform có collider đúng sprite, khối gạch nhảy có khoảng cách có thể nhảy tới; thử bằng Player thật.
3. Tạo đường chơi liên tục đủ dài với 4–6 phân khu như mô tả; không chỉ dựng một màn hình tiêu đề.
4. Xử lý reset GameManager/Quiz/HUD theo scene, thời gian `Time.timeScale`, âm thanh và respawn.

### Giai đoạn C — Art/visual pass
1. Thay nền nhiệt đới bằng nền hang động phù hợp hoặc giải thích rõ nếu dùng tạm.
2. Dùng đuốc/pha lê/rương/đá/khối gạch để dẫn hướng; không chồng art vào đường chạy.
3. Thống nhất phong cách và sorting layer/order; thêm hiệu ứng/animation ở mức vừa đủ.
4. Chỉ xuất asset mới khi cần, giữ ảnh PNG alpha trong suốt cho sprites; cập nhật `.meta` qua Unity hoặc theo quy trình an toàn.

### Giai đoạn D — Kiểm thử và bàn giao
- Mở `Level02_PirateCave` trực tiếp có khởi tạo đúng; không chỉ chạy nhờ tình cờ đi từ Map 1.
- Play: đi, nhảy, đánh, thu xu, bị thương/rơi, respawn checkpoint, xử lý bẫy/slime.
- Kiểm tra collider: chân nhân vật đứng trên mặt bệ nhìn thấy; không đứng trên decor; không mắc kẹt tại mép.
- HUD, HP, xu, Pause/Resume/Restart hoạt động; timer không bị giữ `Time.timeScale=0` khi đổi scene.
- Nếu có 3 quiz: trả lời đúng/sai, không ghi nhận lặp một trạm, kiểm tra số câu đã giải trong Map 2 reset độc lập.
- Mở rương cuối và hiện kết thúc Map 2; console không có lỗi; Map 1 vẫn chạy nguyên vẹn.
- Xuất ZIP hoàn chỉnh mới; không nói đã test Play Mode nếu chưa thực sự mở Unity và chạy thử.

## 7. Quy tắc làm việc bắt buộc
- Làm từng lát cắt nhỏ, báo file thay đổi và test đã chạy sau mỗi giai đoạn.
- Trước khi sửa, phân biệt rõ điều gì đã tồn tại, điều gì dự kiến làm mới.
- Không xóa project, không sửa `.env` (nếu có), không đổi GUID hàng loạt, không bỏ `.meta`, không commit nếu người dùng chưa yêu cầu.
- Không tuyên bố “hoàn thiện” dựa trên kiểm tra tĩnh. Phải báo riêng kiểm tra tĩnh và Play Mode.
- Nếu xuất ZIP, kiểm tra archive và ghi đường dẫn tải thật.

## 8. Prompt ngắn để bắt đầu phiên mới
“Tôi đã tải lên source `MathRunner_DA23TTA_Map1_HoanThien_V8.zip` và gói ảnh `MathRunner_Map2_Assets_And_Handoff_V8.zip`. Hãy đọc `MAP2_BAN_GIAO_CHATGPT_PLUS.md` trước. Map 1 giữ nguyên. Map 2 hiện chỉ là title card/background, chưa có gameplay. Bắt đầu bằng khảo sát source thật, báo hiện trạng và kế hoạch file-by-file; sau đó triển khai Map 2 Pirate Cave có player, platform/collider chính xác, các khối gạch nhảy, coin, slime/bẫy, checkpoint, HUD/Pause và rương/kết thúc. Không tuyên bố test Play Mode nếu chưa chạy Unity.”
