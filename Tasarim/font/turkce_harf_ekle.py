# Fredoka'da olmayan Türkçe harfleri (Ş ş Ğ ğ İ) fontun KENDİ parçalarından kurup ekler: s + ¸, g + ˘, I + ˙
# Fredoka SIL Open Font License 1.1 ile dağıtılır; değiştirmeye izin verir. Orijinal dosya bozulmadan bu klasörde durur.
# Kullanım: python turkce_harf_ekle.py Fredoka-Regular_orijinal.ttf cikti.ttf
import struct
import sys

veri = open(sys.argv[1], 'rb').read()
adet = struct.unpack('>H', veri[4:6])[0]
tablo = {}
for i in range(adet):
    ad, _, yer, boy = struct.unpack('>4sIII', veri[12 + 16 * i:28 + 16 * i])
    tablo[ad.decode()] = bytearray(veri[yer:yer + boy])

# --- Harf -> glif numarası (cmap, biçim 4) ---
cmap = tablo['cmap']
harfler = {}
for i in range(struct.unpack('>H', cmap[2:4])[0]):
    f = struct.unpack('>I', cmap[8 + 8 * i:12 + 8 * i])[0]
    n = struct.unpack('>H', cmap[f + 6:f + 8])[0] // 2
    oku = lambda bas, tip: struct.unpack('>%d%s' % (n, tip), cmap[bas:bas + 2 * n])
    son, ilk = oku(f + 14, 'H'), oku(f + 16 + 2 * n, 'H')
    fark, uzak = oku(f + 16 + 4 * n, 'h'), oku(f + 16 + 6 * n, 'H')
    for p in range(n):
        for u in range(ilk[p], son[p] + 1):
            if u == 0xFFFF:
                continue
            g = u
            if uzak[p]:
                q = f + 16 + 6 * n + 2 * p + uzak[p] + 2 * (u - ilk[p])
                g = struct.unpack('>H', cmap[q:q + 2])[0]
                if g == 0:
                    continue
            g = (g + fark[p]) & 0xFFFF
            if g:
                harfler[u] = g

# --- Glif kutuları ---
glif_sayisi = struct.unpack('>H', tablo['maxp'][4:6])[0]
assert struct.unpack('>h', tablo['head'][50:52])[0] == 0, 'loca kısa biçimde olmalı'
loca = [2 * x for x in struct.unpack('>%dH' % (glif_sayisi + 1), tablo['loca'][:2 * (glif_sayisi + 1)])]
olcu_sayisi = struct.unpack('>H', tablo['hhea'][34:36])[0]
assert olcu_sayisi == glif_sayisi


def kutu(harf):
    b = loca[harfler[ord(harf)]]
    return struct.unpack('>4h', tablo['glyf'][b + 2:b + 10])  # xMin yMin xMax yMax


def genislik(harf):
    g = harfler[ord(harf)]
    return struct.unpack('>H', tablo['hmtx'][4 * g:4 * g + 2])[0]


def orta(harf):
    k = kutu(harf)
    return (k[0] + k[2]) / 2


# Ç'nin kuyruğu c'nin ortasına göre nerede ise Ş'ninki de orada. Üst işaretler büyük harfte boy farkı kadar yükselir.
kuyruk_y = kutu('ç')[1] - kutu('¸')[1]
buyuk = kutu('É')[3] - kutu('é')[3]
ustte = kutu('é')[3] - kutu('´')[3]
tarif = [
    ('ş', 's', '¸', kuyruk_y), ('Ş', 'S', '¸', kutu('Ç')[1] - kutu('¸')[1]),
    ('ğ', 'g', '˘', ustte), ('Ğ', 'G', '˘', ustte + buyuk), ('İ', 'I', '˙', ustte + buyuk - 45),
]

