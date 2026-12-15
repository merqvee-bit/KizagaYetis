// "aktar": anamenu_1920.ai -> Sprites/Menu/ PNG'leri. Illustrator'da calistir (Dosya > Komut Dosyalari > Diger).
// - Her katman ayri PNG (gorunen kismina kirpilir, %100) + yerleri: Menu/YerlesimAnaMenuKatmanlar.json
// - Hepsi ust uste: Menu/AnaMenu.png (1920x1080; oyun simdilik bunu kullaniyor)
// - "kilavuz" ile baslayan katman ve gizli katmanlar PNG'ye cikmaz. anamenu_1920.ai degismez, kaydedilmez.
// Once dosyayi kaydet. Sonra Unity'de "Sahneleri yeniden kur".
var KAYNAK = "C:/Users/Merve/Desktop/2B/Tasarim/illustrator/anamenu_1920.ai";
var HEDEF = "C:/Users/Merve/Desktop/2B/KizagaYetis/Assets/_Oyun/Sprites/Menu/";
var ADLAR = { "arka plan": "MenuArkaPlan", "s\u00fcsler": "MenuSusler", "a\u011fa\u00e7": "MenuAgac", "Noel Baba": "MenuNoelBaba",
    "Noel Baba g\u00f6z bebekleri": "MenuNoelBebekler", "Noel Baba g\u00f6z kapaklar\u0131": "MenuNoelKapaklar", "elf": "MenuElf",
    "tezgah": "MenuTezgah", "elf elleri": "MenuElfElleri", "Zzz": "MenuZzz" };

function acik(ad) { for (var i = 0; i < app.documents.length; i++) if (app.documents[i].name === ad) return app.documents[i]; return null; }
function dosyaAdi(katman) { // listede olmayan yeni katman: Turkce harfsiz, bosluksuz ad
    if (ADLAR[katman]) return ADLAR[katman];
    var t = katman.replace(/\u00e7/g, "c").replace(/\u00c7/g, "C").replace(/\u011f/g, "g").replace(/\u011e/g, "G").replace(/\u0131/g, "i").replace(/\u0130/g, "I")
        .replace(/\u00f6/g, "o").replace(/\u00d6/g, "O").replace(/\u015f/g, "s").replace(/\u015e/g, "S").replace(/\u00fc/g, "u").replace(/\u00dc/g, "U");
    var p = t.split(/[^A-Za-z0-9]+/), s = "Menu";
    for (var i = 0; i < p.length; i++) if (p[i]) s += p[i].charAt(0).toUpperCase() + p[i].substr(1);
    return s;
}
function png(belge, rect, ad) {
    belge.artboards[0].artboardRect = rect;
    var e = new ExportOptionsPNG24(); e.transparency = true; e.artBoardClipping = true; e.antiAliasing = true; e.horizontalScale = 100; e.verticalScale = 100;
    belge.exportFile(new File(HEDEF + ad + ".png"), ExportType.PNG24, e);
}
function kopyala(katman, hedefKatman) { for (var i = katman.pageItems.length - 1; i >= 0; i--) katman.pageItems[i].duplicate(hedefKatman, ElementPlacement.PLACEATBEGINNING); }

function calis() {
    var d = acik("anamenu_1920.ai");
    if (d && !d.saved) throw new Error("anamenu_1920.ai kaydedilmemis; once kaydet (Ctrl+S), sonra tekrar calistir");
    if (!d) d = app.open(new File(KAYNAK));
    new Folder(HEDEF).create();
    var t = app.documents.add(DocumentColorSpace.RGB, 1920, 1080), L = t.layers[0], satirlar = [], rapor = "", atlanan = [], i, k;
    var ekran = [0, 1080, 1920, 0];
    var sira = 0;
    for (k = d.layers.length - 1; k >= 0; k--) { // alttan uste
        var kt = d.layers[k];
        if (/^k\u0131lavuz/i.test(kt.name) || /^kilavuz/i.test(kt.name)) continue;
        if (!kt.visible) { atlanan.push(kt.name + " (gizli)"); continue; }
        if (!kt.pageItems.length) { atlanan.push(kt.name + " (bos)"); continue; }
        while (L.pageItems.length) L.pageItems[0].remove();
        kopyala(kt, L);
        var b = t.visibleBounds;
        var r = [Math.max(0, Math.floor(b[0])), Math.min(1080, Math.ceil(b[1])), Math.min(1920, Math.ceil(b[2])), Math.max(0, Math.floor(b[3]))];
        if (r[2] <= r[0] || r[1] <= r[3]) { atlanan.push(kt.name + " (ekran disinda)"); continue; }
        var ad = dosyaAdi(kt.name);
        png(t, r, ad);
        var en = r[2] - r[0], boy = r[1] - r[3], mx = (r[0] + r[2]) / 2, my = 1080 - (r[1] + r[3]) / 2;
        satirlar.push('{"ad":"' + ad + '","x":' + ((mx - 960) / 100).toFixed(3) + ',"y":' + ((540 - my) / 100).toFixed(3) + ',"en":' + (en / 100).toFixed(3) + ',"boy":' + (boy / 100).toFixed(3) + ',"sira":' + sira + "}");
        rapor += ad + " " + en + "x" + boy + "\n"; sira++;
    }
    // hepsi ust uste
    while (L.pageItems.length) L.pageItems[0].remove();
    for (k = d.layers.length - 1; k >= 0; k--) { var kk = d.layers[k]; if (/^k(\u0131|i)lavuz/i.test(kk.name) || !kk.visible) continue; kopyala(kk, L); }
    png(t, ekran, "AnaMenu");
    t.close(SaveOptions.DONOTSAVECHANGES);
    var f = new File(HEDEF + "YerlesimAnaMenuKatmanlar.json"); f.encoding = "UTF-8"; f.open("w"); f.write("[\n  " + satirlar.join(",\n  ") + "\n]\n"); f.close();
    return "tamam: " + sira + " katman + AnaMenu.png\n" + rapor + (atlanan.length ? "atlanan: " + atlanan.join(", ") : "");
}
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var cikti; try { cikti = calis(); } catch (e) { cikti = "HATA: " + e.message + " satir:" + e.line; }
app.userInteractionLevel = UserInteractionLevel.DISPLAYALERTS;
alert(cikti); cikti;
