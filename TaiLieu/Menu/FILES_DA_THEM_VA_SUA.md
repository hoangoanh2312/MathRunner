# Tệp được thêm và sửa — Main Menu

## File thêm

- `Assets/Scenes/MainMenu.unity` và `.meta` — scene menu, có `MainMenuController`.
- `Assets/Scripts/MainMenuController.cs` và `.meta` — UI thực, năm nút, bảng modal, cài đặt, chỉ số, bàn phím, đóng/mở.
- `Assets/Scripts/MainMenuButtonFeedback.cs` và `.meta` — hover/focus/press.
- `Assets/Scripts/MathRunnerAchievementStore.cs` và `.meta` — thành tích bền vững.
- `Assets/Editor/MathRunnerMainMenuEditor.cs` và `.meta` — dựng scene UI đầy đủ trong Unity Editor và kiểm tra Asset/Scene.
- `Assets/Resources/MathRunnerMenu/` và `.meta` — hình nền bến cảng, Pirate Cat, bảng/nút gỗ, trang trí, icon năm nút, cùng `.meta`.
- `README_MAIN_MENU.md` và `TaiLieuMenu/*` — hướng dẫn, báo cáo, checklist, bố cục tham khảo offline.

## File sửa

- `Assets/Scripts/AudioManager.cs`: mở rộng bật/tắt/âm lượng độc lập, PlayerPrefs, giữ tương thích `ToggleMute()` của HUD.
- `Assets/Scripts/MathRunnerJourneyStats.cs`: gọi lưu thành tích sau khi record một map hoàn thành.
- `Assets/Scripts/HUDController.cs`: thêm nút về menu từ Pause và sửa nhãn chơi lại Map 3 trong Pause.
- `ProjectSettings/EditorBuildSettings.asset`: MainMenu index 0, giữ nguyên Map 1/2/3 theo tên scene.

**Không chỉnh sửa** các scene/logic dựng Map 1/2/3, `PlayerController.cs`, `GameManager.cs`, `QuizTrigger.cs`, `QuizManager.cs`.