for harf, govde, isaret, dy in tarif:
    if ord(harf) in harfler:
        continue
    dx = round(orta(govde) - orta(isaret))
    dy = round(dy)
    a, b = kutu(govde), kutu(isaret)
    sinir = (min(a[0], b[0] + dx), min(a[1], b[1] + dy), max(a[2], b[2] + dx), max(a[3], b[3] + dy))
    glif = struct.pack('>h4h', -1, *sinir)
    glif += struct.pack('>HHhh', 0x0227, harfler[ord(govde)], 0, 0)    # gövde; devamı var; ölçüsü bunun
    glif += struct.pack('>HHhh', 0x0003, harfler[ord(isaret)], dx, dy)  # işaret
    while len(tablo['glyf']) % 4:
        tablo['glyf'] += b'\0'
    loca[-1] = len(tablo['glyf'])
    tablo['glyf'] += glif
    while len(tablo['glyf']) % 4:
        tablo['glyf'] += b'\0'
    loca.append(len(tablo['glyf']))
    tablo['hmtx'] += struct.pack('>Hh', genislik(govde), sinir[0])
    harfler[ord(harf)] = glif_sayisi
    glif_sayisi += 1
    print(harf.encode('unicode_escape').decode(), 'eklendi', sinir)

# --- Tabloları yeni sayıya göre yaz ---
tablo['loca'] = bytearray(struct.pack('>%dH' % len(loca), *[x // 2 for x in loca]))
tablo['maxp'][4:6] = struct.pack('>H', glif_sayisi)
bilesen, derinlik = struct.unpack('>HH', tablo['maxp'][28:32])
tablo['maxp'][28:32] = struct.pack('>HH', max(bilesen, 2), derinlik + 1)
tablo['hhea'][34:36] = struct.pack('>H', glif_sayisi)
tablo['post'] = bytearray(struct.pack('>I', 0x00030000)) + tablo['post'][4:32]  # glif adları olmadan

parcalar = []
for u in sorted(harfler):
    if parcalar and u == parcalar[-1][1] + 1 and harfler[u] - u == parcalar[-1][2]:
        parcalar[-1][1] = u
    else:
        parcalar.append([u, u, harfler[u] - u])
parcalar.append([0xFFFF, 0xFFFF, 1])
n = len(parcalar)
us = 1
while us * 2 <= n:
    us *= 2
govde = struct.pack('>4H', n * 2, us * 2, us.bit_length() - 1, (n - us) * 2)
govde += struct.pack('>%dH' % n, *[p[1] for p in parcalar]) + b'\0\0'
govde += struct.pack('>%dH' % n, *[p[0] for p in parcalar])
govde += struct.pack('>%dH' % n, *[p[2] & 0xFFFF for p in parcalar])
govde += b'\0\0' * n
govde = struct.pack('>3H', 4, len(govde) + 6, 0) + govde
tablo['cmap'] = bytearray(struct.pack('>HH', 0, 2) + struct.pack('>HHI', 0, 3, 20) + struct.pack('>HHI', 3, 1, 20) + govde)


def toplam(b):
    b = bytes(b) + b'\0' * (-len(b) % 4)
    return sum(struct.unpack('>%dI' % (len(b) // 4), b)) & 0xFFFFFFFF


tablo['head'][8:12] = b'\0' * 4
bas, govde, yer = veri[:12], b'', 12 + 16 * len(tablo)
satirlar = b''
for ad in sorted(tablo):
    b = bytes(tablo[ad])
    satirlar += struct.pack('>4sIII', ad.encode(), toplam(b), yer + len(govde), len(b))
    if ad == 'head':
        head_yeri = yer + len(govde)
    govde += b + b'\0' * (-len(b) % 4)
dosya = bytearray(bas + satirlar + govde)
dosya[head_yeri + 8:head_yeri + 12] = struct.pack('>I', (0xB1B0AFBA - toplam(dosya)) & 0xFFFFFFFF)
open(sys.argv[2], 'wb').write(dosya)
print('glif:', glif_sayisi)
