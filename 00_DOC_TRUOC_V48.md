# MathRunner V48

Game đi cảnh 2D về hải tặc: mèo hải tặc vượt 3 map, nhặt xu, giải toán ở các trạm để mở rương kho báu và hạ Thuyền Trưởng Ma ở map cuối.

**Mở project:** Unity Hub > Add project > chọn thư mục `MathRunner_V44`. Phiên bản Unity: **6000.6.1f1**. Mở `Assets/Scenes/MainMenu.unity` rồi bấm Play.

Tài liệu của các bản trước (V6 → V44) nằm trong `TaiLieu/LichSuPhienBan/`.

---

## 1. Nội dung game hiện tại

### Ba map
| Map | Scene | Điều kiện mở rương |
|---|---|---|
| 1. Đảo Hải Tặc | `Level01_PirateIsland` | đủ 20 xu + 3 trạm toán |
| 2. Hang Hải Tặc | `Level02_PirateCave` | đủ 20 xu + 3 trạm toán |
| 3. Tàu Ma | `Level03_GhostShip` | đủ 20 xu + 3 trạm toán + hạ Thuyền Trưởng Ma |

Đủ điều kiện thì chạm vào rương là mở. Nhấn E/F cạnh rương để xem còn thiếu gì.

### Điều khiển
| Phím | Tác dụng |
|---|---|
| A D / ← → | Di chuyển |
| SPACE / W / ↑ | Nhảy |
| Q / J / K | Chém |
| E / F | Nói chuyện, mở trạm toán, mở rương |
| 1–4 hoặc chuột | Chọn đáp án khi đang ở trạm toán |
| R hoặc 3 | Uống bình máu |
| SHIFT hoặc 4 | Lướt gió (khi có Giày Gió) |
| 1, 2, 5, 6 | Xem tác dụng món đồ ở ô tương ứng của thanh vật phẩm |
| B | Cửa hàng |
| ESC | Tạm dừng |
| F9 | Bật/tắt chế độ Demo bất tử |

### Luật chơi
- **Mạng và tim:** cả hành trình có 3 mạng. Mỗi mạng có 3 tim (4 tim khi có Giáp).
  - Sai toán, hết giờ trả lời hoặc rơi vực: mất 1 tim.
  - Hết tim: mất 1 mạng, chơi lại map đó ngay, không hiện lại màn hình Bắt đầu.
  - Hết mạng: màn hình **HẾT MẠNG!**, tự quay về Map 1 sau 6 giây (ENTER: chơi lại ngay, ESC: về menu).
- **Trạm toán:** thời gian trả lời 12 / 15 / 18 giây cho trạm 1 / 2 / 3. Thưởng 40 / 70 / 110 vàng. Trả lời sai thì hiện lời giải.
- **Vàng:** mỗi xu cho 5 vàng. Rương cuối Map 3 cho thêm 250 vàng ở lần thắng đầu tiên của mỗi người chơi.
- **Lưu tiến độ:** vàng và đồ chỉ được lưu khi mở rương cuối map. Mất mạng hoặc bỏ lượt thì vàng, đồ và số bình máu quay về như đầu map.

### Cửa hàng (phím B)
| Phím | Món | Giá | Tác dụng |
|---|---|---|---|
| 1 | Kiếm Thép | 80 | Sát thương mỗi nhát 1 → 5 |
| 2 | Giáp Hải Tặc | 100 | Tim tối đa 3 → 4 |
| 3 | Bình máu | 30 | Cho vào túi (tối đa 3 bình), uống bằng R/3 để hồi 1 tim; mỗi map uống tối đa 2 bình |
| 4 | Giày Gió | 60 / 120 / 180 | +6% tốc độ mỗi cấp; SHIFT để lướt gió 3 / 4 / 5 giây, nạp lại 8 giây |
| 5 | Ủng Lò Xo | 70 / 140 / 210 | +6,5% lực nhảy mỗi cấp, tối đa 3 cấp |
| 6 | Khiên Hộ Vệ | 90 | Tự đỡ 3 đòn từ quái hoặc bẫy |

- Bảng ba cột: trang bị | hàng hoá | chi tiết vật phẩm.
- Chọn món bằng 1–6, phím mũi tên/WASD hoặc chuột; TAB đổi nhóm; ENTER hoặc nhấp đúp để mua.
- Cửa hàng bị khoá khi đang đánh Thuyền Trưởng Ma.

