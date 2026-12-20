"""Şekil 2.1 – RouteOpt kullanım senaryosu diyagramı (UML Use Case).

PlantUML yerleşim motorları (Smetana/ELK) aktörleri sistem sınırının iki yanına dağıtmaya ve
bağlantıları elips sınırlarında sonlandırmaya izin vermediği için bu diyagram, aynı geometriden
SVG ve 300 DPI PNG üreten bu betikle çizilir.

Aktör–rol eşlemesi PermissionCatalog.cs içindeki varsayılan rol izinlerinden doğrulanmıştır:
  UC-004 Optimizations.Execute: Admin, WarehouseManager, Researcher
  UC-005 Optimizations.View:    Admin, WarehouseManager, Researcher, Viewer
  Picker rolünde Optimizations.View yoktur (UC-006 kısmen).
  Admin 32 iznin tamamına sahiptir; okunabilirlik için yalnızca UC-009 ilişkisi çizilmiştir.

Kullanım (depo kök dizininden):  python diagrams/final/sources/uc_routeopt.py
Gereksinimler: Python 3.10+, Pillow; Windows Arial yazı tipi (arial.ttf, arialbd.ttf, ariali.ttf).
"""
import math
import os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
OUT_SVG = os.path.join(HERE, '..', 'svg', 'uc_routeopt.svg')
OUT_PNG = os.path.join(HERE, '..', 'png', 'uc_routeopt.png')
FONT_DIR = os.path.join(os.environ.get('WINDIR', r'C:\Windows'), 'Fonts')

DPI = 300
PT = 10.0                 # yazı boyutu (pt)
LINE_H = 0.43             # satır yüksekliği (cm)
STROKE_CM = 0.025         # çizgi kalınlığı (cm)
W_CM = 15.5

# ---------------------------------------------------------------- model
# (kimlik, satırlar, gerçekleştirilmedi mi)
USE_CASES = [
    ('UC1',  ['UC-001 Depo yerleşimi', 'oluşturma [G]'], False),
    ('UC10', ['UC-010 Depo yerleşimi düzenleme', 've doğrulama [G]'], False),
    ('UC2',  ['UC-002 Ürün ve toplama', 'noktası tanımlama [G]'], False),
    ('UC3',  ['UC-003 Sipariş', 'oluşturma [G]'], False),
    ('UC11', ['UC-011 Ürün ve sipariş', 'güncelleme [G]'], False),
    ('UC4',  ['UC-004 Sipariş için rota', 'hesaplama [G+D]'], False),
    ('UC5',  ['UC-005 Optimizasyon sonuçlarını', 'karşılaştırma [G+D]'], False),
    ('UC6',  ['UC-006 Depo haritasında', 'güzergâh görüntüleme [K]'], False),
    ('UC7',  ['UC-007 Deney senaryosu', 'çalıştırma [Y]'], True),
    ('UC12', ['UC-012 Kayıtlı deneyleri toplu', 'çalıştırma ve inceleme [Y]'], True),
    ('UC13', ['UC-013 Sonuçları dışa', 'aktarma [Y]'], True),
    ('UC9',  ['UC-009 Kullanıcı ve', 'rol yönetimi [G]'], False),
    ('UC8',  ['UC-008 Sisteme giriş', 've çıkış [G+D]'], False),
]
ROW0, ROW_STEP = 2.0, 1.38
RECT_L, RECT_R, RECT_T = 2.9, 12.0, 0.45
COL_X = (RECT_L + RECT_R) / 2
RECT_B = ROW0 + ROW_STEP * (len(USE_CASES) - 1) + 0.85

def row_y(uc_id):
    return ROW0 + ROW_STEP * [u[0] for u in USE_CASES].index(uc_id)

LEFT_X, RIGHT_X = 1.45, 13.75
ACTORS = {
    # kimlik: (x, y, etiket satırları, taraf, soyut mu)
    'DY': (LEFT_X, row_y('UC2') + 0.71, ['Depo', 'Yöneticisi'], 'L', False),
    'AR': (LEFT_X, row_y('UC12'), ['Araştırmacı'], 'L', False),
    'GO': (RIGHT_X, row_y('UC5') - 0.3, ['Görüntüleyici'], 'R', False),
    'TP': (RIGHT_X, row_y('UC6') + 1.9, ['Sipariş Toplama', 'Personeli'], 'R', False),
    'SY': (RIGHT_X, row_y('UC9') + 0.3, ['Sistem', 'Yöneticisi'], 'R', False),
}
KUL = (COL_X, RECT_B + 1.6, ['Kullanıcı (soyut)'], 'B', True)

ASSOC = [
    ('DY', 'UC1'), ('DY', 'UC10'), ('DY', 'UC2'), ('DY', 'UC3'), ('DY', 'UC11'),
    ('DY', 'UC4'), ('DY', 'UC5'),
    ('AR', 'UC4'), ('AR', 'UC5'), ('AR', 'UC7'), ('AR', 'UC12'), ('AR', 'UC13'),
    ('GO', 'UC5'), ('TP', 'UC6'), ('SY', 'UC9'),
]
LEGEND = ['G = gerçekleştirildi, G+D = gerçekleştirildi ve doğrulandı,',
          'K = kısmen, Y = gerçekleştirilmedi (kesik çizgili)']

