// Paket 1'in yeni cizimleri: paket1_kaynak.svg -> Sprites/Arayuz ve Sprites/Sahne PNG'leri.
// Genis oda: sahne_noel_geldi.ai'nin "sahne_kopya.ai" adli KOPYASI Illustrator'da acik olmali; asil dosya acilmaz, degismez.
// 1 birim = 1920x1080 ekrandaki 1 piksel, PNG'ler iki kati (%200), Unity'de 200 piksel = 1 birim.
// Sahne/Yerlesim1.json: ekranin ortasi (0,0), y yukari, Unity birimi (100 ekran pikseli = 1 birim).
var KLASOR = "C:/Users/Merve/Desktop/2B/Tasarim/illustrator/";
var HEDEF = "C:/Users/Merve/Desktop/2B/KizagaYetis/Assets/_Oyun/Sprites/";
var tmp, boylar = {};

function bul(kap, ad) {
    for (var i = 0; i < kap.pageItems.length; i++) {
        var p = kap.pageItems[i]; if (p.name === ad) return p;
        if (p.typename === "GroupItem") { var r = bul(p, ad); if (r) return r; }
    }
    return null;
}
function renk(h) { var c = new RGBColor(); c.red = parseInt(h.substr(0, 2), 16); c.green = parseInt(h.substr(2, 2), 16); c.blue = parseInt(h.substr(4, 2), 16); return c; }
function dikdortgen(kap, x, y, en, boy, h) { var p = kap.pathItems.rectangle(1080 - y, x, en, boy); p.stroked = false; p.filled = true; p.fillColor = renk(h); return p; } // en one ekler
function temizle() { while (tmp.layers[0].pageItems.length) tmp.layers[0].pageItems[0].remove(); }
// Cizgiyi kaldirip sag alta kayan koyu kenar yapar (cizgileri_azalt_gruplu.jsx ile ayni stil)
function kenarStili(kap) {
    var liste = [], i;
    (function topla(k) { for (var j = 0; j < k.pageItems.length; j++) { var p = k.pageItems[j]; if (p.typename === "GroupItem") topla(p); else if (p.typename === "PathItem") liste.push(p); } })(kap);
    for (i = 0; i < liste.length; i++) {
        var y = liste[i]; if (!y.stroked) continue;
        if (!y.filled) { y.strokeWidth *= 0.8; continue; }
        var alt = y.duplicate(y, ElementPlacement.PLACEAFTER); alt.fillColor = y.strokeColor; alt.strokeWidth = 1.8; alt.strokeJoin = StrokeJoin.ROUNDENDJOIN; alt.translate(1.7, -2.8); y.stroked = false;
    }
}
function yaz(klasor, ad, rect) {
    var b = rect; if (!b) { b = tmp.visibleBounds; b = [Math.floor(b[0]) - 1, Math.ceil(b[1]) + 1, Math.ceil(b[2]) + 1, Math.floor(b[3]) - 1]; }
    tmp.artboards[0].artboardRect = b;
    var e = new ExportOptionsPNG24(); e.transparency = true; e.artBoardClipping = true; e.antiAliasing = true; e.horizontalScale = 200; e.verticalScale = 200;
    tmp.exportFile(new File(HEDEF + klasor + "/" + ad + ".png"), ExportType.PNG24, e);
    boylar[ad] = [b[2] - b[0], b[1] - b[3]];
}

