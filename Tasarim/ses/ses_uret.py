# Oyunun bütün müzik ve seslerini sıfırdan üretir (hazır ses dosyası kullanılmaz). İki yılbaşı ezgisi telifsizdir, gerisi bu oyun için yazıldı.
# Kullanım: python ses_uret.py <çıktı klasörü>    (numpy ister)
import sys
import wave

import numpy as np

HZ = 44100
rastgele = np.random.default_rng(2026)
NOTALAR = {'C': 0, 'D': 2, 'E': 4, 'F': 5, 'G': 7, 'A': 9, 'B': 11}


def frekans(nota):  # 'A4' = 440, 'G#5'
    yarim = NOTALAR[nota[0]] + (1 if '#' in nota else 0)
    return 440.0 * 2 ** ((yarim + 12 * (int(nota[-1]) + 1) - 69) / 12)


def zaman(sure):
    return np.arange(int(sure * HZ)) / HZ


def yumusat(x, bas=0.002, son=0.01):  # baştaki ve sondaki "çıt" sesini önler
    a, b = int(bas * HZ), int(son * HZ)
    x = x.copy()
    x[:a] *= np.linspace(0, 1, a)
    x[-b:] *= np.linspace(1, 0, b)
    return x


def gurultu(sure, alt, ust):  # sadece alt-ust arası frekansları olan hışırtı; başı sonuna denk gelir (döngüye uygun)
    n = int(sure * HZ)
    f = np.fft.rfftfreq(n, 1 / HZ)
    tayf = np.fft.rfft(rastgele.standard_normal(n))
    tayf *= np.exp(-((np.log(np.maximum(f, 1)) - np.log(np.sqrt(alt * ust))) / (0.6 * np.log(ust / alt))) ** 2 * 2)
    x = np.fft.irfft(tayf, n)
    return x / np.abs(x).max()


# --- Çalgılar ---

def kutu(f, sure=1.1):  # müzik kutusu
    t = zaman(sure)
    x = np.sin(2 * np.pi * f * t) * np.exp(-3.2 * t)
    x += 0.35 * np.sin(2 * np.pi * 2 * f * t) * np.exp(-5 * t)
    x += 0.16 * np.sin(2 * np.pi * 4 * f * t) * np.exp(-9 * t)
    x += 0.10 * np.sin(2 * np.pi * 5.4 * f * t) * np.exp(-22 * t)
    return yumusat(x, 0.002, 0.05)


def tel(f, sure=0.45, sonme=9.0):  # parmakla çekilen tel (pizzicato)
    t = zaman(sure)
    x = sum(np.sin(2 * np.pi * f * k * t) / k ** 1.3 * np.exp(-(sonme + 4 * k) * t) for k in range(1, 8))
    return yumusat(x, 0.003, 0.03)


def ksilofon(f, sure=0.6):
    t = zaman(sure)
    x = np.sin(2 * np.pi * f * t) * np.exp(-8 * t) + 0.3 * np.sin(2 * np.pi * 3 * f * t) * np.exp(-18 * t)
    x += 0.12 * np.sin(2 * np.pi * 6.2 * f * t) * np.exp(-40 * t)
    return yumusat(x, 0.001, 0.03)


def yastik(fler, sure):  # arkada duran yumuşak akor
    t = zaman(sure)
    x = sum(np.sin(2 * np.pi * f * k * d * t) / k ** 2 for f in fler for k in (1, 2, 3) for d in (0.998, 1.002))
    return yumusat(x / len(fler), 0.18, 0.25)


def nefes(f, sure):  # ıslığa benzer yumuşak ezgi sesi
    t = zaman(sure)
    titreme = 1 + 0.004 * np.sin(2 * np.pi * 5.5 * t) * np.minimum(1, t / 0.2)
    evre = 2 * np.pi * np.cumsum(f * titreme) / HZ
    return yumusat(np.sin(evre) + 0.18 * np.sin(2 * evre) + 0.05 * np.sin(3 * evre), 0.02, 0.06)


CINGIRAK = [5230, 6170, 7310, 8460, 9630]


def cingirak(guc=1.0):  # kızak çıngırağı
    t = zaman(0.16)
    x = sum(np.sin(2 * np.pi * f * t + i) for i, f in enumerate(CINGIRAK)) / 5 * np.exp(-26 * t)
    return yumusat((x + 0.5 * gurultu(0.16, 5000, 11000) * np.exp(-34 * t)) * guc, 0.002, 0.02)


