// gorevler.ai'deki oyun cizimlerini parca parca PNG yapar: Sprites/Gorev/<Oyun>/<Parca>.png, Sprites/Arayuz/Pencere*.png
// Asil dosyayi ACMAZ ve DEGISTIRMEZ: gorevler.ai'nin "gorevler_kopya.ai" adli bir kopyasi Illustrator'da acik olmali.
// Sayilar, imlec ve yazilar PNG'ye girmez. Tekerlek oyunu aktarilmaz.
// Olcek %160: ekranda pencere 700 piksel, PNG'ler bunun iki kati keskinlikte. Yerlesim.json gorevler.ai olcusundedir (pencere 900 x 500).
// Parca numaralari onden arkaya siradir (0 = en ondeki), "Parcalar NN" grubunun icinden.
var KOPYA = "gorevler_kopya.ai";
var HEDEF = "C:/Users/Merve/Desktop/2B/KizagaYetis/Assets/_Oyun/Sprites/";
var LISTE = HEDEF + "Gorev/Yerlesim.json";
var OLCEK = 160;
var tmp, kat, satirlar = [];
var KX = 0, KY = 0; // Illustrator belgeler arasi kopyada ogeleri kaydirir; miktari basta olculur

function bul(kap, ad) { for (var i = 0; i < kap.pageItems.length; i++) if (kap.pageItems[i].name === ad) return kap.pageItems[i]; throw new Error("yok: " + ad); }
function aralik(a, b) { var s = []; for (var i = a; i <= b; i++) s.push(i); return s; }
function sec(grup, nolar) { var s = []; for (var i = 0; i < nolar.length; i++) s.push(grup.pageItems[nolar[i]]); return s; }
function renk(h) { var c = new RGBColor(); c.red = parseInt(h.substr(0, 2), 16); c.green = parseInt(h.substr(2, 2), 16); c.blue = parseInt(h.substr(4, 2), 16); return c; }
function hex(c) { function h(v) { var t = Math.round(v).toString(16); return t.length < 2 ? "0" + t : t; } return c.typename === "RGBColor" ? h(c.red) + h(c.green) + h(c.blue) : ""; }
function boya(p, harita) {
    if (p.typename === "GroupItem") { for (var i = 0; i < p.pageItems.length; i++) boya(p.pageItems[i], harita); return; }
    if (p.typename !== "PathItem") return;
    if (p.filled && harita[hex(p.fillColor)]) p.fillColor = renk(harita[hex(p.fillColor)]);
    if (p.stroked && harita[hex(p.strokeColor)]) p.strokeColor = renk(harita[hex(p.strokeColor)]);
}
function sekil(kap, noktalar, dolgu) { // en one kapali cokgen ekler
    var p = kap.pathItems.add(); p.setEntirePath(noktalar); p.closed = true; p.stroked = false; p.filled = true; p.fillColor = renk(dolgu); return p;
}
function kenarli(kap, noktalar, dolgu, kenar) { // koyu kenari sag alta kayan cokgen (gorevler.ai'deki stil)
    var alt = sekil(kap, noktalar, kenar); alt.stroked = true; alt.strokeColor = renk(kenar); alt.strokeWidth = 1.6; alt.strokeJoin = StrokeJoin.ROUNDENDJOIN; alt.translate(1.6, -2.6);
    return sekil(kap, noktalar, dolgu);
}

