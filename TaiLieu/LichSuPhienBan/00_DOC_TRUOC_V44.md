# MathRunner V44 (gồm V43, V42, V41, V40 và các sửa lỗi của V38)

Giải nén vào thư mục mới > Unity Hub > Add project > chọn MathRunner_V44.
Mở Assets/Scenes/MainMenu.unity và Play. Phiên bản Unity: 6000.6.1f1.

V38 sửa các lỗi và chỗ phi logic tìm thấy khi rà soát mã nguồn V37.


## V44: Thanh vật phẩm và bình máu mang theo

**Thanh vật phẩm** ở giữa đáy màn hình, 6 ô theo đúng thứ tự cửa hàng:
1 Kiếm · 2 Giáp · **3/Q Bình máu** · 4 Giày gió · 5 Ủng lò xo · 6 Khiên.
- Đồ đã có hiện sáng, chưa có hiện mờ. Bình máu ghi số bình trong túi (x2), giày và ủng ghi cấp (1/3), khiên ghi số lượt đỡ (x3).
- Ô bình máu viền vàng khi còn bình để uống, nháy xanh khi vừa uống.
- Nhấn **Q** hoặc **3** (hoặc bấm vào ô) để **uống bình máu**: hồi 1 tim.
- Nhấn số của ô khác (hoặc bấm vào ô): hiện thông báo tác dụng của món đó. Các món này có tác dụng tự động, không cần bấm.

**Bình máu thành đồ mang theo:**
- Mua ở cửa hàng thì bình được cho vào túi, **không uống ngay** như trước. Mang theo tối đa 3 bình, mua được cả khi đang đầy tim.
- Uống bất cứ lúc nào khi đang chơi, **kể cả lúc đánh Thuyền Trưởng Ma** (lúc đó cửa hàng bị khoá, nên nên mua trước). Mỗi map uống tối đa 2 bình. Không uống được khi tim đang đầy.
- Số bình trong túi nằm trong dữ liệu được hoàn tác: mất mạng thì số bình trở về như đầu map, giống vàng và đồ.
- Cửa hàng: ô Bình máu ghi ĐẦY TÚI khi đã có 3 bình. Cột Trang bị ghi số bình trong túi.

**Giao diện:** thanh hướng dẫn phím (hiện 10 giây đầu map) có thêm "Q: Uống bình máu" và được dời lên trên thanh vật phẩm; dòng nhắc trạm toán cũng dời lên.

**Thử V44:**
1. MathRunner > V38 checks: báo PASS (đã thêm kiểm tra túi bình máu).
2. Vào map: thấy thanh 6 ô dưới đáy. Nhấn 1: hiện "Chưa có Kiếm Thép, mua ở cửa hàng (B)".
3. Mở cửa hàng, mua 2 bình máu: ô 3 ghi x2. Đóng cửa hàng, để mất 1 tim rồi nhấn Q: tim +1, ô ghi x1, nháy xanh.
4. Nhấn Q khi tim đầy: báo "Máu đang đầy, chưa cần uống", không mất bình.
5. Mua bình rồi cố tình mất mạng: số bình trở về như đầu map.

## V43: Cửa hàng mới ba cột

Cửa hàng (phím **B**) được làm lại theo kiểu bảng nhân vật / túi đồ của game nhập vai:

- **Cột trái – TRANG BỊ:** ảnh mèo hải tặc và 6 ô đồ: vũ khí, giáp, khiên, giày gió, ủng lò xo, bình máu. Đồ đã có hiện sáng, chưa có hiện mờ; giày và ủng ghi cấp (1/3…), khiên ghi số lượt đỡ, bình máu ghi số lượt còn ở map. Bên dưới là chỉ số: tim, sát thương, % tốc độ chạy, % lực nhảy, lượt khiên.
- **Cột giữa – HÀNG HÓA:** lưới 6 ô vật phẩm, mỗi ô có số phím, hình, tên và giá. Giá màu vàng là mua được, màu cam là thiếu vàng, màu xám kèm lý do (ĐÃ SỞ HỮU, ĐẦY TIM, HẾT LƯỢT, TỐI ĐA, CÒN 3 ĐÒN). 4 tab lọc: Tất cả, Trang bị, Nâng cấp, Tiêu hao.
- **Cột phải – CHI TIẾT VẬT PHẨM:** hình lớn, tên, loại và tình trạng, mô tả tác dụng, giá (ghi cả số vàng còn thiếu), nút **MUA [ENTER]** và dòng thông báo kết quả (xanh là thành công, cam là lý do không mua được).