def tahta(f=950, sure=0.09):
    t = zaman(sure)
    return yumusat(np.sin(2 * np.pi * f * t) * np.exp(-55 * t) + 0.5 * np.sin(2 * np.pi * 1.48 * f * t) * np.exp(-80 * t), 0.001, 0.01)


def davul():
    t = zaman(0.2)
    return yumusat(np.sin(2 * np.pi * (55 * t + 45 * (1 - np.exp(-30 * t)) / 30)) * np.exp(-16 * t), 0.002, 0.03)


# --- Karıştırma ve yazma ---

class Parca:  # döngü: sona taşan ses başa eklenir, tekrar ederken kesilme duyulmaz
    def __init__(self, sure, dongu=False):
        self.x = np.zeros(int(round(sure * HZ)))
        self.dongu = dongu

    def ekle(self, an, ses, guc=1.0):
        i = int(round(an * HZ))
        if self.dongu:
            yer = (i + np.arange(len(ses))) % len(self.x)
            np.add.at(self.x, yer, ses * guc)
        else:
            ses = ses[:len(self.x) - i]
            self.x[i:i + len(ses)] += ses * guc


def yaz(ad, x, tepe):
    x = np.asarray(x) * tepe / np.abs(x).max()
    with wave.open(sys.argv[1] + '/' + ad + '.wav', 'wb') as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(HZ)
        w.writeframes((x * 32767).astype('<i2').tobytes())
    print('%-12s %5.2f sn  tepe %.2f  ortalama %.3f' % (ad, len(x) / HZ, np.abs(x).max(), np.sqrt(np.mean(x ** 2))))


AKOR = {
    'C': ('C3', 'G3', ['C4', 'E4', 'G4']), 'Am': ('A2', 'E3', ['A3', 'C4', 'E4']), 'F': ('F2', 'C3', ['A3', 'C4', 'F4']),
    'G': ('G2', 'D3', ['B3', 'D4', 'G4']), 'Dm': ('D3', 'A2', ['A3', 'D4', 'F4']), 'E': ('E2', 'B2', ['G#3', 'B3', 'E4']),
    'D': ('D3', 'A2', ['A3', 'D4', 'F#4']),
}


def ezgi(metin):  # "E5:2 G5:1 | ..."  -> [(vuruş, nota, uzunluk)]; "-" = sus
    an, sonuc = 0.0, []
    for parca in metin.replace('|', ' ').split():
        nota, uzunluk = parca.split(':')
        if nota != '-':
            sonuc.append((an, nota, float(uzunluk)))
        an += float(uzunluk)
    return sonuc, an


def muzik_menu():  # 3/4 müzik kutusu. Ezgi: "We Wish You a Merry Christmas" (geleneksel, telifsiz); düzenleme bu oyuna ait
    kita = '''C5:1 C5:.5 D5:.5 C5:.5 B4:.5 | A4:1 A4:1 A4:1 | D5:1 D5:.5 E5:.5 D5:.5 C5:.5 | B4:1 G4:1 G4:1 |
              E5:1 E5:.5 F5:.5 E5:.5 D5:.5 | C5:1 A4:1 G4:.5 G4:.5 | A4:1 D5:1 B4:1 | C5:2 G4:1 | '''
    nakarat = '''C5:1 C5:1 C5:1 | B4:2 B4:1 | C5:1 B4:1 A4:1 | G4:2 D5:1 |
                 E5:1 D5:1 C5:1 | G5:1 G4:1 G4:.5 G4:.5 | A4:1 D5:1 B4:1 | C5:2 G4:1 | '''
    ez, vurus = ezgi(kita + nakarat + kita)
    kita_akor, nakarat_akor = 'C F D G E Am Dm/G C ', 'C G D G C C Dm/G C '  # "Dm/G": son vuruşta G
    akorlar = (kita_akor + nakarat_akor + kita_akor).split()
    assert vurus == 3 * len(akorlar)
    v = 60 / 112
    p = Parca(vurus * v, True)
    for an, nota, _ in ez:
        son_kita = an >= 48
        p.ekle(an * v, kutu(frekans(nota) * 2, 1.4), 0.30 if son_kita else 0.12)
        p.ekle(an * v, kutu(frekans(nota), 1.6), 0.40 if son_kita else 0.55)
    for i, a in enumerate(akorlar):
        an = 3 * i * v
        ilk, _, ikinci = a.partition('/')
        p.ekle(an, tel(frekans(AKOR[ilk][0]), 1.2, 3), 0.40)
        for akor, bas, uzunluk in ([(ilk, 0, 2), (ikinci, 2, 1)] if ikinci else [(ilk, 0, 3)]):
            p.ekle(an + bas * v, yastik([frekans(n) for n in AKOR[akor][2]], uzunluk * v + 0.2), 0.11)
        for j in (1, 2):
            ust = AKOR[ikinci if ikinci and j == 2 else ilk][2]
            p.ekle(an + j * v, kutu(frekans(ust[j]), 0.9), 0.14)
        for j in range(3):
            p.ekle(an + j * v, cingirak(), 0.07 if j == 0 else 0.035)
    return p.x


