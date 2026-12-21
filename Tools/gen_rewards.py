"""Generates the Map 3 final-victory reward art (V45).
Usage: python gen_rewards.py <output_dir>
Draws at 4x and downsamples for smooth edges."""
import sys, math
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageFont

OUT = sys.argv[1] if len(sys.argv) > 1 else "."
S = 1024  # working size, saved at 256

def blank(): return Image.new("RGBA", (S, S), (0, 0, 0, 0))
def mask(): return Image.new("L", (S, S), 0)

def vgrad(c1, c2, y0=0, y1=S):
    g = Image.new("RGBA", (S, S))
    px = g.load()
    for y in range(S):
        t = min(1, max(0, (y - y0) / max(1, y1 - y0)))
        c = tuple(int(c1[i] + (c2[i] - c1[i]) * t) for i in range(4))
        for x in range(S): px[x, y] = c
    return g

def lgrad(c1, c2, p0, p1):
    """Linear gradient along p0->p1."""
    g = Image.new("RGBA", (S, S)); px = g.load()
    dx, dy = p1[0] - p0[0], p1[1] - p0[1]; L = dx * dx + dy * dy or 1
    for y in range(0, S, 2):
        for x in range(0, S, 2):
            t = min(1, max(0, ((x - p0[0]) * dx + (y - p0[1]) * dy) / L))
            c = tuple(int(c1[i] + (c2[i] - c1[i]) * t) for i in range(4))
            px[x, y] = c; px[x + 1, y] = c; px[x, y + 1] = c; px[x + 1, y + 1] = c
    return g

def rgrad(stops, center, radius):
    g = Image.new("RGBA", (S, S)); px = g.load()
    for y in range(0, S, 2):
        for x in range(0, S, 2):
            t = min(1, math.hypot(x - center[0], y - center[1]) / radius)
            for k in range(len(stops) - 1):
                if stops[k][0] <= t <= stops[k + 1][0]:
                    a, b = stops[k], stops[k + 1]
                    u = (t - a[0]) / max(1e-6, b[0] - a[0])
                    c = tuple(int(a[1][i] + (b[1][i] - a[1][i]) * u) for i in range(4)); break
            px[x, y] = c; px[x + 1, y] = c; px[x, y + 1] = c; px[x + 1, y + 1] = c
    return g

def paint(img, m, fill):
    if isinstance(fill, tuple): fill = Image.new("RGBA", (S, S), fill)
    layer = fill.copy(); a = ImageChops.multiply(layer.getchannel("A"), m); layer.putalpha(a)
    img.alpha_composite(layer)

def dilate(m, px):
    return m.filter(ImageFilter.MaxFilter(px * 2 + 1)) if px > 0 else m

def poly(points):
    m = mask(); ImageDraw.Draw(m).polygon(points, fill=255); return m
def ell(box):
    m = mask(); ImageDraw.Draw(m).ellipse(box, fill=255); return m

def glow(img, m, color, blur):
    g = Image.new("RGBA", (S, S), color); g.putalpha(ImageChops.multiply(m.filter(ImageFilter.GaussianBlur(blur)), Image.new("L", (S, S), color[3])))
    img.alpha_composite(g)

def sparkle(img, cx, cy, r, color=(255, 255, 240, 255)):
    d = ImageDraw.Draw(img); w = r * .22
    d.polygon([(cx, cy - r), (cx + w, cy - w), (cx + r, cy), (cx + w, cy + w), (cx, cy + r), (cx - w, cy + w), (cx - r, cy), (cx - w, cy - w)], fill=color)
    glow(img, ell((cx - r * .5, cy - r * .5, cx + r * .5, cy + r * .5)), (255, 255, 220, 200), r * .3)

def save(img, name):
    img.resize((256, 256), Image.LANCZOS).save(f"{OUT}/{name}.png")

INK = (70, 34, 6, 255)
GOLD_HI, GOLD_MID, GOLD_LO = (255, 241, 160, 255), (247, 190, 52, 255), (186, 112, 18, 255)

# ---------------------------------------------------------------- gold pile
def coin_flat(img, cx, cy, r):
    h = r * .52; t = r * .16
    paint(img, dilate(ell((cx - r, cy - h, cx + r, cy + h + t)), 9), INK)
    paint(img, ell((cx - r, cy - h + t, cx + r, cy + h + t)), (176, 98, 14, 255))
    paint(img, ell((cx - r, cy - h, cx + r, cy + h)), lgrad(GOLD_HI, GOLD_LO, (cx - r, cy - h), (cx + r * .6, cy + h)))
    ImageDraw.Draw(img).ellipse((cx - r * .74, cy - h * .74, cx + r * .74, cy + h * .74), outline=(205, 130, 25, 255), width=7)
    ImageDraw.Draw(img).arc((cx - r * .86, cy - h * .86, cx + r * .86, cy + h * .86), 195, 260, fill=(255, 255, 225, 220), width=8)

