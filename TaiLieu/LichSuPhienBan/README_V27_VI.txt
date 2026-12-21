MATHRUNNER V27 - BAN SUA LOI HUD / NHAN VAT / MAP 3

SOURCE GOC: MathRunner_V26.zip. Khong doi ten ZIP cu.

1. PlayerController.cs: chon SpriteRenderer co sprite hop le, tu khoi phuc prefab PlayerVisual, tat cac ban visual trung va xac nhan nhan vat hien thi sau khi Animator cap nhat.
2. MainMenuController.cs: nut DONG 133 px hien lay du 117 px cho chu, bo icon tren nut dong, sua ca UI duoc bake trong MainMenu.
3. HUDController.cs + Resources/MathRunnerUI: thay HP, XU, TO, D va GIO bang icon trai tim, dong xu, sach, ngoi sao, dong ho. Chi so 3/3, 0/8, 0/3... van giu nguyen.
4. Level01RuntimeSetup.cs: ngan viec trung lap NPC huong dan trong Map 1.
5. Level03RuntimeSetup.cs: mau nen / san sang hon, suong giam, moi phan san co vien xanh de nhan biet mat di duoc. Khong doi collider, bai toan, quai va vi tri ruong.

MO DU AN
- Unity Hub -> Add project -> MathRunnerMenuFixed
- Mo Assets/Scenes/MainMenu.unity -> Play (khong mo truc tiep Map 3 de bo qua luong menu)
- Neu Unity import Asset thay doi, cho import xong va kiem tra Console.

KIEM THU CAN THUC HIEN TRONG UNITY EDITOR
[ ] Menu: DONG chinh giua, khong bi cat, tat ca 6 dialog dong/mo dung.
[ ] Map 1: meo xuat hien ngay frame dau, chi 1 NPC ong lao.
[ ] Map 2: meo hien sau chuyen man, camera theo doi.
[ ] Map 3: meo hien, nen va san ro, nhin thay duong di, suong khong che san.
[ ] HUD: bieu tuong Heart/Coin/Book/Star/Clock hien, so luong cap nhat.
[ ] Dieu khien: chay/nhay/chem, roi xuong/phuc hoi, mua vat pham.
[ ] Toan: A/B/C/D, thuong, mau de/boos, 3 tram; 8 xu va ruong cuoi.
[ ] Lich su: dat ten, luu va loc theo nguoi choi.

GIOI HAN KIEM TRA: Da kiem tra noi dung ZIP, nguon C# va tai nguyen o muc tinh. Chua kiem thu duoc Unity Play Mode tai moi truong nay.
