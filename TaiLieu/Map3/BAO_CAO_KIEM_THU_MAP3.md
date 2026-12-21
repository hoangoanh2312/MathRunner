# Báo cáo kiểm tra kỹ thuật — MathRunner Map 3

**Phương pháp đã thực hiện:** Giải nén/đọc handoff, audit dự án V8, chọn nguồn V23, kiểm tra tĩnh file và mã nguồn C# bằng script Python, đọc Build Settings, kiểm tra PNG bằng Pillow, kiểm tra sơ bộ cấu trúc collider/đường đi bằng dữ liệu tọa độ, so sánh SHA-256 của một số file quan trọng.

**Kết quả kiểm tra tĩnh:** **126/126 PASS**, **0 mục FAIL**.

## Nội dung đã kiểm tra tĩnh

| Nhóm | Kiểm tra | Kết quả |
|---|---|---|
| Scene | Có 3 file scene và `.meta` | PASS |
| Build Settings | 3 scene được đăng ký, không có Map 4 | PASS |
| Tích hợp | Map 1 → Map 2, Map 2 → Map 3, Map 3 kết thúc | PASS (theo mã) |
| Điều kiện rương Map 3 | 8 xu, 3 toán, thuyền trưởng ma | PASS (theo mã) |
| Quiz/HUD | E/F tương tác, A/B/C/D chọn câu trả lời | PASS (theo mã) |
| Kho báu | Đủ bốn sprite phần thưởng và sprite rương mở | PASS (asset) |
| Asset | 15 PNG Map 3 đọc được và có `.meta` | PASS |
| GUID | Không có GUID `.meta` bị lặp | PASS |
| Map 1 | SHA-256 trùng V23 ở scene, builder, sprite Pirate Cat, PlayerController | PASS |
| Map 3 | 15 sàn và 14 khoảng chuyển bệ kiểm tra giới hạn sơ bộ | PASS (hình học tĩnh) |
| C# | Kiểm tra cân bằng dấu ngoặc ở mã dự án | PASS (kiểm tra văn bản) |
| Toàn vẹn ZIP | Đọc toàn bộ từng thành viên file ZIP | PASS (sau đóng gói) |

*PASS (theo mã) có nghĩa là cấu trúc/điều kiện lập trình được xác nhận, **không đồng nghĩa đã chạy/biên dịch trên Unity Editor**.*

## Những kiểm tra KHÔNG THỰC HIỆN

- Không có Unity Editor trong môi trường phát triển này nên **không chạy Unity Play Mode**.
- Chưa kiểm tra biên dịch C# bằng Unity/IL2CPP.
- Chưa quan sát thực tế collider, camera, sàn nhảy và vị trí sprite trong Game View.
- Chưa xác nhận điều khiển J/K chém trúng tất cả quái trong Play Mode.
- Chưa xác nhận Pause/Resume, hồi sinh checkpoint, các câu hỏi và màn chiến thắng bằng thao tác thật.
- Chưa có bản Windows `.exe` vì build cần Unity Editor.

## Rủi ro đang mở

1. **Di sản V23:** Hình mèo cầm đao/hướng chạy có thể vẫn chưa nhất quán. File PlayerController được giữ nguyên để bảo toàn Map 1. Cần video Play Mode trước khi sửa sprite/animation đúng cách.
2. **Map 2:** NPC có thể chưa chạm sàn hoàn toàn theo góc camera. Cần kiểm tra thực tế.
3. **Map 3:** Độ khó nhảy 2D được ước lượng theo các tham số moveSpeed=6, jumpForce=10 và gravityScale=3, không thay thế thử nghiệm thực tế.
4. **UI/đồ họa:** PNG mới và hiệu ứng mở rương cần kiểm tra trong các kích thước Game View và theo ánh sáng URP 2D.

## Tiêu chí nghiệm thu Play Mode

Thực hiện `CHECKLIST_PLAY_MODE_MAP3.md`, chỉ đánh dấu PASS sau khi chơi và ghi bằng chứng. Ưu tiên thử luồng Map 1 → Map 2 → Map 3, phá game bằng cách chết liên tục, mở rương thiếu điều kiện, thử trả lời sai và chơi lại Map 3. Mọi lỗi Console phải được ghi lại.
