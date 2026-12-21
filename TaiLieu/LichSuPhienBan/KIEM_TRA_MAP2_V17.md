# KIỂM TRA MAP 2 V17

## Mục tiêu chốt V17
- Giữ nguyên Map 1.
- Map 2 có gameplay đi cảnh ngang thật sự.
- Có background hang động riêng.
- Có sàn đá, platform gỗ, checkpoint, slime, bẫy, 3 trạm toán, rương cuối.
- Các món đã thay mới riêng cho Map 2: NPC, đuốc/lửa, trụ toán, bảng dấu hỏi, biển thử thách, background, art platform.
- Rương cuối mở khi hoàn thành 3 trạm toán.
- Không chuyển sang Map 3 ảo.

## Kiểm tra mã tĩnh đã rà
1. `ProjectSettings/EditorBuildSettings.asset`
   - Có `Assets/Scenes/Level01_PirateIsland.unity`
   - Có `Assets/Scenes/Level02_PirateCave.unity`
2. `Assets/Scripts/MathRunnerBootstrap.cs`
   - Scene `Level02_PirateCave` tự tạo `GameManager`, `HUDController`, `QuizManager`, `Level02RuntimeSetup`.
3. `Assets/Scripts/Level02RuntimeSetup.cs`
   - Dựng toàn bộ route gameplay của Map 2 ở runtime.
   - Dùng asset riêng của `Resources/MathRunnerMap2` cho art Map 2.
   - Có coin, slime, trap, checkpoint, 3 math stations, final chest.
4. `Assets/Scripts/Map2FinishChest.cs`
   - Chỉ complete Map 2, không load Map 3.
5. `Assets/Scripts/QuizManager.cs`
   - Có bộ câu hỏi riêng cho Map 2 mức 2 (trung bình).
6. `Assets/Scripts/Level02Entry.cs`
   - Đã sửa để fallback đúng background hang động Map 2.
7. `Assets/Scripts/HUDController.cs`
   - Màn hình thắng Map 2 đã làm sạch nút cũ trước khi tạo lại.

## Lưu ý kiểm thử thực tế trong Unity Play Mode
V17 này đã được hoàn thiện theo kiểm tra mã nguồn và cấu trúc scene/runtime.
Tuy nhiên các mục sau vẫn cần bạn mở Unity và Play Mode để xác nhận cuối cùng:
- khoảng nhảy có vừa tay chưa
- collider platform có khớp hình ảnh ở tất cả đoạn
- slime tuần tra có rơi khỏi platform hay không
- bẫy có chạm đúng vùng cần gây mất máu
- background hiển thị đúng trong Game view
- rương cuối màn mở đúng sau khi giải 3 trạm toán

## File chính thay đổi ở V17
- `Assets/Scripts/Level02Entry.cs`
- `Assets/Scripts/HUDController.cs`
- kế thừa toàn bộ thay đổi mỹ thuật từ V16
