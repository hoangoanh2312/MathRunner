MATHRUNNER - MAP 2 V22 (SUA HUONG DAO VA NPC DUNG TREN SAN)
===========================================================

Nguon: Phat trien tiep tu MathRunner Map 2 V21 (chon dap an A/B/C/D).

Da sua:
1. Pirate Cat: cac frame SpriteSheet goc (Idle 0, Attack 27-30) huong sang PHAI.
   - D / mui ten phai: khong flip, dao nam phia truoc.
   - A / mui ten trai: flip X, dao nam phia truoc.
   - Flip sprite va collider sat thuong su dung CUNG mot huong.
2. Khi nhan J/K, huong nhin duoc cap nhat truoc khi bat dau chem
   (ket hop D+J hoac A+J trong cung 1 frame van dung huong).
3. Hitbox chi nam phia truoc va kiem tra nhieu frame trong luc chem;
   moi slime chi bi trung toi da 1 lan moi nhat chem.
4. NPC Map 2: can chan theo phan anh THUC TE hien thi, khong theo
   mep PNG co 112 pixel trong suot o phia duoi.
5. Sua .meta NPC: sprite rectangle tu 1024x1536 thanh 1054x1519
   cho trung kich thuoc file PNG V19, giu GUID goc.

Khong thay doi:
- Logic map 1/2, 8 xu, 3 tram toan, HP, checkpoint, ruong.
- Phim E/F mo tram toan.
- Phim A/B/C/D va 1/2/3/4 chon dap an khi bang toan dang mo.
- Phim J/K de chem.

Huong dan thu trong Unity:
1. Giai nen vao thu muc moi, mo bang Unity Hub.
2. Mo scene Assets/Scenes/Level02_PirateCave.unity, nhan Play.
3. D -> J khi slime o ben phai: dao va sat thuong deu o ben phai.
4. A -> J khi slime o ben trai: dao va sat thuong deu o ben trai.
5. Thu D+J va A+J cung luc; diem khi diet slime duoc cong 1 lan.
6. Ve dau Map 2 kiem tra chan NPC co cham dung san go hay khong.
7. Kiem tra Map 1 va bang toan A/B/C/D khong bi anh huong.

Luu y: da thuc hien kiem tra cau truc va ma nguon, CHUA the chay
Unity Play Mode tren may nguoi dung. Hay kiem tra trong Unity truoc
khi xac nhan hoan tat.