var G = {}; // oyunun sayfasi: sol ve ust kenar
function oyun(no, ad, sol, ust) {
    var g = bul(kat, "G" + no + " " + ad);
    return { ad: ad, sol: sol, ust: ust, p: bul(g, "Parcalar " + no), g: g, no: no };
}
// sec.: { rect:[sol,ust,sag,alt] SVG olcusuyle (y asagi), yap: kopyalar uzerinde calisan islev, yer:[x,y] merkez, aci, sira }
function aktar(o, klasor, ad, ogeler, s) {
    s = s || {}; var i, L = tmp.layers[0];
    o = { ad: o.ad, sol: o.sol + KX, ust: o.ust + KY };
    while (L.pageItems.length) L.pageItems[0].remove();
    for (i = 0; i < ogeler.length; i++) ogeler[i].duplicate(L, ElementPlacement.PLACEATEND);
    L.pageItems.length;
    if (s.yap) s.yap(L, o);
    var r;
    if (s.rect) r = [o.sol + s.rect[0], o.ust - s.rect[1], o.sol + s.rect[2], o.ust - s.rect[3]];
    else { var b = tmp.visibleBounds; r = [Math.floor(b[0]) - 4, Math.ceil(b[1]) + 4, Math.ceil(b[2]) + 4, Math.floor(b[3]) - 4]; }
    tmp.artboards[0].artboardRect = r;
    if (tmp.textFrames.length) throw new Error("yazi kaldi: " + ad);
    var f = new Folder(HEDEF + klasor); if (!f.exists) f.create();
    var e = new ExportOptionsPNG24(); e.transparency = true; e.artBoardClipping = true; e.antiAliasing = true; e.horizontalScale = OLCEK; e.verticalScale = OLCEK;
    tmp.exportFile(new File(HEDEF + klasor + "/" + ad + ".png"), ExportType.PNG24, e);
    var mx = (s.yer ? s.yer[0] : (r[0] + r[2]) / 2 - o.sol) - 500, my = 550 - (s.yer ? s.yer[1] : o.ust - (r[1] + r[3]) / 2);
    var ad1 = klasor.indexOf("Gorev/") === 0 ? klasor.substr(6) : "Pencere"; // konum: pencerenin ortasina (500,550) gore, y yukari; en ve boy PNG'nin tamami
    satirlar.push('{"oyun":"' + ad1 + '","ad":"' + ad + '","x":' + mx + ',"y":' + my + ',"en":' + (r[2] - r[0]) + ',"boy":' + (r[1] - r[3]) + ',"sira":' + (s.sira || 0) + "}");
}

// --- Tren: butun vagonlar duz ve ayni boy tuvalde; govdenin sol ust kosesi (0,0). Boylece hepsi ayni yere oturur. ---
var VAGON = [-8, -68, 168, 110];
function vagonRect(x, y) { return [x + VAGON[0], y + VAGON[1], x + VAGON[2], y + VAGON[3]]; }