# ---------------------------------------------------------------- ölçüm
def font(style=''):
    name = {'': 'arial.ttf', 'b': 'arialbd.ttf', 'i': 'ariali.ttf'}[style]
    return ImageFont.truetype(os.path.join(FONT_DIR, name), round(PT / 72 * DPI))

F = {s: font(s) for s in ('', 'b', 'i')}
def px(cm): return cm / 2.54 * DPI
def text_w_cm(t, style=''): return F[style].getlength(t) / DPI * 2.54

# Tüm elipsler aynı boyuttadır: bağlantılar elipslerin en sol/en sağ noktasında sonlanır ve
# hiçbir bağlantı başka bir elipsin içinden geçmez.
ELL_B = 0.62
_tw = max(text_w_cm(l) for _, lines, _ in USE_CASES for l in lines)
ELL_A = (_tw / 2) / math.sqrt(1 - (LINE_H / ELL_B) ** 2) + 0.1
ELLIPSES = {uc: (COL_X, row_y(uc), ELL_A, ELL_B, dashed) for uc, lines, dashed in USE_CASES}

H_CM = KUL[1] + 1.55 + 0.35 + len(LEGEND) * LINE_H + 0.3

def ellipse_point(uc, toward):
    cx, cy, a, b, _ = ELLIPSES[uc]
    if abs(toward[0] - cx) > a:          # yandaki aktör: en sol/en sağ nokta
        return (cx - a, cy) if toward[0] < cx else (cx + a, cy)
    return (cx, cy + b) if toward[1] > cy else (cx, cy - b)

def hand(actor_id, side):
    x, y = ACTORS[actor_id][:2]
    return (x + 0.38, y - 0.12) if side == 'R' else (x - 0.38, y - 0.12)

# ---------------------------------------------------------------- çizim komutları
cmds = []  # ('line', pts, dashed) ('ellipse', cx, cy, a, b, dashed) ('circle', cx, cy, r)
           # ('poly', pts) ('rect', x0, y0, x1, y1) ('text', x, y, s, anchor, style)

def actor(x, y, label, italic=False):
    cmds.append(('circle', x, y - 0.62, 0.2))
    cmds.append(('line', [(x, y - 0.42), (x, y + 0.2)], False))
    cmds.append(('line', [(x - 0.38, y - 0.12), (x + 0.38, y - 0.12)], False))
    cmds.append(('line', [(x, y + 0.2), (x - 0.3, y + 0.68)], False))
    cmds.append(('line', [(x, y + 0.2), (x + 0.3, y + 0.68)], False))
    for i, l in enumerate(label):
        cmds.append(('text', x, y + 1.05 + i * LINE_H, l, 'middle', 'i' if italic else ''))

def hollow_triangle(tip, direction):
    dx, dy = direction
    L, Wd = 0.32, 0.17
    bx, by = tip[0] - dx * L, tip[1] - dy * L
    nx, ny = -dy, dx
    cmds.append(('poly', [tip, (bx + nx * Wd, by + ny * Wd), (bx - nx * Wd, by - ny * Wd)]))
    return bx, by

cmds.append(('rect', RECT_L, RECT_T, RECT_R, RECT_B))
cmds.append(('text', COL_X, RECT_T + 0.45, 'RouteOpt', 'middle', 'b'))

for uc, lines, dashed in USE_CASES:
    cx, cy, a, b, _ = ELLIPSES[uc]
    cmds.append(('ellipse', cx, cy, a, b, dashed))
    top = cy - (len(lines) - 1) * LINE_H / 2
    for i, l in enumerate(lines):
        cmds.append(('text', cx, top + i * LINE_H, l, 'middle', ''))

for aid, (x, y, label, side, abstract) in ACTORS.items():
    actor(x, y, label)
actor(KUL[0], KUL[1], KUL[2], italic=True)

for aid, uc in ASSOC:
    side = ACTORS[aid][3]
    start = hand(aid, 'R' if side == 'L' else 'L')
    cmds.append(('line', [start, ellipse_point(uc, start)], False))

# UC-008 – Kullanıcı (soyut) ilişkisi
kx, ky = KUL[0], KUL[1]
cmds.append(('line', [(kx, ky - 0.82), ellipse_point('UC8', (kx, ky - 0.82))], False))

# Genelleme: her iki taraftaki aktörler ortak bir hat üzerinden soyut Kullanıcı aktörüne
BUS_L, BUS_R = 0.3, W_CM - 0.3
bus_y = ky - 0.12
for side, bus_x, tip_x, d in (('L', BUS_L, kx - 0.42, (1, 0)), ('R', BUS_R, kx + 0.42, (-1, 0))):
    members = [a for a in ACTORS if ACTORS[a][3] == side]
    top_y = min(ACTORS[a][1] for a in members) - 0.12
    for a in members:
        cmds.append(('line', [hand(a, side), (bus_x, ACTORS[a][1] - 0.12)], False))
    base = hollow_triangle((tip_x, bus_y), d)
    cmds.append(('line', [(bus_x, top_y), (bus_x, bus_y), base], False))

