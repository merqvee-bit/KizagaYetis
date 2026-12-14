// Kalan cizimler: kalan_cizimler.ai (kalan_kaynak.svg'den kurulmus hali) ve kalan_depo.ai -> Sprites PNG'leri + yerlesim dosyalari.
// Asil dosyalara (sahne_noel_geldi.ai, gorevler.ai, anamenu.ai) dokunmaz.
// Tam ekran Menu resimleri %100 (1920x1080), digerleri %200 (Unity'de 200 piksel = 1 birim). NoelBaba_Yiyor %216: NoelBaba.png ile ayni tuval.
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var KOK = "C:/Users/Merve/Desktop/2B/Tasarim/illustrator/", CIKIS = KOK + "cikti/";
function acik(ad) { for (var i = 0; i < app.documents.length; i++) if (app.documents[i].name === ad) return app.documents[i]; return null; }
function klasor(ad) { var f = new Folder(CIKIS + ad); if (!f.exists) f.create(); return f; }
function png(belge, rect, ad, olcek) {
    belge.artboards[0].artboardRect = rect;
    var e = new ExportOptionsPNG24(); e.artBoardClipping = true; e.transparency = true; e.antiAliasing = true; e.horizontalScale = olcek; e.verticalScale = olcek;
    belge.exportFile(new File(CIKIS + ad + ".png"), ExportType.PNG24, e);
}
function satir(ad, mx, my, en, boy, sira) { // mx,my: merkez, ekran pikseli
    return '{"ad":"' + ad + '","x":' + ((mx - 960) / 100).toFixed(3) + ',"y":' + ((540 - my) / 100).toFixed(3) + ',"en":' + (en / 100).toFixed(3) + ',"boy":' + (boy / 100).toFixed(3) + ',"sira":' + sira + "}";
}
function json(ad, s) { var f = new File(CIKIS + ad + ".json"); f.encoding = "UTF-8"; f.open("w"); f.write("[\n  " + s.join(",\n  ") + "\n]\n"); f.close(); }
function depodan(depo, ad) { for (var i = 0; i < depo.layers[0].pageItems.length; i++) if (depo.layers[0].pageItems[i].name === ad) return depo.layers[0].pageItems[i]; throw new Error("depoda yok: " + ad); }