**Điều khiển:**
- Chuột: nhấp một ô để xem chi tiết, nhấp đúp để mua nhanh, hoặc bấm nút MUA.
- Bàn phím: **1–6** hoặc **phím mũi tên / WASD** để chọn, **TAB** (Shift+TAB) đổi tab, **ENTER** để mua, **ESC / B** để đóng.
- Thay đổi so với V42: phím 1–6 giờ **chọn** vật phẩm, nhấn **ENTER** mới mua. Như vậy người chơi luôn xem tác dụng và giá trước khi mua, không mua nhầm.

Logic mua bán, giá và cơ chế hoàn tác vàng khi mất mạng giữ nguyên như V42. `PlayerSceneVisual.PortraitSprite` được thêm để lấy ảnh mèo nhìn thẳng cho giao diện.

**Thử V43:**
1. Nhấn B: thấy bảng 3 cột, chọn sẵn ô đầu tiên, không có lỗi đỏ trong Console.
2. Nhấn 2: ô Giáp viền vàng, cột phải hiện giáp. Nhấn ENTER: vàng giảm 100, ô Giáp bên trái sáng lên, tim tối đa thành 4.
3. Nhấn TAB đến "TIÊU HAO": chỉ còn ô Bình máu. Khi tim đầy, ô ghi ĐẦY TIM và nút MUA đổi thành ĐẦY TIM.
4. Nhấp đúp ô Giày gió: mua ngay, ô Giày bên trái ghi 1/3, tốc độ chạy +6%.

## V42: Sửa cửa hàng và lỗi đứng sau khi chơi lại Map 2/3

**Mèo đứng yên sau khi chết và chơi lại Map 2 / Map 3 (lỗi thật).**
- Nguyên nhân: Map 2 và Map 3 tạo nhân vật bằng code và luôn khoá điều khiển lúc tạo. Ở lần chơi đầu, nút "Bắt đầu" mở khoá lại. Khi mất mạng, map tải lại và vào chơi luôn, không còn bước nào mở khoá, nên mèo đứng im mãi.
- Sửa: `Level02RuntimeSetup` và `Level03RuntimeSetup` chỉ khoá điều khiển khi map chưa bắt đầu. Thêm chốt chặn trong `PlayerController.Start`: nếu map đang chạy thì luôn mở điều khiển.

**Cửa hàng báo lỗi đỏ `MissingComponentException ... ShieldIllustration` và không cập nhật.**
- Nguyên nhân: hình khiên ở dòng [6] (`ShieldBadge`) được tạo thiếu `CanvasRenderer`. Unity báo lỗi mỗi khung hình khi dựng giao diện, ô khiên trống, và số vàng, nút giá có thể không cập nhật sau khi mua.
- Sửa: tạo `ShieldIllustration` kèm `CanvasRenderer`; `ShieldBadge` có `[RequireComponent(typeof(CanvasRenderer))]`.

**Mua bằng bàn phím.**
- Trong cửa hàng, nhấn phím **1–6** (hoặc bấm nút giá) để mua: [1] Kiếm Thép, [2] Giáp, [3] Bình máu, [4] Giày gió, [5] Ủng lò xo, [6] Khiên. Tên vật phẩm hiển thị số phím tương ứng.
- Phím nhấn đúng lúc mở cửa hàng bị bỏ qua, tránh mua nhầm.

**Chữ trong game bị mờ khi chạy trong Unity Editor** (không phải lỗi game):
- Cửa sổ Game đang để **Scale 2x**. Kéo Scale về **1x**, bỏ chọn *Low Resolution Aspect Ratios* trong ô *Free Aspect*, chọn độ phân giải **1920×1080**. Bản .exe đóng gói chạy toàn màn hình đúng độ phân giải nên không bị mờ.

**Thử V42:**
1. Map 3: cố tình mất hết tim. Sau màn hình ĐANG TẢI, mèo chạy, nhảy, chém được ngay. Làm lại với Map 2.
2. Mở cửa hàng (B): Console không còn lỗi đỏ, dòng [6] có hình khiên. Nhấn 1: vàng giảm 80, nút thành "ĐÃ SỞ HỮU", sát thương 5/5.
3. Mua rồi cố tình mất mạng: vàng và đồ trở về như đầu map (cơ chế chống nhân bản vàng, đúng thiết kế).

## V41: Đứng yên thì quay mặt ra màn hình
- Khi đứng yên, mèo dùng khung nhìn thẳng gốc (khung 0) và **không bị lật**, nên kiếm luôn ở cùng một tay. Khi chạy, nhảy hay chém, mèo chuyển sang khung nhìn nghiêng theo hướng di chuyển như V40.
- Khung chiến thắng (nhìn thẳng) cũng không bị lật.
- Thử: dừng lại sau khi chạy sang trái và sang phải, cả hai lần mèo đều quay mặt ra màn hình, kiếm ở cùng một bên. Bấm J khi đang đứng yên: mèo quay nghiêng và chém về hướng vừa đi.