### Thanh vật phẩm
6 ô dọc ở **cạnh phải màn hình**, theo thứ tự cửa hàng. Đồ đã có hiện sáng, chưa có hiện mờ.
- Ô bình máu ghi số bình trong túi.
- Ô Giày Gió đếm ngược thời gian lướt (xanh) hoặc thời gian nạp lại (xám).

### Thuyền Trưởng Ma (boss Map 3)
- 35 máu: không có kiếm cần 35 nhát, có Kiếm Thép chỉ cần 7.
- Đòn tấn công: chém có báo trước, lướt bóng, phóng sóng kiếm bay xa. Còn dưới nửa máu thì nổi giận, chém hai nhát liên tiếp.

### Menu chính
- **Bắt đầu:** nhập tên người chơi. Mỗi tên là một hồ sơ riêng (vàng, đồ, thành tích, lịch sử).
- **Hướng dẫn, Cài đặt:** âm lượng nhạc/hiệu ứng, công tắc Demo bất tử.
- **Thành tích:** hồ sơ của người đang chơi (điểm, câu đúng, xu, vàng, quái đã hạ, trang bị) và hai nút:
  - **XEM LỊCH SỬ:** từng lượt chơi đã hoàn thành, lọc theo người chơi.
  - **★ XẾP HẠNG** (mới ở V48): bảng xếp hạng Top 3, xem mục 2.

### Chế độ Demo bất tử (để trình bày)
Bật bằng F9 khi đang chơi hoặc trong Cài đặt:
- Không mất tim vì quái, boss, bẫy, rơi vực hay trả lời sai.
- Trạm toán tô xanh sẵn đáp án đúng, không giới hạn thời gian, F10 để giải nhanh.

Máy sẽ nhớ lựa chọn này. Có huy hiệu hiển thị trên màn hình khi chế độ đang bật.

---

## 2. Thay đổi ở V48

### Bảng xếp hạng Top 3
Menu chính > Thành tích > **★ XẾP HẠNG**.
- **Bục vinh quang:** hạng 1 ở giữa (viền vàng, vương miện, tia sáng xoay), hạng 2 bên trái (bạc), hạng 3 bên phải (đồng). Ba bục lần lượt bật lên khi mở bảng.
- **Mỗi bục** hiện ảnh mèo, tên, tổng điểm, số map đã qua và điểm map cao nhất.
- **Người đang chơi** có tên màu xanh kèm "(BẠN)". Dải dưới cùng cho biết hạng hiện tại và còn thiếu bao nhiêu điểm để vào Top 3.
- **Luật xếp:**
  - Gồm mọi tên đã chơi trên máy này và đã hoàn thành ít nhất 1 map.
  - Xếp theo tổng điểm. Bằng điểm thì so điểm map cao nhất, rồi đến số map đã qua.
  - Chưa đủ 3 người thì bục trống ghi "CÒN TRỐNG".

### Tối ưu hiệu năng
Không đổi luật chơi hay thông số; chỉ bớt việc thừa và bớt rác bộ nhớ mỗi khung hình:
- **Đồng hồ HUD và đếm ngược trạm toán:** chỉ dựng lại chữ khi số giây thay đổi.
- **Nhân vật:**
  - Căn chân và kiểm tra hình mèo dùng kết quả đã lưu, không đọc lại tên sprite/texture mỗi khung hình.
  - Đòn chém dùng lại một danh sách va chạm thay vì tạo mảng mới mỗi khung hình.
- **Quái và boss:**
  - Không gọi `GetComponent` mỗi khung hình nữa.
  - Boss không đọc tên scene mỗi khung hình nữa.
- **Cửa hàng và thanh vật phẩm:** dùng lại nhân vật đã tìm thay vì tìm lại trên toàn scene.

### Làm gọn code
- Gom phần đọc phím số 1–6 bị viết lặp trong `HUDController`.
- Thêm `PhysicsQuery.cs` chứa bộ lọc va chạm dùng chung cho đòn chém, đòn boss và sóng kiếm.
- Thay các API Unity đã lỗi thời (`FindFirstObjectByType`, `FindObjectsSortMode`, `OverlapBoxNonAlloc`). Trình biên dịch không còn cảnh báo nào (trước đó có 25).

### Sắp xếp thư mục project
- **Tài liệu** gom vào `TaiLieu/`:
  - `Map3/`: báo cáo, checklist, thiết kế Map 3.
  - `Menu/`: trước là thư mục `TaiLieuMenu`.
  - `LichSuPhienBan/`: tài liệu các bản cũ, gồm cả `SOURCE_CHANGES_V36.json`, `VALIDATION_V36.json`, `VALIDATION_V37.json`.