function calis() {
    var oda = app.documents.getByName("sahne_kopya.ai").layers[0], i, p;
    var svg = app.open(new File(KLASOR + "paket1_kaynak.svg"));
    tmp = app.documents.add(DocumentColorSpace.RGB, 1920, 1080);
    var L = tmp.layers[0];

    var arayuz = ["IkonDikme", "IkonBoyama", "IkonPamuk", "IkonKurma", "IkonTren", "IkonPaketleme", "IkonKsilofon", "IkonRobotPili", "IkonKizakParlatma", "DugmeSesKapali", "SonucPaneli"];
    var sahne = ["IsikZinciri", "CorapKirmizi", "CorapYesil", "CorapMor", "HediyeYigini1", "HediyeYigini2"];
    for (i = 0; i < arayuz.length + sahne.length; i++) {
        var ad = i < arayuz.length ? arayuz[i] : sahne[i - arayuz.length];
        p = null; for (var k = 0; k < svg.layers.length && !p; k++) p = bul(svg.layers[k], ad);
        if (!p) throw new Error("svg'de yok: " + ad);
        temizle(); p.duplicate(L, ElementPlacement.PLACEATEND);
        if (ad === "SonucPaneli" || ad.indexOf("Hediye") === 0) kenarStili(L);
        yaz(i < arayuz.length ? "Arayuz" : "Sahne", ad);
    }
    svg.close(SaveOptions.DONOTSAVECHANGES);

    // --- ArkaPlan1: ayni oda, 1920 genis. Duvar seritleri 97,2 px, yer kareleri 135 x 108 px (eski cizimin 1,08 kati) ---
    temizle();
    dikdortgen(L, 0, 0, 1920, 1080, "a9e6f5");
    for (i = 0; i < 10; i++) dikdortgen(L, 97.2 + i * 194.4, 0, Math.min(97.2, 1920 - 97.2 - i * 194.4), 669.6, "98dcef");
    dikdortgen(L, 0, 648, 1920, 432, "ffe9a8");
    for (i = 0; i < 15; i++) dikdortgen(L, i * 135, 648 + (i % 2) * 108, Math.min(135, 1920 - i * 135), 108, "ffdf8c");
    var kar = [[300, 250], [975, 190], [1655, 400], [1850, 330], [110, 330]];
    for (i = 0; i < kar.length; i++) {
        var r = i % 2 ? 17 : 21, d = [[0, r], [r * 0.87, r * 0.5], [r * 0.87, -r * 0.5]];
        for (var j = 0; j < 3; j++) {
            p = L.pathItems.add(); p.setEntirePath([[kar[i][0] - d[j][0], 1080 - kar[i][1] - d[j][1]], [kar[i][0] + d[j][0], 1080 - kar[i][1] + d[j][1]]]);
            p.filled = false; p.stroked = true; p.strokeColor = renk("c6f2fb"); p.strokeWidth = 5; p.strokeCap = StrokeCap.ROUNDENDCAP;
        }
    }
    var pencere = null; for (i = 0; i < oda.groupItems.length; i++) if (oda.groupItems[i].name === "Pencere") { pencere = oda.groupItems[i]; break; }
    var orta = [720, 1230];
    for (i = 0; i < 2; i++) { // kullanicinin cizdigi pencere, aynen
        p = pencere.duplicate(L, ElementPlacement.PLACEATBEGINNING); p.resize(108, 108, true, true, true, true, 108);
        var b = p.visibleBounds; p.translate(orta[i] - (b[0] + b[2]) / 2, 1080 - 62 - b[1]);
    }
    yaz("Sahne", "ArkaPlan1", [0, 1080, 1920, 0]);

    // --- TezgahGenis: kenarlardan 20 px tasar ---
    temizle();
    dikdortgen(L, -20, 864, 1960, 236, "e58a4b"); dikdortgen(L, -20, 864, 1960, 41, "ffb877");
    yaz("Sahne", "TezgahGenis", [-20, 216, 1940, -20]);

    // --- KamyonSus: tekerlekleri takili kamyon, sadece sus ---
    temizle();
    p = bul(oda, "Kamyon").duplicate(L, ElementPlacement.PLACEATEND); p.resize(108, 108, true, true, true, true, 108);
    yaz("Sahne", "KamyonSus");
    tmp.close(SaveOptions.DONOTSAVECHANGES);

    // Dolap, ayiciklar ve agac eski PNG'ler; boylari Sprites/Yerlesim.json'dan
    var eski = { Dolap: [692.3, 335.9], Ayicik1: [125.3, 175], Ayicik2: [87.5, 122], Ayicik3: [65.9, 91.8], YilbasiAgaci: [367.2, 692.3] };
    for (i in eski) boylar[i] = eski[i];
    // ad, merkez x, merkez y (ekran pikseli), sira
    var yer = [
        ["ArkaPlan1", 960, 540, -20], ["IsikZinciri", 620, 48, -19], ["IsikZinciri", 1300, 48, -19],
        ["CorapKirmizi", 1465, 225, -19], ["CorapYesil", 1567, 225, -19], ["CorapMor", 1669, 225, -19],
        ["Dolap", 1160, 589, -18], ["Ayicik1", 886, 352, -17], ["Ayicik2", 997, 375, -17], ["Ayicik3", 1084, 390, -17],
        ["YilbasiAgaci", 436, 411, -16], ["HediyeYigini1", 1668, 745, -15],
        ["TezgahGenis", 960, 982, 10], ["KamyonSus", 1570, 985, 14], ["HediyeYigini2", 1805, 980, 14]
    ];
    var s = [];
    for (i = 0; i < yer.length; i++) {
        var bb = boylar[yer[i][0]];
        s.push('{"ad":"' + yer[i][0] + '","x":' + ((yer[i][1] - 960) / 100).toFixed(3) + ',"y":' + ((540 - yer[i][2]) / 100).toFixed(3) + ',"en":' + (bb[0] / 100).toFixed(3) + ',"boy":' + (bb[1] / 100).toFixed(3) + ',"sira":' + yer[i][3] + "}");
    }
    var f = new File(HEDEF + "Sahne/Yerlesim1.json"); f.encoding = "UTF-8"; f.open("w"); f.write("[\n  " + s.join(",\n  ") + "\n]\n"); f.close();
    var ozet = ""; for (i in boylar) ozet += i + " " + boylar[i].join("x") + "\n";
    return "tamam\n" + ozet;
}
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var cikti;
try { cikti = calis(); } catch (e) { cikti = "HATA: " + e.message + " satir:" + e.line; }
app.userInteractionLevel = UserInteractionLevel.DISPLAYALERTS;
cikti;

