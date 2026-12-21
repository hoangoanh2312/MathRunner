# 🏴‍☠️ MathRunner

**Game phiêu lưu 2D kết hợp học toán và chiến đấu — Hành trình săn kho báu của mèo hải tặc.**

![Unity](https://img.shields.io/badge/Unity-6000.6.1f1-222222?logo=unity)
![C%23](https://img.shields.io/badge/Language-C%23-512BD4)
![Version](https://img.shields.io/badge/Version-V48-0D9488)
![Platform](https://img.shields.io/badge/Genre-2D%20Platformer-E09F3E)

## 📖 Giới thiệu

MathRunner là trò chơi đi cảnh 2D mang chủ đề hải tặc, kết hợp giải trí với rèn luyện tư duy toán học. Người chơi hóa thân thành một chú mèo hải tặc, khám phá các vùng đất, thu thập xu, vượt chướng ngại vật, chiến đấu với kẻ địch và giải các câu hỏi toán học để chinh phục kho báu.

Dự án hướng đến việc tạo ra một môi trường học tập tương tác, giúp người chơi luyện khả năng tính toán, phản xạ và giải quyết vấn đề thông qua các thử thách trong game.

## ✨ Tính năng nổi bật

- **Hệ thống 3 màn chơi:** Gồm đảo, hang động và tàu ma với các thử thách khác nhau.
- **Trạm toán học:** Câu hỏi trắc nghiệm có giới hạn thời gian, phần thưởng khi trả lời đúng và lời giải khi trả lời sai.
- **Chiến đấu:** Di chuyển, nhảy, chém quái, né bẫy và đối đầu với boss cuối game.
- **Thu thập tài nguyên:** Nhặt xu, nhận vàng và mở rương kho báu khi hoàn thành nhiệm vụ.
- **Cửa hàng và nâng cấp:** Mua vũ khí, giáp, bình máu, giày tăng tốc, ủng tăng lực nhảy và khiên bảo vệ.
- **Hệ thống sinh mạng:** Quản lý tim, mạng và chơi lại khi thất bại.
- **Hồ sơ người chơi:** Theo dõi điểm số, trang bị, thành tích và lịch sử chơi theo từng tên.
- **Bảng xếp hạng Top 3:** So sánh thành tích của những người chơi trên cùng máy.
- **Chế độ Demo:** Hỗ trợ trình diễn sản phẩm với chế độ bất tử và trợ giúp giải toán.
- **Giao diện:** Menu chính, hướng dẫn, cài đặt âm thanh, HUD và màn hình kết thúc.

## 🗺️ Các màn chơi

| Màn | Tên màn chơi | Điều kiện mở rương |
| --- | --- | --- |
| Map 1 | Đảo Hải Tặc | Thu thập 20 xu và hoàn thành 3 trạm toán |
| Map 2 | Hang Hải Tặc | Thu thập 20 xu và hoàn thành 3 trạm toán |
| Map 3 | Tàu Ma | Thu thập 20 xu, hoàn thành 3 trạm toán và đánh bại Thuyền Trưởng Ma |

## 🎮 Hướng dẫn điều khiển

| Phím | Chức năng |
| --- | --- |
| A / D hoặc ← / → | Di chuyển trái, phải |
| Space / W / ↑ | Nhảy |
| Q / J / K | Tấn công |
| E / F | Tương tác với NPC, trạm toán và rương |
| 1–4 hoặc chuột | Chọn đáp án tại trạm toán |
| R hoặc 3 | Sử dụng bình máu |
| Shift hoặc 4 | Lướt gió khi có Giày Gió |
| B | Mở cửa hàng |
| Esc | Tạm dừng trò chơi |
| F9 | Bật/tắt chế độ Demo |

## 🛠️ Công nghệ sử dụng

| Công nghệ | Vai trò |
| --- | --- |
| Unity 6 (6000.6.1f1) | Phát triển và chạy game |
| C# | Xây dựng logic gameplay, chiến đấu, câu hỏi và giao diện |
| Unity 2D | Quản lý nhân vật, cảnh chơi, hoạt ảnh và va chạm |
| Git & GitHub | Quản lý mã nguồn và phiên bản dự án |

## 📂 Cấu trúc thư mục

```text
MathRunner/
├── Assets/                 # Mã nguồn, tài nguyên và scene
│   └── Scenes/             # Menu và các màn chơi
├── Packages/               # Danh sách package và phụ thuộc
├── ProjectSettings/        # Cấu hình Unity
├── TaiLieu/                # Tài liệu thiết kế và kiểm thử
│   ├── Map3/
│   ├── Menu/
│   └── LichSuPhienBan/
├── Tools/                  # Công cụ hỗ trợ tạo tài nguyên
├── .gitignore              # Loại trừ các tệp tự sinh
└── README.md               # Giới thiệu và hướng dẫn dự án
```

## 🚀 Cài đặt và chạy dự án

### Yêu cầu

- Unity Hub.
- Unity Editor phiên bản **6000.6.1f1** để tương thích với dự án.
- Git để tải mã nguồn.

### Bước 1: Clone repository

```bash
git clone https://github.com/hoangoanh2312/MathRunner.git
cd MathRunner
```

### Bước 2: Mở bằng Unity

1. Khởi động Unity Hub.
2. Chọn **Add project from disk** và chọn thư mục `MathRunner` vừa clone.
3. Mở dự án bằng Unity Editor 6000.6.1f1.
4. Chờ Unity nhập tài nguyên và khôi phục các package cần thiết.

### Bước 3: Chạy game

1. Trong cửa sổ Project, mở `Assets/Scenes/MainMenu.unity`.
2. Nhấn **Play**.
3. Chọn bắt đầu và nhập tên người chơi để trải nghiệm game.

> Thư mục Library, Temp và Logs không cần tải từ GitHub. Unity sẽ tự tạo lại những dữ liệu này khi mở dự án.

## 📈 Cập nhật phiên bản V48

- Bổ sung bảng xếp hạng Top 3 dựa trên thành tích lưu cục bộ.
- Cải thiện hiệu năng xử lý HUD, va chạm, nhân vật, kẻ địch và cửa hàng.
- Giảm phần mã lặp lại và thay thế một số API Unity lỗi thời.
- Sắp xếp tài liệu, lịch sử phiên bản và cấu trúc dự án.

## 🧪 Kiểm thử và hướng phát triển

Theo [tài liệu bàn giao V48](00_DOC_TRUOC_V48.md), mã nguồn đã qua kiểm tra biên dịch, không phát hiện lỗi hoặc cảnh báo. Các kịch bản Play Mode và giao diện bảng xếp hạng vẫn cần được xác nhận trực tiếp bằng Unity sau những thay đổi của V48.

Hướng phát triển tiếp theo:

- Hoàn thiện xác thực hồ sơ người chơi.
- Bổ sung chức năng tiếp tục hành trình và lựa chọn màn chơi.
- Tối ưu việc tái sử dụng hiệu ứng để cải thiện hiệu năng.
- Hoàn thiện bố cục giao diện và kiểm thử trên nhiều độ phân giải.

## 📚 Tài liệu dự án

- [Tài liệu hướng dẫn và cập nhật V48](00_DOC_TRUOC_V48.md)
- [Tài liệu thiết kế Map 3](TaiLieu/Map3/)
- [Tài liệu giao diện menu](TaiLieu/Menu/)
- [Lịch sử các phiên bản](TaiLieu/LichSuPhienBan/)

## 👥 Mã nguồn

- **Repository:** [MathRunner](https://github.com/hoangoanh2312/MathRunner)
- **Tài khoản GitHub:** [hoangoanh2312](https://github.com/hoangoanh2312)

---

**MathRunner — Vừa chơi, vừa học, vừa chinh phục kho báu!**
