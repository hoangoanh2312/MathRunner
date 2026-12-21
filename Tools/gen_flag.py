"""Generates the Map 3 waving Jolly Roger flag frames (V45).
Usage: python gen_flag.py <output_dir>   -> GhostJollyRogerV45_0..5.png (512x512)"""
import sys, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
FRAMES = 6
S = 1024                    # working canvas, saved at 512
FW, FH = 700, 420           # flat flag cloth
POLE_X, FLAG_TOP = 118, 120
random.seed(7)

def cloth():
    img = Image.new("RGBA", (FW, FH), (0, 0, 0, 0))
    # base: weathered charcoal with vertical gradient and fibre noise
    y = np.linspace(0, 1, FH)[:, None]
    base = np.zeros((FH, FW, 4), np.float32)
    base[..., 0] = 34 - 12 * y; base[..., 1] = 30 - 12 * y; base[..., 2] = 48 - 16 * y; base[..., 3] = 255
    noise = np.random.default_rng(3).normal(0, 1, (FH, FW)).astype(np.float32)
    noise = np.array(Image.fromarray(((noise * 20) + 128).clip(0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2)), np.float32) - 128
    for c in range(3): base[..., c] += noise * .35
    # faded blotches
    blot = Image.new("L", (FW, FH), 0); bd = ImageDraw.Draw(blot)
    for _ in range(14):
        cx, cy, r = random.randint(80, FW), random.randint(0, FH), random.randint(30, 90)
        bd.ellipse((cx - r, cy - r, cx + r, cy + r), fill=random.randint(20, 45))
    blot = np.array(blot.filter(ImageFilter.GaussianBlur(25)), np.float32) / 255
    for c, tint in enumerate((60, 70, 85)): base[..., c] = base[..., c] * (1 - blot) + tint * blot
    img = Image.fromarray(base.clip(0, 255).astype(np.uint8), "RGBA")
    d = ImageDraw.Draw(img)
    # hoist sleeve with stitches
    d.rectangle((0, 0, 34, FH), fill=(92, 70, 52, 255))
    d.rectangle((30, 0, 38, FH), fill=(60, 44, 32, 255))
    for yy in range(12, FH, 26): d.line((44, yy, 44, yy + 12), fill=(170, 150, 120, 255), width=3)
    # tarnished gold trim along top and bottom
    d.rectangle((38, 8, FW, 18), fill=(176, 128, 46, 255)); d.rectangle((38, FH - 18, FW, FH - 8), fill=(176, 128, 46, 255))
    # crossed bones
    bone = (232, 224, 198, 255); bone_dark = (150, 140, 118, 255)
    cx, cy = 360, 240
    for ang in (35, -35):
        a = math.radians(ang); dx, dy = math.cos(a) * 165, math.sin(a) * 165
        x0, y0, x1, y1 = cx - dx, cy + 40 - dy, cx + dx, cy + 40 + dy
        d.line((x0 + 4, y0 + 6, x1 + 4, y1 + 6), fill=bone_dark, width=30)
        d.line((x0, y0, x1, y1), fill=bone, width=28)
        for (bx, by) in ((x0, y0), (x1, y1)):
            ox, oy = -math.sin(a) * 18, math.cos(a) * 18
            for s in (1, -1):
                d.ellipse((bx + s * ox - 22, by + s * oy - 22, bx + s * ox + 22, by + s * oy + 22), fill=bone)
    # skull
    d.ellipse((cx - 112, cy - 150, cx + 112, cy + 60), fill=bone_dark)
    d.ellipse((cx - 108, cy - 156, cx + 108, cy + 50), fill=bone)
    d.rounded_rectangle((cx - 62, cy + 10, cx + 62, cy + 86), 22, fill=bone)
    d.ellipse((cx - 80, cy - 140, cx - 10, cy - 100), fill=(250, 246, 230, 255))  # forehead light
    for sx in (-1, 1):
        ex = cx + sx * 46
        d.ellipse((ex - 36, cy - 60, ex + 36, cy + 4), fill=(16, 14, 22, 255))
        d.ellipse((ex - 12, cy - 38, ex + 12, cy - 14), fill=(120, 255, 240, 255))
    d.polygon([(cx, cy + 6), (cx - 16, cy + 36), (cx + 16, cy + 36)], fill=(24, 20, 28, 255))
    for tx in range(-44, 50, 22): d.line((cx + tx, cy + 52, cx + tx, cy + 84), fill=(90, 82, 70, 255), width=5)
    d.line((cx - 58, cy + 52, cx + 58, cy + 52), fill=(90, 82, 70, 255), width=4)
    # glow for the ghostly eyes
    eyes = Image.new("L", (FW, FH), 0); ed = ImageDraw.Draw(eyes)
    for sx in (-1, 1): ed.ellipse((cx + sx * 46 - 22, cy - 48, cx + sx * 46 + 22, cy - 4), fill=255)
    g = Image.new("RGBA", (FW, FH), (90, 255, 230, 0)); g.putalpha(eyes.filter(ImageFilter.GaussianBlur(14)).point(lambda v: int(v * .8)))
    img.alpha_composite(g)
    # tattered fly end: swallowtail + jagged rips + holes
    m = Image.new("L", (FW, FH), 255); md = ImageDraw.Draw(m)
    jag = [(FW, 0)]
    x = FW - 40
    for yy in range(0, FH + 1, 22): jag.append((x + random.randint(-38, 10) - (110 if abs(yy - FH / 2) < 60 else 0) * (1 - abs(yy - FH / 2) / 60), yy))
    jag += [(FW, FH)]
    md.polygon(jag, fill=0)
    md.polygon([(FW, FH / 2 - 70), (FW - 170, FH / 2), (FW, FH / 2 + 70)], fill=0)
    for (hx, hy, r) in ((560, 90, 16), (610, 330, 12), (500, 370, 9), (200, 60, 8)):
        md.polygon([(hx + math.cos(t) * r * random.uniform(.6, 1.3), hy + math.sin(t) * r * random.uniform(.6, 1.3)) for t in np.linspace(0, 2 * math.pi, 9)], fill=0)
    edge = m.filter(ImageFilter.MinFilter(9))
    burn = ImageChops.subtract(m, edge)  # darkened frayed rim
    dark = Image.new("RGBA", (FW, FH), (12, 10, 16, 255)); dark.putalpha(burn.point(lambda v: int(v * .7)))
    img.alpha_composite(dark)
    img.putalpha(ImageChops.multiply(img.getchannel("A"), m))
    return img

