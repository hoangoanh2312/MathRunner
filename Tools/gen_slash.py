"""Pixel-art slash effect for MathRunner V40 (faces RIGHT; flipped in code).
Canvas = PlayerController slash box: 1.30 x 1.70 units at 100 px/unit, built on
a 3-px grid to match the Pirate Cat sprite's chunky pixels."""
import math, sys
from PIL import Image, ImageDraw
OUT = sys.argv[1] if len(sys.argv) > 1 else "."
G = 3                         # pixel-art grid
W, H = 132, 171               # final px  (1.32 x 1.71 units)
w, h = W // G, H // G         # 44 x 57 work canvas
U = 100 / G                   # work px per unit
shoulder = (-0.25, 0.80)      # box coords (x from box near edge, y from feet)

def P(x, y): return (x * U, h - y * U)

def frame(a0, a1, alpha):
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    r_out = 1.50
    for thick, col in ((0.66, (36, 104, 214)), (0.50, (84, 196, 255)), (0.30, (170, 240, 255)), (0.13, (255, 255, 255))):
        outer, inner = [], []
        n = 30
        for i in range(n + 1):
            t = i / n
            a = math.radians(a0 + (a1 - a0) * t)
            th = thick * math.sin(math.pi * (0.12 + 0.88 * t)) + 0.02
            outer.append(P(shoulder[0] + r_out * math.cos(a), shoulder[1] + r_out * math.sin(a)))
            ri = r_out - th
            inner.append(P(shoulder[0] + ri * math.cos(a), shoulder[1] + ri * math.sin(a)))
        d.polygon(outer + inner[::-1], fill=col + (int(255 * alpha),))
    for k, s in ((0.2, 1), (0.45, 1), (0.7, 2)):          # sparkles beyond the edge
        a = math.radians(a1 + (a0 - a1) * k)
        x, y = P(shoulder[0] + (r_out + 0.10) * math.cos(a), shoulder[1] + (r_out + 0.10) * math.sin(a))
        if 0 <= x < w and 0 <= y < h:
            d.rectangle([x, y, x + s - 1, y + s - 1], fill=(255, 255, 255, int(255 * alpha)))
    return img.resize((W, H), Image.NEAREST)

frames = [frame(40, 0, 1.0), frame(40, -32, 1.0), frame(-6, -32, 0.55)]
sheet = Image.new("RGBA", (W * 3, H), (0, 0, 0, 0))
for i, f in enumerate(frames): sheet.paste(f, (i * W, 0))
sheet.save(f"{OUT}/PlayerSlashV40.png", optimize=True)
print(sheet.size)