def muzik_oyun():  # 4/4, parmak ucunda yürür gibi. Önce oyunun kendi ezgisi, sonra "Jingle Bells" nakaratı (Pierpont 1857, telifsiz)
    ez, vurus = ezgi('''G4:1 C5:1 E5:1 C5:1 | D5:.5 E5:.5 D5:.5 C5:.5 G4:2 | A4:1 C5:1 F5:1 A5:1 | G5:1.5 F5:.5 D5:2 |
                        E5:1 G5:1 E5:1 C5:1 | A4:1 C5:1 E5:2 | F5:1 E5:1 D5:1 A4:1 | B4:1 D5:1 G4:2 |
                        G4:1 C5:1 E5:1 C5:1 | D5:.5 E5:.5 D5:.5 C5:.5 G4:2 | A4:1 C5:1 F5:1 A5:1 | G5:1.5 F5:.5 D5:2 |
                        E5:1 G5:1 C6:1 G5:1 | A5:1 E5:1 C5:2 | F5:1 D5:1 B4:1 D5:1 | C5:2 -:2 |
                        E5:1 E5:1 E5:2 | E5:1 E5:1 E5:2 | E5:1 G5:1 C5:1.5 D5:.5 | E5:4 |
                        F5:1 F5:1 F5:1.5 F5:.5 | F5:1 E5:1 E5:1 E5:.5 E5:.5 | E5:1 D5:1 D5:1 E5:1 | D5:2 G5:2 |
                        E5:1 E5:1 E5:2 | E5:1 E5:1 E5:2 | E5:1 G5:1 C5:1.5 D5:.5 | E5:4 |
                        F5:1 F5:1 F5:1.5 F5:.5 | F5:1 E5:1 E5:1 E5:.5 E5:.5 | G5:1 G5:1 F5:1 D5:1 | C5:2 -:2''')
    akorlar = 'C C F G C Am Dm G C C F G C Am G C  C C C C F C G G C C C C F C G C'.split()
    assert vurus == 4 * len(akorlar)
    v = 60 / 152
    p = Parca(2 * vurus * v, True)
    for tur in (0, 1):  # ikinci turda ezgi yumuşak ıslığa geçer, hep aynı şey çalmasın
        ilk = tur * vurus * v
        for an, nota, uzunluk in ez:
            f = frekans(nota)
            nakarat = an >= 64
            p.ekle(ilk + an * v, tel(f, 0.5, 5), 0.20 if nakarat else 0.40)
            p.ekle(ilk + an * v, kutu(f, 1.0), 0.40 if nakarat else 0.14)
            if tur == 1:
                p.ekle(ilk + an * v, nefes(f, max(0.16, uzunluk * v * 0.85)), 0.13)
        for i, a in enumerate(akorlar):
            kok, besli, ust = AKOR[a]
            an = ilk + 4 * i * v
            nakarat = i % 32 >= 16
            p.ekle(an, tel(frekans(kok), 0.5, 4), 0.42)
            p.ekle(an + 2 * v, tel(frekans(besli), 0.5, 4), 0.34)
            for j in (1, 3):
                for n in ust:
                    p.ekle(an + j * v, tel(frekans(n), 0.22, 14), 0.10)
            for j in (0, 2):
                p.ekle(an + j * v, davul(), 0.16)
            for j in range(4):  # kızak çıngırağı: nakaratta belirgin
                p.ekle(an + j * v, cingirak(), 0.13 if nakarat else 0.06)
                if nakarat:
                    p.ekle(an + (j + 0.5) * v, cingirak(), 0.05)
    return p.x