- **Đã xoá** `Logs/` và `Temp/`. Unity tự tạo lại hai thư mục này khi mở project.
- **Khi nén project để nộp** có thể bỏ thư mục `Library/` (khoảng 1,7 GB). Unity sẽ import lại khi mở, mất vài phút.

---

## 3. Các bản V45–V47 (tóm tắt)
- **V45:**
  - Hộp thoại Hướng dẫn và Thành tích dùng hình minh hoạ.
  - Lịch sử chơi hiển thị thành thẻ.
  - Thêm cờ hải tặc tung bay, hào quang, bóng và vệt mờ cho Thuyền Trưởng Ma.
  - Màn hình chiến thắng Map 3 có rương phần thưởng chuyển động.
- **V46:**
  - Thêm chế độ Demo bất tử.
  - Hiệu ứng chiến đấu: tia lửa khi chém trúng, số sát thương, khựng hình, rung camera, vệt kiếm.
  - Quái và boss có chuyển động nhún, lao tới, giật lùi khi trúng đòn.
  - Boss có sóng kiếm bay xa.
  - Nút bấm bo góc, thanh âm lượng mới.
- **V47:**
  - Phím chém thêm Q; uống bình máu chuyển sang phím R.
  - Giày Gió có kỹ năng lướt gió (SHIFT).
  - Màn hình HẾT MẠNG! làm lại cùng kiểu với màn hình qua map.

---

## 4. Thử trước khi nộp
1. Dừng Play Mode, chạy **MathRunner > V40 > Run Edit Mode Checks** và **MathRunner > V40 > Validate Answer Choices**. Cả hai phải báo PASS và Console không có lỗi đỏ.
2. **Chém:** Map 1, bấm Q/J cạnh slime: slime mất máu, có tia lửa và số sát thương.
3. **Boss:** Map 3, khi trúng đòn thanh máu boss giảm, thông báo ghi "BOSS x/35 HP".
4. **Trạm toán:** đồng hồ đếm ngược đúng từng giây; để hết giờ thì mất 1 tim.
5. **Cửa hàng:** nhấn B, dùng 1–6 / mũi tên / TAB / ENTER để chọn và mua. Mua bình máu, mất 1 tim rồi nhấn R: hồi 1 tim, ô bình máu giảm 1.
6. **Giày Gió:** có Giày Gió thì nhấn SHIFT để lướt; ô số 4 đếm ngược rồi đếm thời gian nạp lại.
7. **Bảng xếp hạng:**
   - Chơi qua ít nhất 1 map bằng 3 tên khác nhau.
   - Mở Thành tích > ★ XẾP HẠNG: ba bục đúng thứ tự điểm, tên đang chơi có "(BẠN)".
   - Dùng tên thứ 4 điểm thấp hơn: dải dưới ghi số điểm còn thiếu để vào Top 3.
8. **Hết mạng:** mất cả 3 mạng: màn hình HẾT MẠNG!, sau 6 giây tự về Map 1.

## 5. Trạng thái kiểm tra
- **Đã kiểm tra:** biên dịch toàn bộ script game và script Editor bằng .NET SDK với thư viện Unity 6000.6.1f1: **0 lỗi, 0 cảnh báo**. Rà lại từng thay đổi so với bản trước.
- **Chưa kiểm tra:** chưa chạy các bước ở mục 4 trong Unity sau khi thay đổi. Giao diện bảng xếp hạng chưa được xem thực tế; cần kiểm tra vị trí chữ và hình ở độ phân giải 1920×1080.

## 6. Lỗi còn biết và việc chưa làm
- **Nhãn phím sai:** ô bình máu trên thanh vật phẩm vẫn ghi phím **"3 / Q"**, trong khi phím uống thực tế là **R / 3** (Q giờ là phím chém).
- **Hiệu ứng hạt** (tia lửa, vệt gió) vẫn tạo rồi xoá đối tượng liên tục. Có thể dùng pool để tái sử dụng nếu máy yếu bị giật khi lướt gió.
- **Tính năng chưa làm:**
  - Mật khẩu cho hồ sơ người chơi.
  - Nút Tiếp tục / chọn map ở menu.
  - Chuyển Map 2/3 từ dựng bằng code sang scene chỉnh được trong Editor.