function calis() {
    var k = ["", "Sahne", "Menu", "Arayuz", "Karakter"], i; new Folder(CIKIS).create(); for (i = 1; i < k.length; i++) klasor(k[i]);
    var b = acik("kalan_kaynak.svg"), ab = b.artboards[0].artboardRect, X = ab[0], Y = ab[1];
    function r(x, y, en, boy) { return [X + x, Y - y, X + x + en, Y - y - boy]; }
    b.activate();
    var tam = [["Sahne/ArkaPlan2", 200], ["Sahne/ArkaPlan3", 200], ["Menu/AnaMenu", 100], ["Menu/Hikaye1", 100], ["Menu/Hikaye2", 100], ["Menu/Hikaye3", 100], ["Menu/HikayeSon", 100], ["Menu/BolumSecimiArkaPlan", 100]];
    for (i = 0; i < tam.length; i++) png(b, r((i % 3) * 2320, Math.floor(i / 3) * 1480, 1920, 1080), tam[i][0], tam[i][1]);
    for (i = 0; i < 3; i++) { png(b, r(i * 700 - 30, 4510, 520, 680), "Menu/BolumKarti" + (i + 1), 200); png(b, r(i * 700 + 2270, 4510, 520, 680), "Menu/BolumKarti" + (i + 1) + "Kilitli", 200); }
    var rz = ["RozetGorunmezElf", "RozetHizliEller", "RozetPaylasanKalp"];
    for (i = 0; i < 3; i++) { png(b, r(i * 500 - 18, 5424, 336, 336), "Arayuz/" + rz[i], 200); png(b, r(i * 500 + 1682, 5424, 336, 336), "Arayuz/" + rz[i] + "Soluk", 200); }
    png(b, r(3454, 5514, 92, 92), "Arayuz/DugmeGeri", 200);
    b.artboards[0].artboardRect = ab;

    var depo = acik("kalan_depo.ai"), t = app.documents.add(DocumentColorSpace.RGB, 1920, 1080), L = t.layers[0], am = [], m0 = depodan(depo, "MNoel").visibleBounds, KX = Math.round(m0[0] - 527), KY = Math.round(m0[1] - 735);
    function tek(ad, dosya, olcek, pay, yer, sira) { // parcayi tek basina aktarir; yer: ana menu duzenindeki yeri (verilmezse cizimdeki yer)
        while (L.pageItems.length) L.pageItems[0].remove();
        var asil = depodan(depo, ad), b0 = asil.visibleBounds, p = asil.duplicate(L, ElementPlacement.PLACEATEND);
        if (ad === "MLogo") { p.pageItems[0].strokeDashes = []; b0 = asil.geometricBounds; }
        p.resize(108, 108, true, true, true, true, 108);
        var v = p.visibleBounds, q = [Math.floor(v[0]) - pay, Math.ceil(v[1]) + pay, Math.ceil(v[2]) + pay, Math.floor(v[3]) - pay];
        png(t, q, dosya, olcek);
        var mx = 420 + ((b0[0] + b0[2]) / 2 - KX) * 1.08, my = (1000 - ((b0[1] + b0[3]) / 2 - KY)) * 1.08; if (yer) { mx = yer[0]; my = yer[1]; }
        am.push(satir(dosya.split("/")[1], mx, my, q[2] - q[0], q[1] - q[3], sira)); return [q[2] - q[0], q[1] - q[3]];
    }
    am.push(satir("AnaMenu", 960, 540, 1920, 1080, 0));
    tek("MLogo", "Menu/LogoYeri", 200, 1, [1761, 69], 2);
    tek("MYesil", "Arayuz/DugmeYesil", 200, 1, null, 2); var pm = tek("MPembe", "Arayuz/DugmePembe", 200, 1, [1325.4, 999.5], 2);
    am.push(satir("DugmePembe", 594.6, 999.5, pm[0], pm[1], 2)); am.push(satir("DugmeSes", 60, 60, 74.5, 74.5, 2));
    json("Menu/YerlesimAnaMenu", am);

    // Noel Baba: hep ayni tuval (sag kol ve sapka tepesi iki cizimde ayni yerde)
    var noel = depodan(depo, "NoelNormal").visibleBounds, yer = depodan(depo, "NoelYiyor"), yb = yer.visibleBounds;
    while (L.pageItems.length) L.pageItems[0].remove();
    var asilNoel = null, sh = acik("sahne_kopya.ai").layers[0]; for (i = 0; i < sh.pageItems.length; i++) if (sh.pageItems[i].name === "NoelBaba_kollu") asilNoel = sh.pageItems[i].visibleBounds;
    var kopya = yer.duplicate(L, ElementPlacement.PLACEATEND), c = kopya.visibleBounds, dx = asilNoel[2] - c[2], dy = asilNoel[1] - c[1];
    kopya.translate(dx, dy);
    png(t, [Math.floor(asilNoel[0]), Math.ceil(asilNoel[1]), Math.ceil(asilNoel[2]), Math.floor(asilNoel[3])], "Karakter/NoelBaba_Yiyor", 216);
    var sol = kopya.visibleBounds[0] - asilNoel[0];
    t.close(SaveOptions.DONOTSAVECHANGES);

    var bs = [satir("BolumSecimiArkaPlan", 960, 540, 1920, 1080, 0)]; for (i = 0; i < 3; i++) bs.push(satir("BolumKarti" + (i + 1), 350 + i * 600, 560, 520, 680, 1)); bs.push(satir("DugmeGeri", 80, 1000, 92, 92, 2));
    json("Menu/YerlesimBolumSecimi", bs);
    var ortak = [satir("IsikZinciri", 620, 48, 524, 117, -19), satir("IsikZinciri", 1300, 48, 524, 117, -19)], tez = satir("TezgahGenis", 960, 982, 1960, 236, 10);
    json("Sahne/Yerlesim2", [satir("ArkaPlan2", 960, 540, 1920, 1080, -20)].concat(ortak, [satir("HediyeYigini1", 1668, 745, 351, 228, -15), tez, satir("HediyeYigini2", 1805, 980, 187, 143, 14)]));
    json("Sahne/Yerlesim3", [satir("ArkaPlan3", 960, 540, 1920, 1080, -20)].concat(ortak, [tez, satir("HediyeYigini2", 1805, 980, 187, 143, 14)]));
    return "tamam, Noel sol farki " + sol.toFixed(1) + " sag/ust esit, alt farki " + ((noel[1] - noel[3]) - (yb[1] - yb[3])).toFixed(1);
}
var cikti; try { cikti = calis(); } catch (e) { cikti = "HATA: " + e.message + " satir:" + e.line; }
app.userInteractionLevel = UserInteractionLevel.DISPLAYALERTS; cikti;
