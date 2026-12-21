# Checklist Unity Play Mode — cần người dùng kiểm tra

**Hiện trạng:** Tất cả mục dưới đây ở trạng thái **CHƯA CHẠY** trên Unity Editor. Không được đánh dấu PASS chỉ vì ZIP đã được đóng gói.

| Mã | Các bước test trong Unity 6000.6.1f1 | Kết quả mong đợi | Trạng thái |
|---|---|---|---|
| P01 | Import dự án, mở Console | Không có error C# và lỗi asset | CHƯA CHẠY |
| P02 | Tools → MathRunner → Audit Final Map 3 | 18/18 asset/scene hợp lệ | CHƯA CHẠY |
| P03 | Chơi Map 1, hoàn thành 3 toán, mở rương | Chuyển sang Map 2 | CHƯA CHẠY |
| P04 | Map 2 di chuyển, nhảy, thu 8 xu | HUD đúng và vẫn chơi được | CHƯA CHẠY |
| P05 | Map 2 chỉ đủ toán, thiếu xu, chạm rương | Báo còn khóa | CHƯA CHẠY |
| P06 | Map 2 đủ 8 xu và 3 toán, chạm rương | Chuyển sang Map 3 | CHƯA CHẠY |
| P07 | Mở scene Map 3 trực tiếp từ Project | Hiện intro và nhân vật ở đầu cầu gỗ | CHƯA CHẠY |
| P08 | Đi qua 15 sàn và nhảy giữa các bệ | Không rơi vì collider trang trí, không đứng trên buồm | CHƯA CHẠY |
| P09 | Thu các đồng xu Map 3 | HUD từ 0/8 lên 8/8, không nhặt trùng | CHƯA CHẠY |
| P10 | Va bẫy và thủy thủ ma | Mất máu đúng, không mất nhiều lần cùng frame | CHƯA CHẠY |
| P11 | Bị hết HP, đi đến checkpoint rồi chết | Respawn đúng mặt sàn, giữ xu và toán | CHƯA CHẠY |
| P12 | Đứng gần 3 trạm toán, không nhấn E | Không tự hiện câu hỏi | CHƯA CHẠY |
| P13 | Nhấn E, chọn A/B/C/D | Hiện câu hỏi, chấm đúng/sai và tính HP, điểm | CHƯA CHẠY |
| P14 | Nhấn J để chém thuyền trưởng từ trái và phải | Thuyền trưởng bị đánh bại, không còn khóa boss | CHƯA CHẠY |
| P15 | Chạm rương khi còn thiếu xu hoặc trạm toán | Thông báo rõ phần thiếu | CHƯA CHẠY |
| P16 | Đủ 8 xu, 3 toán và boss đã hạ, chạm rương | Rương mở và phần thưởng xuất hiện | CHƯA CHẠY |
| P17 | Xem phần thưởng cuối | Có vàng, đá quý, vương miện, Ngọc Tri Thức xanh | CHƯA CHẠY |
| P18 | Màn hình thắng | Có title, thống kê thật, không Map 4 | CHƯA CHẠY |
| P19 | Chơi lại Map 3 | Map 3 reset số liệu và quái, boss | CHƯA CHẠY |
| P20 | Menu / Thoát | Về Map 1 hoặc dừng Play Mode / thoát build | CHƯA CHẠY |
| P21 | Pause/Resume, âm thanh, khung 16:9 và 4:3 | Không lỗi input/HUD, bố cục ổn | CHƯA CHẠY |
| P22 | Sau chiến thắng kiểm tra cộng dồn | Đếm đúng số map thực sự hoàn thành | CHƯA CHẠY |

**Minh chứng nên quay/chụp:** Console sau import, Build Profiles Scene List, HUD đầu Map 3, 3 trạm toán, checkpoint/hồi sinh, rương thiếu điều kiện, quà xuất hiện, màn thắng và nút chơi lại/menu.

**Lưu ý:** Hình cầm đao/hướng chém kế thừa V23 còn cần kiểm tra và có thể phải sửa art/animation trong một đợt riêng sau khi xem Play Mode.