def dizi(notalar, aralik, calgi, son=0.8):  # notaları arka arkaya çalar
    p = Parca(aralik * (len(notalar) - 1) + son)
    for i, n in enumerate(notalar):
        for tek in n.split('+'):
            p.ekle(i * aralik, calgi(frekans(tek), son))
    return yumusat(p.x, 0.001, 0.05)


def seviye():  # bölüm kazanıldı
    p = Parca(2.4)
    for an, notalar, sure in [(0, 'G4 C5', .16), (.16, 'C5 E5', .16), (.32, 'E5 G5', .16), (.48, 'G5 C6', .34), (.84, 'F5 A5', .16), (1.0, 'G5 C6 E6', 1.2)]:
        for n in notalar.split():
            p.ekle(an, nefes(frekans(n), sure), 0.30 * np.minimum(1, 1))
            p.ekle(an, kutu(frekans(n), 1.2), 0.35)
    for i in range(10):
        p.ekle(1.0 + i * 0.09, cingirak(), 0.25 * (1 - i / 12))
    x = p.x
    x[int(1.6 * HZ):] *= np.linspace(1, 0, len(x) - int(1.6 * HZ))
    return x


def kaybetti():  # iç çeker gibi inen dört nota
    p = Parca(1.7)
    for i, n in enumerate(['G4', 'F#4', 'F4', 'E4']):
        p.ekle(i * 0.27, nefes(frekans(n), 0.24 if i < 3 else 0.75), 0.5)
        p.ekle(i * 0.27, tel(frekans(n) / 2, 0.4, 5), 0.4)
    return yumusat(p.x, 0.002, 0.2)


def tuba(f, sure):  # kalın, tombul üflemeli: Noel Baba'nın adımları
    t = zaman(sure)
    evre = 2 * np.pi * f * t
    x = sum(np.sin(k * evre) / k ** 1.5 for k in range(1, 9))
    return yumusat(x * (0.55 + 0.45 * np.exp(-9 * t)), 0.018, 0.06)


NOEL_BAKAR = 2.0  # NoelBaba.cs'deki uyariSuresi ile aynı olmalı: müzik tam bu anda "durur"


def uyari():  # Noel Baba'nın müziği: 2 sn yürüyüş (tuba adımları + çıngırak), bakınca "dan!", sonra parmak ucunda bekleyiş
    p = Parca(5.4)
    for i, n in enumerate(['C3', 'G2', 'C3', 'G2', 'C3', 'D3', 'E3', 'F#3']):
        p.ekle(i * 0.25, tuba(frekans(n), 0.20), 0.55 + 0.03 * i)
    for an, n, s in [(0, 'E4', .22), (.25, 'E4', .22), (.5, 'G4', .45), (1.0, 'E4', .22), (1.25, 'G4', .22), (1.5, 'A4', .22), (1.75, 'B4', .22)]:
        p.ekle(an, nefes(frekans(n), s), 0.40)
        p.ekle(an, kutu(frekans(n) * 2, 0.7), 0.40)
    for i in range(16):
        p.ekle(i * 0.125, cingirak(), (0.34 if i % 2 == 0 else 0.18) * (0.6 + 0.4 * i / 15))
    for n in ('G2', 'G3', 'B3', 'D4', 'F4'):  # çözülmeyen akor: "kıpırdama!"
        p.ekle(NOEL_BAKAR, tuba(frekans(n), 0.55), 0.34)
    p.ekle(NOEL_BAKAR, cingirak(), 0.5)
    bekleyis = ['C3', 'D#3', 'G3', 'D#3', 'C3', 'D#3', 'F#3', 'D#3', 'C3', 'D#3']
    for i, n in enumerate(bekleyis):
        an = NOEL_BAKAR + 0.7 + i * 0.25
        p.ekle(an, tel(frekans(n) * 2, 0.22, 12), 0.34)
        p.ekle(an, tahta(1100 if i % 2 == 0 else 900), 0.10)
    return yumusat(p.x, 0.002, 0.15)