function calis() {
    var asil = app.documents.getByName(KOPYA); kat = asil.layers[0];
    tmp = app.documents.add(DocumentColorSpace.RGB, 1000, 1000);
    var o, a, i;
    var ornek = bul(bul(kat, "G02 Dikme"), "Parcalar 02").pageItems[3], sb = ornek.geometricBounds, kb = ornek.duplicate(tmp.layers[0], ElementPlacement.PLACEATEND).geometricBounds;
    KX = Math.round(kb[0] - sb[0]); KY = Math.round(kb[1] - sb[1]);

    // Oyun penceresi (yazisiz). Yerler sikistirilmis: baslik pencerenin ustune, ipucu altina yakin durur (toplam 527 piksel).
    o = oyun("02", "Dikme", 1100, 2100);
    var pen = bul(o.g, "Arayuz 02").pageItems[3].pageItems[0];
    aktar(o, "Arayuz", "Pencere", sec(pen, [5, 6, 7, 8, 9, 10]), { yer: [500, 550], rect: [48, 298, 954, 805], sira: 0 });
    aktar(o, "Arayuz", "PencereBaslik", sec(pen, [11, 12]), { yer: [500, 265], sira: 1 });
    aktar(o, "Arayuz", "PencereIpucu", sec(pen, [0, 1]), { yer: [500, 862], sira: 1 });
    aktar(o, "Arayuz", "PencereKapat", sec(pen, [2, 3, 4]), { sira: 40 });

    // Dikme
    a = bul(o.g, "Arayuz 02 ust");
    aktar(o, "Gorev/Dikme", "Sus", sec(o.p, [6, 7, 8]), { sira: 2 });
    aktar(o, "Gorev/Dikme", "Ayi", sec(o.p, [3, 4, 5]), { sira: 3 });
    aktar(o, "Gorev/Dikme", "Dikis", sec(o.p, [2]), { sira: 5, yap: function (L) {
        var c = L.compoundPathItems[0], ust = c.visibleBounds[1]; // iki carpi var, sadece ustteki kalsin
        for (var k = c.pathItems.length - 1; k >= 0; k--) if (c.pathItems[k].visibleBounds[1] < ust - 15) c.pathItems[k].remove();
    } });
    aktar(o, "Gorev/Dikme", "Nokta", sec(a, [8, 9]), { sira: 6 });
    aktar(o, "Gorev/Dikme", "Igne", sec(o.p, [0, 1]), { sira: 8 });

    // Boyama: RoketBos hic boyanmamis, RoketBoyali tamami boyali; tuvalleri ayni
    o = oyun("03", "Boyama", 2200, 2100);
    var roket = [376, 333, 626, 727];
    aktar(o, "Gorev/Boyama", "Sus", sec(o.p, [3, 4, 5, 20]), { sira: 2 });
    aktar(o, "Gorev/Boyama", "RoketBos", sec(o.p, [6, 7, 8, 9, 10].concat(aralik(12, 19))), { rect: roket, sira: 3, yap: function (L) {
        var k; for (k = 3; k <= 4; k++) boya(L.pageItems[k], { "ffd93f": "c9ceda", "c07a0c": "8a93a8" });
        for (k = 11; k <= 12; k++) boya(L.pageItems[k], { "55bdf7": "dde2ec", "2468b0": "8a93a8" });
    } });
    aktar(o, "Gorev/Boyama", "RoketBoyali", sec(o.p, aralik(6, 19)), { rect: roket, sira: 4, yap: function (L, o) {
        var kirmizi = L.pageItems[5].pageItems[1].pageItems[1];
        kirmizi.setEntirePath([[o.sol + 390, o.ust - 320], [o.sol + 610, o.ust - 320], [o.sol + 610, o.ust - 690], [o.sol + 390, o.ust - 690]]); kirmizi.closed = true;
        boya(L.pageItems[7], { "8a93a8": "a81e45" });
        for (var k = 8; k <= 9; k++) boya(L.pageItems[k], { "c9ceda": "ffd93f", "8a93a8": "c07a0c" });
        for (k = 10; k <= 11; k++) boya(L.pageItems[k], { "dde2ec": "55bdf7", "8a93a8": "2468b0" });
    } });
    aktar(o, "Gorev/Boyama", "Firca", sec(o.p, [2]), { sira: 8 });
    aktar(o, "Arayuz", "IlerlemeCubugu", [bul(o.g, "Arayuz 03 ust").pageItems[1].pageItems[1]], { sira: 7 });

    // Paketleme: Kutu ve KutuKapali ayni tuvalde
    o = oyun("04", "Paketleme", 3300, 2100);
    var kutu = [328, 408, 672, 750];
    function kurdeleUzat(L, o) { // kurdele on kapagin altinda da devam etsin
        sekil(L, [[o.sol + 478, o.ust - 520], [o.sol + 522, o.ust - 520], [o.sol + 522, o.ust - 600], [o.sol + 478, o.ust - 600]], "ff7c9a");
    }
    aktar(o, "Gorev/Paketleme", "Sus", sec(o.p, [1, 26, 27]), { sira: 2 });
    aktar(o, "Gorev/Paketleme", "Kapak1", sec(o.p, [24, 25]), { sira: 3 });
    aktar(o, "Gorev/Paketleme", "Kutu", sec(o.p, [4, 5, 6, 7].concat(aralik(12, 23))), { rect: kutu, sira: 4, yap: kurdeleUzat });
    aktar(o, "Gorev/Paketleme", "Kapak2", sec(o.p, [10, 11]), { sira: 5 });
    aktar(o, "Gorev/Paketleme", "Kapak3", sec(o.p, [8, 9]), { sira: 5 });
    aktar(o, "Gorev/Paketleme", "Kapak4", sec(o.p, [2, 3]), { sira: 6 });
    aktar(o, "Gorev/Paketleme", "KutuKapali", sec(o.p, [4, 5, 6, 7]), { rect: kutu, sira: 4, yap: function (L, o) {
        function n(d) { var s = []; for (var k = 0; k < d.length; k++) s.push([o.sol + d[k][0], o.ust - d[k][1]]); return s; }
        kurdeleUzat(L, o);
        kenarli(L, n([[340, 520], [370, 470], [630, 470], [660, 520]]), "cda0fa", "6c35a8");
        sekil(L, n([[481, 470], [519, 470], [522, 520], [478, 520]]), "ff7c9a");
        sekil(L, n([[360, 486], [640, 486], [649, 502], [351, 502]]), "ff7c9a");
        kenarli(L, n([[333, 520], [667, 520], [664, 552], [336, 552]]), "c493f7", "6c35a8");
        sekil(L, n([[478, 520], [522, 520], [522, 552], [478, 552]]), "ff7c9a");
    } });
    aktar(o, "Gorev/Paketleme", "Fiyonk", sec(o.p, [0]), { sira: 8 });

    // Robot pili: iki yuva da bos (ust yuva, alttaki bos yuvanin kopyasi)
    o = oyun("05", "RobotPili", 4400, 2100);
    aktar(o, "Gorev/RobotPili", "Sus", sec(o.p, [3, 4, 46]), { sira: 2 });
    aktar(o, "Gorev/RobotPili", "Robot", sec(o.p, aralik(5, 24).concat(aralik(26, 45))), { sira: 3, yap: function (L) {
        var d = [L.pageItems[19], L.pageItems[18], L.pageItems[17]];
        for (var k = 0; k < 3; k++) { var y = d[k].duplicate(L, ElementPlacement.PLACEATBEGINNING); y.translate(0, 72); }
    } });
    aktar(o, "Gorev/RobotPili", "Pil", sec(o.p, [25]), { sira: 8 });

    // Kurma
    o = oyun("06", "Kurma", 0, 1000);
    aktar(o, "Gorev/Kurma", "Sus", sec(o.p, [0, 1, 2, 32, 33]), { sira: 2 });
    aktar(o, "Gorev/Kurma", "Anahtar", sec(o.p, aralik(21, 30)), { rect: [350, 277, 490, 563], sira: 3 });
    aktar(o, "Gorev/Kurma", "Fare", sec(o.p, aralik(3, 20).concat([31])), { sira: 4 });

    // Pamuk
    o = oyun("07", "Pamuk", 1100, 1000);
    aktar(o, "Gorev/Pamuk", "Sus", sec(o.p, [8, 9, 18]), { sira: 2 });
    aktar(o, "Gorev/Pamuk", "PamukTorbasi", sec(o.p, aralik(11, 17)), { sira: 3 });
    aktar(o, "Gorev/Pamuk", "Ayi", sec(o.p, [10]), { sira: 4 });
    aktar(o, "Gorev/Pamuk", "Gosterge", sec(o.p, aralik(2, 7)), { sira: 5 });
    aktar(o, "Gorev/Pamuk", "Isaret", sec(o.p, [0, 1]), { sira: 6 });

    // Tren
    o = oyun("08", "Tren", 2200, 1000);
    aktar(o, "Gorev/Tren", "Sus", sec(o.p, aralik(26, 31)), { sira: 2 });
    aktar(o, "Gorev/Tren", "Ray", sec(o.p, [32, 33]), { sira: 3 });
    aktar(o, "Gorev/Tren", "Lokomotif", sec(o.p, aralik(5, 25)), { sira: 5 });
    aktar(o, "Gorev/Tren", "VagonYeri", sec(o.p, [2]), { rect: vagonRect(630, 568), sira: 4 });
    aktar(o, "Gorev/Tren", "Vagon1", sec(o.p, [4]), { rect: vagonRect(298, 568), sira: 6 });
    var cengel = o.p.pageItems[4].pageItems[12];
    function duzelt(L, o, aci, govdeNo) { // vagonu duz cevir, govdesini (298,568)'e getir, arkasina cengel ekle
        var g = L.pageItems[0]; g.rotate(aci);
        var b = g.pageItems[govdeNo].geometricBounds; // donuk dikdortgenin siniri duzelince govde olur
        g.translate(o.sol + 298 - b[0], o.ust - 568 - b[1]);
        if (cengel) cengel.duplicate(L, ElementPlacement.PLACEATEND);
        return g;
    }
    aktar(o, "Gorev/Tren", "Vagon2", sec(o.p, [0]), { rect: vagonRect(298, 568), sira: 6, yap: function (L, o) { duzelt(L, o, 5, 10); } });
    aktar(o, "Gorev/Tren", "Vagon3", sec(o.p, [1]), { rect: vagonRect(298, 568), sira: 6, yap: function (L, o) { duzelt(L, o, -6, 10); } });
    var kafa = sec(oyun("04", "Paketleme", 3300, 2100).p, aralik(12, 21));
    aktar(o, "Gorev/Tren", "Vagon4", sec(o.p, [0]), { rect: vagonRect(298, 568), sira: 6, yap: function (L, o) { // cizimde yoktu: turuncu, icinde ayicik
        var c = cengel; cengel = null; var g = duzelt(L, o, 5, 10); cengel = c;
        for (var k = 0; k < 3; k++) g.pageItems[12].remove(); // top gitsin
        boya(g, { "b57bf2": "ff9f45", "cda0fa": "ffc27d", "6c35a8": "b5601c" });
        var parca = [];
        for (k = 0; k < kafa.length; k++) parca.push(kafa[k].duplicate(L, ElementPlacement.PLACEATEND)); // bos gruba kopyalama hata veriyor
        var ayi = L.groupItems.add(); ayi.zOrder(ZOrderMethod.SENDTOBACK);
        for (k = 0; k < parca.length; k++) parca[k].move(ayi, ElementPlacement.PLACEATEND);
        ayi.resize(56, 56);
        var b = ayi.visibleBounds; ayi.translate(o.sol + 298 + 70 - (b[0] + b[2]) / 2, o.ust - (568 - 65) - b[1]);
    } });

    // Ksilofon: Cubuk1 kirmizi, 2 sari, 3 yesil, 4 mavi
    o = oyun("09", "Ksilofon", 3300, 1000);
    aktar(o, "Gorev/Ksilofon", "Sus", sec(o.p, [18, 19, 53]), { sira: 2 });
    aktar(o, "Gorev/Ksilofon", "Govde", sec(o.p, aralik(49, 52)), { sira: 3 });
    aktar(o, "Gorev/Ksilofon", "Cubuk1", sec(o.p, aralik(41, 47)), { sira: 4 });
    aktar(o, "Gorev/Ksilofon", "Cubuk2", sec(o.p, aralik(34, 40)), { sira: 4 });
    aktar(o, "Gorev/Ksilofon", "Cubuk3", sec(o.p, aralik(27, 33)), { sira: 4 });
    aktar(o, "Gorev/Ksilofon", "Cubuk4", sec(o.p, aralik(20, 26)), { sira: 4 });
    aktar(o, "Gorev/Ksilofon", "NotaSeridi", sec(o.p, [10, 11]), { sira: 5 });
    aktar(o, "Gorev/Ksilofon", "Tokmak", sec(o.p, aralik(13, 17)), { sira: 8 });

    // Kizak parlatma
    o = oyun("10", "KizakParlatma", 4400, 1000);
    aktar(o, "Gorev/KizakParlatma", "Sus", sec(o.p, [26]), { sira: 2 });
    aktar(o, "Gorev/KizakParlatma", "Kizak", sec(o.p, aralik(14, 25)), { sira: 3 });
    var nk = o.p.pageItems[12], lk = o.p.pageItems[13];
    aktar(o, "Gorev/KizakParlatma", "Leke", [nk.pageItems[5], nk.pageItems[4], nk.pageItems[0], lk.pageItems[2]], { sira: 4, yap: function (L) { L.pageItems[2].translate(-8, -24); } });
    aktar(o, "Arayuz", "Parilti", sec(o.p, [11]), { sira: 5 });
    aktar(o, "Gorev/KizakParlatma", "Bez", sec(o.p, [5, 6, 7]), { sira: 8 });

    tmp.close(SaveOptions.DONOTSAVECHANGES);
    var f = new File(LISTE); f.encoding = "UTF-8"; f.open("w"); f.write("[\n  " + satirlar.join(",\n  ") + "\n]\n"); f.close();
    return "tamam: " + satirlar.length;
}
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var cikti;
try { cikti = calis(); } catch (e) { cikti = "HATA: " + e.message + " satir:" + e.line + " son:" + satirlar[satirlar.length - 1]; }
app.userInteractionLevel = UserInteractionLevel.DISPLAYALERTS;
cikti;