def coin_standing(img, cx, cy, r):
    paint(img, dilate(ell((cx - r, cy - r, cx + r * 1.12, cy + r)), 10), INK)
    paint(img, ell((cx - r * .9, cy - r, cx + r * 1.12, cy + r)), (170, 92, 12, 255))
    paint(img, ell((cx - r, cy - r, cx + r, cy + r)), rgrad([(0, GOLD_HI), (.6, GOLD_MID), (1, GOLD_LO)], (cx - r * .35, cy - r * .4), r * 1.5))
    d = ImageDraw.Draw(img)
    d.ellipse((cx - r * .78, cy - r * .78, cx + r * .78, cy + r * .78), outline=(200, 125, 20, 255), width=10)
    star = [(cx + math.cos(math.radians(-90 + i * 36)) * (r * .5 if i % 2 == 0 else r * .21),
             cy + math.sin(math.radians(-90 + i * 36)) * (r * .5 if i % 2 == 0 else r * .21)) for i in range(10)]
    d.polygon([(x + 6, y + 7) for x, y in star], fill=(185, 108, 15, 255))
    d.polygon(star, fill=(255, 226, 120, 255))
    d.arc((cx - r * .9, cy - r * .9, cx + r * .9, cy + r * .9), 200, 255, fill=(255, 255, 230, 230), width=12)

def coin_stack(img, cx, bottom, r, count):
    for k in range(count):
        coin_flat(img, cx, bottom - k * r * .30, r)

def gold_pile():
    img = blank()
    glow(img, ell((90, 300, 934, 960)), (255, 190, 60, 130), 70)
    # tall coin stacks behind the mound give the pile height
    coin_stack(img, 205, 700, 92, 9)
    coin_stack(img, 830, 720, 88, 7)
    rows = [(520, [430, 594], 88), (600, [330, 470, 612, 730], 96), (690, [250, 390, 530, 670, 800], 102),
            (790, [170, 320, 470, 620, 770, 870], 106), (880, [240, 400, 560, 720], 104)]
    for x in rows[0][1]: coin_flat(img, x, rows[0][0], rows[0][2])
    coin_standing(img, 440, 330, 190)
    coin_standing(img, 680, 400, 150)
    for y, xs, r in rows[1:]:
        for x in xs: coin_flat(img, x, y, r)
    # gems resting on the pile
    for (cx, cy, r, c1, c2) in [(800, 600, 62, (255, 130, 150, 255), (170, 10, 50, 255)),
                                (250, 590, 54, (150, 220, 255, 255), (20, 70, 190, 255)),
                                (560, 760, 46, (150, 255, 190, 255), (10, 130, 70, 255))]:
        pts = [(cx, cy - r), (cx + r, cy), (cx, cy + r), (cx - r, cy)]
        paint(img, dilate(poly(pts), 8), INK); paint(img, poly(pts), lgrad(c1, c2, (cx - r, cy - r), (cx + r, cy + r)))
        ImageDraw.Draw(img).polygon([(cx - r * .45, cy - r * .1), (cx, cy - r * .62), (cx + r * .1, cy - r * .2)], fill=(255, 255, 255, 170))
    sparkle(img, 290, 200, 70); sparkle(img, 820, 330, 52); sparkle(img, 600, 560, 40); sparkle(img, 140, 470, 34)
    save(img, "RewardGoldV45")

# ---------------------------------------------------------------- ruby
def ruby():
    img = blank()
    glow(img, ell((200, 200, 824, 824)), (255, 60, 100, 140), 70)
    A, B, C = (300, 250), (512, 250), (724, 250)
    D, E, M, G, H = (150, 410), (342, 410), (512, 410), (682, 410), (874, 410)
    Z = (512, 900)
    outline = [A, C, H, Z, D]
    paint(img, dilate(poly(outline), 14), (60, 0, 22, 255))
    facets = [
        ([A, D, E], (255, 120, 140, 255), (215, 40, 75, 255)),
        ([A, E, B], (255, 175, 190, 255), (240, 70, 100, 255)),
        ([B, E, G], (255, 150, 170, 255), (230, 50, 85, 255)),
        ([B, G, C], (240, 80, 110, 255), (195, 25, 60, 255)),
        ([C, G, H], (200, 30, 65, 255), (140, 8, 40, 255)),
        ([D, E, Z], (230, 60, 90, 255), (150, 10, 45, 255)),
        ([E, M, Z], (255, 110, 135, 255), (185, 20, 55, 255)),
        ([M, G, Z], (180, 20, 55, 255), (110, 5, 32, 255)),
        ([G, H, Z], (130, 8, 38, 255), (80, 0, 25, 255)),
    ]
    for pts, c1, c2 in facets:
        xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
        paint(img, poly(pts), lgrad(c1, c2, (min(xs), min(ys)), (max(xs), max(ys))))
    d = ImageDraw.Draw(img)
    for pts, _, _ in facets: d.line(pts + [pts[0]], fill=(255, 190, 200, 150), width=5)
    d.line([D, H], fill=(255, 215, 220, 230), width=8)
    d.polygon([(330, 280), (480, 280), (360, 390)], fill=(255, 225, 232, 110))
    d.polygon([(420, 450), (470, 450), (500, 760)], fill=(255, 230, 235, 120))
    # gold setting band at the girdle
    sparkle(img, 330, 270, 90); sparkle(img, 700, 560, 46); sparkle(img, 820, 260, 38)
    save(img, "RewardGemV45")

