# MathRunner – Map 1 V9: sửa lỗi gameplay nhỏ

Bản V9 giữ nguyên asset/scene của V8, không chỉnh tên scene hay cấu hình Build Settings.

## Các chỉnh sửa

1. **NPC_Elder:** chỉ tự hiện lời thoại ở lần đầu. Ra/vào collider liên tục không mở lại. Chỉ khi đã đi tới bến `Ground_Final` (bước vào phần đầu bến) rồi quay về chạm NPC mới được nghe lại. Mỗi chuyến đi đủ xa chỉ cho một lần nhắc lại.
2. **Ba trạm toán:** lần đầu đứng đúng chỗ được tự động mở sau 0,32 giây; sau đó **không tự bật lại**. Nếu hết tim và về checkpoint mà vẫn chưa giải xong, quay lại và nhấn **E** (hoặc **F**) để thử tiếp. Giải đúng thì trạm kết thúc vĩnh viễn trong lượt chơi hiện tại; GameManager vẫn chống cộng trùng điểm/progress.
3. **Thanh phím điều khiển:** thay chuỗi chứa các dấu cách bằng 5 cột điều khiển độc lập. Dấu `:` được đặt ở cùng tọa độ tương đối trong mỗi cột, dùng font/kích thước nhất quán.
4. **Biển trụ dấu hỏi:** một biển `?` trên mỗi trạm (giữ bên trái), bỏ biển phải bị lặp; biểu tượng pha lê và biển tên thử thách được giữ lại. Không ảnh hưởng đến trigger/collider của trạm.
5. **Mặt gỗ ở trạm toán:** canh đỉnh lớp gỗ trang trí trùng chính xác với đỉnh collider sàn; không cho người chơi đứng trên biển/pha lê vì các collider trang trí tiếp tục bị tắt.

## Cách mở

Giải nén ZIP, trong **Unity Hub > Add project from disk**, chọn thư mục chứa `Assets`, `Packages` và `ProjectSettings`. Dùng phiên bản **Unity 6000.6.1f1** (hoặc phiên bản tương thích), mở `Assets/Scenes/Level01_PirateIsland.unity` và nhấn Play.

## Kịch bản kiểm tra trong Unity Editor

- [ ] Bắt đầu: NPC chỉ bật một lần dù đi qua lại gần NPC nhiều lần.
- [ ] Đi sang các bến trung gian rồi trở về: NPC vẫn không bật lại.
- [ ] Đi đến bến cuối `Ground_Final` (bến gần rương), trở về vùng NPC: lời thoại bật lại đúng một lần.
- [ ] Vào trạm toán 1: tự hiện câu hỏi một lần. Nếu hết tim, quay lại, không tự hiện; nhấn E/F được mở lại.
- [ ] Trả lời đúng trạm 1: quay lại không hiện câu hỏi; bộ đếm +1 và điểm +100 đúng một lần.
- [ ] Kiểm tra tương tự trạm 2 và trạm 3; rương cuối chỉ mở khi đủ 3/3.
- [ ] Mỗi trạm chỉ còn một bảng trụ `?`; banner/pha lê không tạo thêm vùng có thể đứng.
- [ ] Chân nhân vật trên bề mặt gỗ (trạm/sàn) không bị nổi hoặc chìm.
- [ ] Dòng phím điều khiển cuối màn hình có dấu `:` canh đều, không bị cắt chữ trong Game View.
- [ ] Còn 8 xu, 3 HP ban đầu, các slime/bẫy/checkpoint/pause hoạt động; đi qua rương cuối chuyển Map 2.

**Lưu ý kiểm thử:** Gói được rà soát mã và tính đầy đủ của tài nguyên ở bên ngoài Unity. Chưa chạy Play Mode/biên dịch bởi Unity Editor trong môi trường tạo ZIP.
