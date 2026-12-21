# KIỂM TRA MAP 2 V15 — sửa nền không hiển thị

**Đối chiếu tĩnh:** 28/28 đạt.

- PASS — Scene Map 2 có Global Light 2D
- PASS — Có dữ liệu sorting layers đèn
- PASS — Đèn chiếu đúng 8 lớp
- PASS — Lớp ánh sáng 1001
- PASS — Lớp ánh sáng 1002
- PASS — Nền lấy tài nguyên đúng
- PASS — Shader URP 2D unlit
- PASS — Shader dự phòng
- PASS — Material cho background
- PASS — Material cho mặt sàn
- PASS — Nền layer Background
- PASS — Sàn layer Ground
- PASS — Collider sàn thực
- PASS — Sàn tiled
- PASS — Có asset nền cave
- PASS — Nền importer sprite
- PASS — Có đủ 13 bệ
- PASS — Số lượng xu 8
- PASS — 3 slime V14
- PASS — Không đổi Assets/Scenes/Level01_PirateIsland.unity
- PASS — Không đổi Assets/Scripts/Level01RuntimeSetup.cs
- PASS — Không đổi Assets/Scripts/PlayerController.cs
- PASS — Không đổi Assets/Scripts/GameManager.cs
- PASS — Không đổi Assets/Scripts/QuizManager.cs
- PASS — Không đổi Assets/Scripts/HUDController.cs
- PASS — Không đổi Assets/Scripts/MathRunnerBootstrap.cs
- PASS — Không đổi ProjectSettings/EditorBuildSettings.asset
- PASS — Chỉ thay đổi 2 file thực thi

**Chỉ hai file source/scene thay đổi so với V14:**
- `Assets/Scenes/Level02_PirateCave.unity`
- `Assets/Scripts/Level02RuntimeSetup.cs`

**Play Mode:** Chưa kiểm thử; cần xác nhận nền/sàn hiện ra trong Unity và collider nhìn thấy được.