for i, l in enumerate(LEGEND):
    cmds.append(('text', BUS_L, KUL[1] + 1.55 + 0.35 + i * LINE_H, l, 'start', ''))

# ---------------------------------------------------------------- PNG
img = Image.new('RGB', (round(px(W_CM)), round(px(H_CM))), 'white')
dr = ImageDraw.Draw(img)
SW = max(2, round(px(STROKE_CM)))

def P(p): return (px(p[0]), px(p[1]))

def dashed_polyline(pts, on=0.18, off=0.12):
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        L = math.hypot(x1 - x0, y1 - y0); t = 0.0
        while t < L:
            t2 = min(t + on, L)
            dr.line([P((x0 + (x1 - x0) * t / L, y0 + (y1 - y0) * t / L)),
                     P((x0 + (x1 - x0) * t2 / L, y0 + (y1 - y0) * t2 / L))], fill='black', width=SW)
            t = t2 + off

for c in cmds:
    k = c[0]
    if k == 'line':
        if c[2]: dashed_polyline(c[1])
        else: dr.line([P(p) for p in c[1]], fill='black', width=SW, joint='curve')
    elif k == 'ellipse':
        _, cx, cy, a, b, dashed = c
        if dashed:
            box = [px(cx - a), px(cy - b), px(cx + a), px(cy + b)]
            for start in range(0, 360, 10):
                dr.arc(box, start, start + 6, fill='black', width=SW)
        else:
            dr.ellipse([px(cx - a), px(cy - b), px(cx + a), px(cy + b)], outline='black', width=SW)
    elif k == 'circle':
        _, cx, cy, r = c
        dr.ellipse([px(cx - r), px(cy - r), px(cx + r), px(cy + r)], outline='black', width=SW)
    elif k == 'poly':
        dr.polygon([P(p) for p in c[1]], fill='white', outline='black', width=SW)
    elif k == 'rect':
        _, x0, y0, x1, y1 = c
        dr.rectangle([px(x0), px(y0), px(x1), px(y1)], outline='black', width=SW)
    elif k == 'text':
        _, x, y, s, anchor, style = c
        dr.text((px(x), px(y)), s, font=F[style], fill='black', anchor='mm' if anchor == 'middle' else 'lm')

img.save(OUT_PNG, dpi=(DPI, DPI))

# ---------------------------------------------------------------- SVG (96 px = 2,54 cm)
def S(v): return round(v / 2.54 * 96, 2)
fs = round(PT / 72 * 96, 2)
out = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W_CM}cm" height="{round(H_CM, 2)}cm" '
       f'viewBox="0 0 {S(W_CM)} {S(H_CM)}" style="background:#FFFFFF">',
       f'<rect width="100%" height="100%" fill="#FFFFFF"/>',
       f'<g fill="none" stroke="#000000" stroke-width="{S(STROKE_CM)}" font-family="Arial, Helvetica, sans-serif">']
for c in cmds:
    k = c[0]
    if k == 'line':
        pts = ' '.join(f'{S(x)},{S(y)}' for x, y in c[1])
        dash = ' stroke-dasharray="6.8,4.5"' if c[2] else ''
        out.append(f'<polyline points="{pts}"{dash}/>')
    elif k == 'ellipse':
        _, cx, cy, a, b, dashed = c
        dash = ' stroke-dasharray="6,4"' if dashed else ''
        out.append(f'<ellipse cx="{S(cx)}" cy="{S(cy)}" rx="{S(a)}" ry="{S(b)}"{dash}/>')
    elif k == 'circle':
        _, cx, cy, r = c
        out.append(f'<circle cx="{S(cx)}" cy="{S(cy)}" r="{S(r)}"/>')
    elif k == 'poly':
        pts = ' '.join(f'{S(x)},{S(y)}' for x, y in c[1])
        out.append(f'<polygon points="{pts}" fill="#FFFFFF"/>')
    elif k == 'rect':
        _, x0, y0, x1, y1 = c
        out.append(f'<rect x="{S(x0)}" y="{S(y0)}" width="{S(x1 - x0)}" height="{S(y1 - y0)}"/>')
    elif k == 'text':
        _, x, y, s, anchor, style = c
        extra = ' font-weight="bold"' if style == 'b' else (' font-style="italic"' if style == 'i' else '')
        s = s.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;')
        out.append(f'<text x="{S(x)}" y="{S(y)}" font-size="{fs}" text-anchor="{anchor}" '
                   f'dominant-baseline="central" fill="#000000" stroke="none"{extra}>{s}</text>')
out.append('</g></svg>')
with open(OUT_SVG, 'w', encoding='utf-8') as fh:
    fh.write('\n'.join(out))
print('OK uc_routeopt', f'{W_CM}x{H_CM:.1f} cm')
