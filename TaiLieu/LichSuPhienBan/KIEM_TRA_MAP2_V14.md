# MAP 2 V14 — KẾT QUẢ KIỂM TRA TRƯỚC BÀN GIAO

- Loại kiểm tra: **tĩnh, đọc source, so dữ liệu/CRC/hash**.
- Lệnh: `python validate_map2_v14_static.py`.
- Kết quả: **84/84 PASS**.
- Số bệ thực tế khai báo: **13**.
- Khoảng nhảy lớn nhất giữa các mép bệ: **1,60 đơn vị**.
- Chênh độ cao tăng lớn nhất: **0,75 đơn vị**.
- Số xu khai báo: **8**.
- Slime: **3**, tốc độ từ **1,35 đến 1,70** (đơn vị Unity/giây); phạm vi chạy nằm trong bệ được gán.
- Bẫy gai: **2 cụm** trên hai bệ tách rời.
- Trạm toán: **3**, có ngân hàng câu hỏi riêng cho Map 2 (bao gồm hai bước).
- Các tài nguyên Map 2 và `.meta` còn đủ; không trùng GUID; cả hai scene có trong Build Settings.
- Scene, meta scene, script Level01RuntimeSetup, meta script và PlayerController của Map 1 khớp SHA-256 với V12.

**Chưa thực hiện:** Unity Editor import/compile, Play Mode thử điều khiển, nhảy thật, collider vật lý qua nhiều frame, checkpoint, reset, UI, âm thanh, scene transition và Windows Build. Đây là những kiểm thử bắt buộc nếu muốn tuyên bố Map 2 hoàn thiện trong môi trường Unity.