## V40: Mèo gốc + sửa Map 3 bị đứng khi chơi lại

**Nhân vật:** quay lại dùng hình mèo hải tặc gốc (bản vẽ bằng code ở V39 đã bị bỏ). Chỉ dùng các khung gốc **cùng một hướng, kiếm ở tay phía trước**: tư thế cầm kiếm 39, chạy 14–18, vung kiếm 42, bị đánh 26, chiến thắng 43–45. Quay phải chỉ cần lật ảnh, nên kiếm không còn đổi tay.
- Vệt chém vẽ sẵn trong hình gốc (đa số nằm sau lưng mèo) không dùng nữa. Thay bằng hiệu ứng chém pixel riêng (`PlayerSlashV40`), **đặt đúng lên vùng gây sát thương** và luôn ở phía trước mặt.
- Vùng gây sát thương: 0,25–1,55 đơn vị trước tâm nhân vật, cao 0,05–1,75 tính từ chân. Chỉ gây sát thương khi vệt chém đang hiện. Hướng mặt bị khoá suốt cú chém.
- Mỗi khung được cắt sát chân và căn theo trọng tâm thân, nên nhân vật không bị giật khi đổi tư thế.
- Ảnh mèo ở menu và bảng Bắt đầu đã khôi phục về hình gốc.
- Script tạo hiệu ứng chém: `Tools/gen_slash.py`.

**Map 3 (và mọi map) bị đứng khi chơi lại:** trước đây map được tải đồng bộ, màn hình đứng im không báo gì trong lúc Map 3 dựng lại toàn bộ bằng code. Mất mạng còn phải chờ thêm 1,2 giây.
- Mọi lần chuyển map hay chơi lại giờ đều hiện **màn hình "ĐANG TẢI…" có thanh tiến trình**, tải nền (bất đồng bộ) và chỉ ẩn khi map đã dựng xong.
- Mất mạng: thời gian chờ giảm còn 0,8 giây, màn hình tải ghi "Mất 1 mạng • Còn X mạng".
- Ảnh nhân vật, hiệu ứng chém và ảnh cửa hàng chỉ giải nén **một lần mỗi phiên chơi**, không giải nén lại mỗi lần tải map.

**Thử V40:**
1. MathRunner > V40 > Run Edit Mode Checks phải báo PASS.
2. Menu: ảnh mèo gốc. Map 1: chạy trái/phải, kiếm luôn ở tay trước.
3. Bấm J cạnh slime: vệt chém xanh hiện ngay trước mặt, trùng chỗ slime, slime mất máu. Quay lưng về slime rồi bấm J: không trúng.
4. Map 3: mất 1 mạng, rồi bấm "Chơi lại Map 3" sau khi thắng: thấy màn hình ĐANG TẢI có thanh chạy, không còn đứng hình im lặng.
5. Nếu Map 3 vẫn khựng **sau khi** màn hình tải biến mất, chép nội dung Console (hoặc mở Window > Analysis > Profiler) gửi lại để tìm tiếp.

## V38: Lỗi đã sửa
- **Câu hỏi toán không còn đoán được bằng chữ số hàng đơn vị.** Trước đây 4 đáp án là 4 số liền nhau. Giờ đáp án nhiễu là các lỗi nhớ/mượn hay gặp (±10, ±20, +30), nên cả 4 đáp án có cùng chữ số hàng đơn vị và phải tính thật mới chọn đúng.
- **Thống kê "Mất mạng" luôn bằng 0.** Số lần mất mạng, câu sai và hết giờ giờ được giữ lại khi map tải lại sau mất mạng. Lịch sử và màn hình chiến thắng hiện đúng số liệu.
- **Bản lưu hỏng làm kẹt game.** Dữ liệu hồi phục lượt chơi bị hỏng giờ chỉ bị bỏ qua và ghi cảnh báo, không còn ném exception làm menu/map không mở được.
- **Hội thoại NPC Map 3 tự mở lại** khi đóng bằng phím E. Phím E/F đã dùng để đóng bảng sẽ không kích hoạt NPC, trạm toán hay rương trong cùng frame.
- **Phím trả lời trùng phím di chuyển.** Bỏ phím A/B/C/D, chỉ dùng phím 1–4 hoặc chuột. Nút đáp án hiển thị [1]…[4].
- **Rơi vực ngay sau khi bị đánh** không còn rơi thêm khoảng 1 giây ngoài màn hình; nhân vật được đưa về ngay.
- **Sai toán ở tim cuối** giờ vẫn hiện lời giải khoảng 3 giây rồi mới chơi lại map. Đã bỏ nhánh code chết "trở về điểm hồi sinh".
- **Khiên trên bẫy gai:** khi khiên đỡ đòn, nhân vật bị đẩy lùi đủ xa để ra khỏi bẫy, không còn mất cả 3 lượt khiên trong vài giây.
- Dọn code thừa: `HideQuizAfterDelay`/`HideQuizRoutine`, `ShowMap2Victory`, `stationarySeconds`, `ResetMap3OnReplay`; sửa comment sai trong QuizTrigger; xóa `SampleScene` và thư mục template `Welcome`.