def wave_frame(flat, phase):
    arr = np.array(flat, np.float32)
    out = np.zeros((S, S, 4), np.float32)
    lam = 360.0
    for x in range(FW):
        t = x / FW
        amp = 34 * (t ** .85)
        ang = 2 * math.pi * x / lam - phase
        dy = amp * math.sin(ang)
        slope = math.cos(ang) * (t ** .85)
        shade = 1.0 + .30 * slope
        sag = 18 * t * t                          # cloth droops slightly at the fly end
        col = arr[:, x, :].copy(); col[:, :3] *= shade
        ox = POLE_X + 14 + int(x * .97)
        oy = int(round(FLAG_TOP + dy + sag))
        y0, y1 = max(0, oy), min(S, oy + FH)
        if ox >= S or y1 <= y0: continue
        src = col[y0 - oy:y1 - oy]
        a = src[:, 3:4] / 255
        out[y0:y1, ox, :3] = src[:, :3] * a + out[y0:y1, ox, :3] * (1 - a)
        out[y0:y1, ox, 3] = np.maximum(out[y0:y1, ox, 3], src[:, 3])
    img = Image.fromarray(out.clip(0, 255).astype(np.uint8), "RGBA")
    # soften column seams
    return img.filter(ImageFilter.SMOOTH)

def pole(img):
    d = ImageDraw.Draw(img)
    # drop shadow of cloth onto nothing: pole only
    d.rectangle((POLE_X - 16, 70, POLE_X + 16, S - 4), fill=(40, 24, 12, 255))
    for i, c in enumerate([(120, 78, 40), (150, 100, 52), (170, 118, 64), (140, 92, 48), (100, 64, 32)]):
        d.rectangle((POLE_X - 12 + i * 5, 74, POLE_X - 8 + i * 5, S - 8), fill=c + (255,))
    # rope lashings and the halyard
    for yy in (FLAG_TOP + 20, FLAG_TOP + FH - 40):
        for k in range(4): d.line((POLE_X - 15, yy + k * 9, POLE_X + 15, yy + k * 9 + 5), fill=(196, 160, 104, 255), width=6)
    d.line((POLE_X + 14, FLAG_TOP - 30, POLE_X + 14, S - 40), fill=(150, 124, 84, 200), width=3)
    # gold finial with ghostly gem
    d.ellipse((POLE_X - 34, 18, POLE_X + 34, 86), fill=(70, 40, 8, 255))
    d.ellipse((POLE_X - 30, 22, POLE_X + 30, 82), fill=(220, 160, 50, 255))
    d.ellipse((POLE_X - 20, 28, POLE_X + 4, 50), fill=(255, 236, 160, 255))
    d.polygon([(POLE_X, 2), (POLE_X + 16, 26), (POLE_X, 40), (POLE_X - 16, 26)], fill=(120, 255, 235, 255))
    return img

flat = cloth()
for f in range(FRAMES):
    frame = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    pole(frame)
    frame.alpha_composite(wave_frame(flat, f * 2 * math.pi / FRAMES))
    frame.resize((512, 512), Image.LANCZOS).save(f"{OUT}/GhostJollyRogerV45_{f}.png")
print("ok")