# ---------------------------------------------------------------- crown
def crown():
    img = blank()
    glow(img, ell((140, 200, 884, 880)), (255, 200, 70, 120), 70)
    body = [(205, 700), (160, 330), (345, 520), (512, 230), (679, 520), (864, 330), (819, 700)]
    paint(img, dilate(poly(body), 14), INK)
    # velvet showing behind the points
    paint(img, poly([(230, 560), (512, 420), (794, 560), (794, 700), (230, 700)]), lgrad((200, 30, 60, 255), (110, 5, 30, 255), (512, 420), (512, 700)))
    pts_l = [(205, 700), (160, 330), (345, 520), (512, 700)]
    pts_m = [(345, 700), (345, 520), (512, 230), (679, 520), (679, 700)]
    pts_r = [(512, 700), (679, 520), (864, 330), (819, 700)]
    paint(img, poly(pts_l), lgrad(GOLD_HI, GOLD_LO, (160, 330), (512, 700)))
    paint(img, poly(pts_r), lgrad(GOLD_MID, (160, 90, 10, 255), (679, 330), (819, 700)))
    paint(img, poly(pts_m), lgrad(GOLD_HI, GOLD_MID, (420, 230), (600, 700)))
    d = ImageDraw.Draw(img)
    d.line([(178, 360), (225, 650)], fill=(255, 255, 220, 200), width=12)
    d.line([(500, 270), (380, 520)], fill=(255, 255, 220, 200), width=12)
    # band
    paint(img, dilate(poly([(190, 640), (834, 640), (834, 810), (190, 810)]), 12), INK)
    paint(img, poly([(190, 640), (834, 640), (834, 810), (190, 810)]), vgrad((255, 225, 120, 255), (175, 100, 15, 255), 640, 810))
    d.line([(195, 660), (829, 660)], fill=(255, 250, 200, 255), width=8)
    d.line([(195, 790), (829, 790)], fill=(140, 75, 8, 255), width=8)
    # jewels on the band
    for (cx, cy, rx, ry, c1, c2) in [(512, 725, 66, 52, (255, 140, 160, 255), (170, 10, 50, 255)),
                                     (320, 725, 42, 42, (150, 220, 255, 255), (20, 70, 190, 255)),
                                     (704, 725, 42, 42, (150, 220, 255, 255), (20, 70, 190, 255))]:
        paint(img, ell((cx - rx - 8, cy - ry - 8, cx + rx + 8, cy + ry + 8)), INK)
        paint(img, ell((cx - rx, cy - ry, cx + rx, cy + ry)), rgrad([(0, c1), (1, c2)], (cx - rx * .4, cy - ry * .4), rx * 1.6))
        d.ellipse((cx - rx * .55, cy - ry * .6, cx - rx * .1, cy - ry * .2), fill=(255, 255, 255, 200))
    # emerald on the centre point
    e = [(512, 410), (566, 480), (512, 550), (458, 480)]
    paint(img, dilate(poly(e), 8), INK); paint(img, poly(e), lgrad((150, 255, 190, 255), (10, 130, 70, 255), (458, 410), (566, 550)))
    # pearls on the tips
    for (cx, cy, r) in [(160, 315, 46), (512, 210, 54), (864, 315, 46)]:
        paint(img, ell((cx - r - 9, cy - r - 9, cx + r + 9, cy + r + 9)), INK)
        paint(img, ell((cx - r, cy - r, cx + r, cy + r)), rgrad([(0, (255, 255, 250, 255)), (.7, (235, 225, 215, 255)), (1, (180, 165, 150, 255))], (cx - r * .4, cy - r * .4), r * 1.6))
    sparkle(img, 300, 200, 70); sparkle(img, 760, 230, 50); sparkle(img, 860, 640, 36)
    save(img, "RewardCrownV45")