## V38: Thay đổi luật chơi (sửa chỗ phi logic)
- **Một luật mở rương cho cả 3 map:** đủ 20 xu + 3 trạm toán (Map 3 thêm hạ boss). Cả 3 rương mở bằng cách chạm vào khi đủ điều kiện; E/F vẫn dùng được để xem còn thiếu gì. Nếu map vì lỗi nào đó không tạo được xu, điều kiện xu được bỏ qua để không kẹt.
- **Kinh tế:** mỗi xu cho 5 vàng (trước là 12). Thưởng trạm toán giữ 40/70/110.
- **Bình máu:** tối đa 2 bình mỗi map.
- **Shop khóa khi đang đánh Thuyền Trưởng Ma** (người chơi ở trong vùng giao chiến).
- **Vàng rương cuối 250** chỉ nhận ở lần thắng Map 3 đầu tiên của mỗi hồ sơ. Chơi lại Map 3 chỉ cộng điểm.
- **Mất mạng không còn hiện lại màn hình Bắt đầu và hội thoại giới thiệu;** map tải lại và chơi ngay, có thông báo số mạng còn lại.
- **Thời gian trả lời theo độ khó:** trạm 1 là 12 giây, trạm 2 là 15 giây, trạm 3 là 18 giây.

## Chưa làm (là tính năng mới, không phải lỗi)
- Mật khẩu cho hồ sơ người chơi.
- Nút Tiếp tục / chọn map ở menu.
- Chuyển Map 2/3 từ dựng bằng code sang scene chỉnh được trong Editor; sửa tận gốc prefab nhân vật.

## Thử trước khi nộp
1. Dừng Play Mode, chạy **MathRunner > V40 > Run Edit Mode Checks** và **MathRunner > V40 > Validate Answer Choices**. Cả hai phải báo PASS.
2. Mở trạm toán: 4 đáp án có cùng chữ số hàng đơn vị; chọn bằng phím 1–4. Bấm A/D khi bảng câu hỏi mở không chọn đáp án.
3. Thanh thời gian: trạm 1 đầy từ 12 giây, trạm 2 từ 15 giây, trạm 3 từ 18 giây.
4. Sai toán khi còn 1 tim: bảng hiện lời giải ~3 giây, sau đó map tải lại, không hiện màn hình Bắt đầu, không bật lại hội thoại Ông lão/Thuyền trưởng/Hồn ma.
5. Mất 1 mạng rồi hoàn thành map: lịch sử ở menu ghi "Mất mạng 1".
6. Map 1: giải đủ 3 trạm nhưng thiếu xu thì rương báo thiếu bao nhiêu xu; đủ 20 xu thì chạm là mở.
7. Map 3: tới gần NPC, nhấn E để đóng hội thoại: hội thoại không bật lại ngay. Đủ điều kiện thì chạm rương cuối là mở.
8. Mua bình máu 2 lần trong một map; lần thứ ba báo hết lượt và không trừ vàng.
9. Đứng gần Thuyền Trưởng Ma, nhấn B: báo shop bị khóa. Hạ boss xong mở shop được.
10. Thắng Map 3 lần đầu: màn hình chiến thắng ghi "RƯƠNG +250 VÀNG". Chơi lại Map 3 và thắng: không cộng 250 vàng.
11. Có khiên, đứng lên bẫy gai: bị đẩy ra khỏi bẫy, chỉ mất 1 lượt khiên.
12. Bị quái đánh văng xuống vực: nhân vật về checkpoint ngay, mất 1 tim.
13. Các bước thử của V37 (hướng kiếm, hồ sơ A/B, game over về Map 1, khiên 90 vàng) vẫn cần chạy lại.

## Trạng thái kiểm tra
Môi trường sửa lỗi không có Unity Editor hay trình biên dịch C#. Đã kiểm tra: cân bằng ngoặc của toàn bộ file C#, rà diff từng thay đổi, và mô phỏng 180.000 câu hỏi cho bộ sinh đáp án mới (0 lỗi).
**V38/V39 đã mở được trong Unity 6.6; V40 chưa biên dịch trong Unity, chưa chạy Edit Mode Checks, chưa chạy Play Mode.** Hãy làm bước 1 trước tiên.