def yakalandi():  # "dı-dınn": şaşkın, korkutmayan iki vuruş
    p = Parca(0.9)
    for an, f, s in [(0, 311, 0.14), (0.16, 220, 0.6)]:
        t = zaman(s)
        evre = 2 * np.pi * np.cumsum(f * (1 + 0.03 * np.sin(2 * np.pi * 9 * t)) * np.exp(-0.25 * t)) / HZ
        x = sum(np.sin(k * evre) / k ** 1.4 for k in range(1, 7)) * np.exp(-3.5 * t)
        p.ekle(an, yumusat(x, 0.004, 0.05))
        p.ekle(an, davul(), 1.2)
    return yumusat(p.x, 0.002, 0.05)


def olmadi():
    p = Parca(0.34)
    for an, f in [(0, 233), (0.13, 196)]:
        p.ekle(an, tel(f, 0.2, 10))
        p.ekle(an, nefes(f, 0.11), 0.5)
    return p.x


def kurabiye():  # Noel Baba 1 saniyede yerine gelir, sonra ısırır
    p = Parca(4.2)
    for an in (1.0, 1.45, 1.95, 2.55, 3.1, 3.7):
        for k in range(5):
            s = 0.035 + 0.02 * rastgele.random()
            x = gurultu(s, 900, 4200) * np.exp(-60 * zaman(s))[:int(s * HZ)]
            p.ekle(an + k * 0.032 + 0.008 * rastgele.random(), yumusat(x, 0.001, 0.008), 0.9 - 0.12 * k)
    return p.x


def dugme():
    t = zaman(0.09)
    return yumusat(np.sin(2 * np.pi * (560 * t + 2200 * t ** 2)) * np.exp(-28 * t), 0.002, 0.02)


def tik():  # dikiş, kapak
    x = tahta(1250, 0.14)
    return x + 0.35 * kutu(2093, 0.14)


def tak():  # vagon, pil, fiyonk yerine oturdu
    p = Parca(0.28)
    p.ekle(0, tahta(420, 0.16), 1.0)
    p.ekle(0, davul(), 0.5)
    p.ekle(0.045, tahta(1500, 0.06), 0.45)
    p.ekle(0.05, kutu(1047, 0.2), 0.25)
    return p.x


def surtme():  # döngü: fırça ve bez
    n = 0.8
    return gurultu(n, 1400, 5200) * (0.62 + 0.38 * np.sin(2 * np.pi * 5 / n * zaman(n)))


def pamuk():  # döngü: doldurma; oyun gösterge yükseldikçe tizleştirir
    n = 1.0
    t = zaman(n)
    return (0.8 * np.sin(2 * np.pi * 220 * t) + 0.25 * np.sin(2 * np.pi * 440 * t)) * (0.75 + 0.25 * np.sin(2 * np.pi * 8 * t)) + 0.35 * gurultu(n, 500, 2000)


def kurma():  # yayın tek dişi
    p = Parca(0.07)
    p.ekle(0, tahta(2100, 0.03), 0.8)
    p.ekle(0.022, tahta(1500, 0.045), 1.0)
    return p.x


yaz('MuzikMenu', muzik_menu(), 0.70)
yaz('MuzikOyun', muzik_oyun(), 0.70)
yaz('Dugme', dugme(), 0.45)
yaz('Puan', dizi(['C5', 'E5', 'G5', 'C6+E6'], 0.075, kutu, 0.7), 0.75)
yaz('Rozet', dizi(['C5', 'G5', 'C6', 'E6', 'G6', 'C6+E6+G6'], 0.11, kutu, 1.3), 0.75)
yaz('Seviye', seviye(), 0.80)
yaz('Kaybetti', kaybetti(), 0.65)
yaz('Uyari', uyari(), 0.70)
yaz('Yakalandi', yakalandi(), 0.80)
yaz('Olmadi', olmadi(), 0.50)
yaz('Kurabiye', kurabiye(), 0.55)
yaz('Tik', tik(), 0.55)
yaz('Tak', tak(), 0.70)
yaz('Surtme', surtme(), 0.30)
yaz('Pamuk', pamuk(), 0.35)
yaz('Kurma', kurma(), 0.45)
for no, nota in enumerate(['C5', 'E5', 'G5', 'C6'], 1):
    yaz('Nota%d' % no, ksilofon(frekans(nota), 0.7), 0.75)