# ---------------------------------------------------------------- knowledge orb
def orb():
    img = blank()
    cx, cy, r = 512, 420, 285
    glow(img, ell((cx - r - 70, cy - r - 70, cx + r + 70, cy + r + 70)), (80, 220, 255, 200), 60)
    # gold stand
    cup = [(330, 650), (694, 650), (610, 800), (414, 800)]
    base = [(290, 800), (734, 800), (790, 905), (234, 905)]
    paint(img, dilate(poly(cup), 12), INK); paint(img, dilate(poly(base), 12), INK)
    paint(img, poly(base), lgrad(GOLD_HI, GOLD_LO, (234, 800), (790, 905)))
    paint(img, poly(cup), lgrad(GOLD_HI, GOLD_LO, (330, 650), (694, 800)))
    d = ImageDraw.Draw(img)
    d.line([(300, 815), (724, 815)], fill=(255, 250, 200, 255), width=8)
    for x in (380, 512, 644):
        paint(img, ell((x - 26, 830, x + 26, 882)), rgrad([(0, (150, 220, 255, 255)), (1, (20, 70, 190, 255))], (x - 10, 840), 50))
    # sphere
    paint(img, ell((cx - r - 12, cy - r - 12, cx + r + 12, cy + r + 12)), (20, 60, 130, 255))
    paint(img, ell((cx - r, cy - r, cx + r, cy + r)),
          rgrad([(0, (225, 255, 255, 255)), (.35, (110, 215, 255, 255)), (.75, (35, 120, 225, 255)), (1, (18, 50, 150, 255))], (cx - 90, cy - 110), r * 1.45))
    # orbit rings
    ring = Image.new("RGBA", (S, S), (0, 0, 0, 0)); rd = ImageDraw.Draw(ring)
    rd.ellipse((cx - r * .95, cy - r * .32, cx + r * .95, cy + r * .32), outline=(200, 250, 255, 200), width=9)
    ring = ring.rotate(-18, center=(cx, cy), resample=Image.BICUBIC)
    sphere = ell((cx - r, cy - r, cx + r, cy + r)); ring.putalpha(ImageChops.multiply(ring.getchannel("A"), sphere))
    img.alpha_composite(ring)
    # glowing pi
    try: font = ImageFont.truetype("C:/Windows/Fonts/timesbd.ttf", 420)
    except OSError: font = ImageFont.load_default()
    sym = Image.new("RGBA", (S, S), (0, 0, 0, 0)); sd = ImageDraw.Draw(sym)
    sd.text((cx, cy + 10), "π", font=font, fill=(255, 255, 255, 255), anchor="mm")
    glow(img, sym.getchannel("A"), (160, 255, 255, 255), 18)
    img.alpha_composite(sym)
    # specular highlights
    hl = ell((cx - 200, cy - 230, cx - 40, cy - 130)).filter(ImageFilter.GaussianBlur(14))
    paint(img, hl, (255, 255, 255, 210))
    d.ellipse((cx + 130, cy + 120, cx + 170, cy + 160), fill=(255, 255, 255, 140))
    d.arc((cx - r + 18, cy - r + 18, cx + r - 18, cy + r - 18), 150, 230, fill=(230, 255, 255, 220), width=10)
    sparkle(img, 230, 200, 70); sparkle(img, 820, 300, 48); sparkle(img, 790, 640, 36)
    save(img, "RewardOrbV45")

# ---------------------------------------------------------------- soft glow and light rays (white, tinted in Unity)
def glow_sprite():
    g = rgrad([(0, (255, 255, 255, 255)), (.35, (255, 255, 255, 150)), (1, (255, 255, 255, 0))], (512, 512), 512)
    save(g, "RewardGlowV45")

def rays_sprite():
    img = blank(); m = mask(); d = ImageDraw.Draw(m)
    for i in range(16):
        a0 = math.radians(i * 22.5 - 4); a1 = math.radians(i * 22.5 + 4)
        d.polygon([(512, 512), (512 + math.cos(a0) * 720, 512 + math.sin(a0) * 720), (512 + math.cos(a1) * 720, 512 + math.sin(a1) * 720)], fill=255)
    fade = rgrad([(0, (255, 255, 255, 255)), (.25, (255, 255, 255, 200)), (1, (255, 255, 255, 0))], (512, 512), 512).getchannel("A")
    m = ImageChops.multiply(m.filter(ImageFilter.GaussianBlur(10)), fade)
    paint(img, m, (255, 255, 255, 255))
    save(img, "RewardRaysV45")

ONLY = sys.argv[2] if len(sys.argv) > 2 else None
for key, fn in (("gold", gold_pile), ("gem", ruby), ("crown", crown), ("orb", orb), ("glow", glow_sprite), ("rays", rays_sprite)):
    if ONLY in (None, key): fn()
print("ok")
