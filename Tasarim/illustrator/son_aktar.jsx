// Once: son_uret.ps1 son_kaynak.svg uretir. Sonra bu betik: son_kaynak.svg + kalan_depo.ai (onayli parcalar) -> son animasyon PNG'leri (%100) + YerlesimSon.json. Asil .ai dosyalarina dokunmaz.
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var KOK = "C:/Users/Merve/Desktop/2B/Tasarim/illustrator/", CIKIS = "C:/Users/Merve/Desktop/2B/KizagaYetis/Assets/_Oyun/Sprites/Menu/", DEPO = "kalan_depo.ai";
function acik(ad) { for (var i = 0; i < app.documents.length; i++) if (app.documents[i].name === ad) return app.documents[i]; return null; }
function kalin(p, n) { return p.name.split("_").join(" ").split(" ")[n]; }
var depo, L;
function topla(kap, onek, liste) { for (var i = 0; i < kap.pageItems.length; i++) { var p = kap.pageItems[i]; if (p.name.split("_").join(" ").indexOf(onek) === 0) liste.push(p); else if (p.typename === "GroupItem") topla(p, onek, liste); } return liste; }
function depodan(ad) { for (var i = 0; i < depo.layers[0].pageItems.length; i++) if (depo.layers[0].pageItems[i].name === ad) return depo.layers[0].pageItems[i]; throw new Error("depoda yok: " + ad); }
function yerlestir(y) { // kur.jsx ile ayni: kutuya sigdir, alta oturt; adi "Kol" ile bitiyorsa sadece kollar
    var ad = kalin(y, 1), kb = y.geometricBounds;
    var kolu = /Kol$/.test(ad), asil = depodan(kolu ? ad.replace(/Kol$/, "") : ad);
    var k = asil.duplicate(L, ElementPlacement.PLACEATBEGINNING); k.move(y, ElementPlacement.PLACEAFTER);
    var b = k.visibleBounds, o = Math.min((kb[2] - kb[0]) / (b[2] - b[0]), (kb[1] - kb[3]) / (b[1] - b[3]));
    k.resize(o * 100, o * 100, true, true, true, true, o * 100);
    b = k.visibleBounds; k.translate((kb[0] + kb[2]) / 2 - (b[0] + b[2]) / 2, kb[3] - b[3]);
    if (kolu) {
        var kol = topla(k, "Kollar", []).concat(topla(k, "ElfKollar", []), topla(k, "NoelKol", []))[0];
        kol.move(k, ElementPlacement.PLACEBEFORE); k.remove();
    }
    y.remove();
}
function calis() {
    var e = acik("son_kaynak.svg"); if (e) e.close(SaveOptions.DONOTSAVECHANGES);
    depo = acik(DEPO) || app.open(new File(KOK + DEPO));
    var b = app.open(new File(KOK + "son_kaynak.svg")); L = b.layers[0];
    var ab = b.artboards[0].artboardRect, X = ab[0], Y = ab[1], i;
    var liste = topla(L, "Yer", []); for (i = 0; i < liste.length; i++) yerlestir(liste[i]);
    new Folder(CIKIS).create();
    // ad, kutu (svg pikseli: x, y, en, boy), kirp: gorunen kismina kirp
    var kutu = [["SonGokyuzu", 0, 0, 1920, 1080, false], ["SonAy", 2100, 0, 560, 560, true], ["SonTepelerArka", 0, 1200, 1920, 480, false],
        ["SonTepelerOn", 0, 1800, 1920, 420, false], ["SonKizak", 2100, 700, 760, 560, true], ["SonYildizIzi", 2100, 1400, 1100, 300, true]];
    var rapor = "", boy = {};
    for (i = 0; i < kutu.length; i++) {
        var k = kutu[i], r = [X + k[1], Y - k[2], X + k[1] + k[3], Y - k[2] - k[4]];
        if (k[5]) { var g = topla(L, "Cizim " + k[0], [])[0], v = g.visibleBounds;
            r = [Math.floor(v[0]) - 1, Math.ceil(v[1]) + 1, Math.ceil(v[2]) + 1, Math.floor(v[3]) - 1]; }
        b.artboards[0].artboardRect = r;
        var x = new ExportOptionsPNG24(); x.artBoardClipping = true; x.transparency = true; x.antiAliasing = true; x.horizontalScale = 100; x.verticalScale = 100;
        b.exportFile(new File(CIKIS + k[0] + ".png"), ExportType.PNG24, x);
        boy[k[0]] = [r[2] - r[0], r[1] - r[3]]; rapor += k[0] + " " + boy[k[0]].join("x") + "\n";
    }
    b.artboards[0].artboardRect = ab;
    // onerilen ilk yerlesim (ekran pikseli, merkez): kod istedigi gibi oynatir
    function satir(ad, mx, my, sira) { var s = boy[ad]; return '{"ad":"' + ad + '","x":' + ((mx - 960) / 100).toFixed(3) + ',"y":' + ((540 - my) / 100).toFixed(3) + ',"en":' + (s[0] / 100).toFixed(3) + ',"boy":' + (s[1] / 100).toFixed(3) + ',"sira":' + sira + "}"; }
    var j = [satir("SonGokyuzu", 960, 540, 0), satir("SonAy", 1500, 250, 1), satir("SonTepelerArka", 960, 1080 - 240 - 70, 2), satir("SonTepelerOn", 960, 1080 - 210, 3),
        satir("SonYildizIzi", 1010 - boy.SonYildizIzi[0] / 2 + 60, 470, 4), satir("SonKizak", 1010 + boy.SonKizak[0] / 2 - 40, 470, 5)];
    var f = new File(CIKIS + "YerlesimSon.json"); f.encoding = "UTF-8"; f.open("w"); f.write("[\n  " + j.join(",\n  ") + "\n]\n"); f.close();
    return "tamam\n" + rapor;
}
var cikti; try { cikti = calis(); } catch (e) { cikti = "HATA: " + e.message + " satir:" + e.line; }
app.userInteractionLevel = UserInteractionLevel.DISPLAYALERTS; cikti;
