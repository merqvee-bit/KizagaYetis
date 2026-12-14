// sahne_noel_geldi.ai icindeki parcalari tek tek PNG yapip Unity projesine yazar.
// Asil belgeyi DEGISTIRMEZ: her parca gecici bir belgeye kopyalanir, oradan disa aktarilir.
// Yazilar (Zaman, Skor ...) PNG'ye girmez; Unity'de yazilir. Elfin gogsundeki "E" cizimin parcasidir, kalir.
// Olcek %216, Unity'de 200 piksel = 1 birim: 1000 birimlik sayfa = 10,8 birim (kamera yuksekligi).
var ASIL = "sahne_noel_geldi.ai";
var HEDEF = "C:/Users/Merve/Desktop/2B/KizagaYetis/Assets/_Oyun/Sprites/";
var OLCEK = 216;
var tmp, asil, kayit = [], rapor = "";

function yv(a) { var s = []; for (var i = 0; i < a.length; i++) s.push(Math.round(a[i])); return s.join(","); }
function ozyineBul(kap, ad) {
    for (var i = 0; i < kap.pageItems.length; i++) {
        var p = kap.pageItems[i];
        if (p.name === ad) return p;
        if (p.typename === "GroupItem") { var r = ozyineBul(p, ad); if (r) return r; }
    }
    return null;
}
function yazisiVar(kap, metin) {
    for (var i = 0; i < kap.pageItems.length; i++) {
        var p = kap.pageItems[i];
        if (p.typename === "TextFrame" && p.contents === metin) return true;
        if (p.typename === "GroupItem" && yazisiVar(p, metin)) return true;
    }
    return false;
}
function yazilariSil(kap) {
    for (var i = kap.pageItems.length - 1; i >= 0; i--) {
        var p = kap.pageItems[i];
        if (p.typename === "TextFrame") p.remove();
        else if (p.typename === "GroupItem") yazilariSil(p);
    }
}
// --- Goz bebeklerini ayirma ---
// Karakter uc katmana bolunur: "alt" (bebeklerin arkasi), "bebek" (iris + gozbebegi + parlama), "ust" (bebeklerin onu:
// goz kapagi, sapka, sakal...). Unity'de ust uste konur, sadece "bebek" katmani saga sola kayar.
function hex(c) {
    if (!c || c.typename !== "RGBColor") return "";
    function h(v) { var t = Math.round(v).toString(16); return t.length < 2 ? "0" + t : t; }
    return "#" + h(c.red) + h(c.green) + h(c.blue);
}
function kesisir(a, b, payX, payY) { return !(a[2] < b[0] - payX || a[0] > b[2] + payX || a[1] < b[3] - payY || a[3] > b[1] + payY); }
function irisMi(p, renkler) {
    if (p.typename !== "PathItem" || !p.filled) return false;
    var h = hex(p.fillColor);
    for (var i = 0; i < renkler.length; i++) if (renkler[i] === h) return true;
    return false;
}
function irisleriTopla(kap, renkler, liste) {
    for (var i = 0; i < kap.pageItems.length; i++) {
        var p = kap.pageItems[i];
        if (irisMi(p, renkler)) liste.push(p.visibleBounds);
        else if (p.typename === "GroupItem") irisleriTopla(p, renkler, liste);
    }
}
function bebekMi(p, renkler, irisler) {
    if (irisMi(p, renkler)) return true;
    if (p.typename !== "PathItem" || !p.filled || hex(p.fillColor) !== "#ffffff" || p.width > 14) return false;
    for (var i = 0; i < irisler.length; i++) if (kesisir(p.visibleBounds, irisler[i], -1, -1)) return true; // iristeki beyaz parlama
    return false;
}
function bebekIcerir(p, renkler, irisler) {
    if (bebekMi(p, renkler, irisler)) return true;
    if (p.typename !== "GroupItem") return false;
    for (var i = 0; i < p.pageItems.length; i++) if (bebekIcerir(p.pageItems[i], renkler, irisler)) return true;
    return false;
}
// Onden arkaya duz liste: bebek iceren gruplar acilir, digerleri tek birim sayilir. Kirpma yollari atlanir.
function birimleriTopla(kap, renkler, irisler, liste) {
    for (var i = 0; i < kap.pageItems.length; i++) {
        var p = kap.pageItems[i];
        if (p.typename === "PathItem" && p.clipping) continue;
        if (bebekMi(p, renkler, irisler)) liste.push({ oge: p, bebek: true });
        else if (p.typename === "GroupItem" && bebekIcerir(p, renkler, irisler)) birimleriTopla(p, renkler, irisler, liste);
        else liste.push({ oge: p, bebek: false });
    }
}
function bosGruplariSil(kap) {
    for (var i = kap.pageItems.length - 1; i >= 0; i--) {
        var p = kap.pageItems[i];
        if (p.typename !== "GroupItem") continue;
        bosGruplariSil(p);
        var dolu = false;
        for (var j = 0; j < p.pageItems.length; j++) if (!(p.pageItems[j].typename === "PathItem" && p.pageItems[j].clipping)) dolu = true;
        if (!dolu) p.remove();
    }
}
function katmanAyikla(kap, renkler, hangi) {
    var irisler = [], liste = [], i, j;
    irisleriTopla(kap, renkler, irisler);
    birimleriTopla(kap, renkler, irisler, liste);
    var ilkBebek = -1;
    for (i = 0; i < liste.length; i++) if (liste[i].bebek) { ilkBebek = i; break; }
    if (ilkBebek < 0) throw new Error("goz bebegi bulunamadi");
    var silinecek = [];
    for (i = 0; i < liste.length; i++) {
        var katman;
        if (liste[i].bebek) katman = "bebek";
        else {
            var b = liste[i].oge.visibleBounds, onunde = false, arkasinda = false;
            for (j = 0; j < liste.length; j++) {
                if (!liste[j].bebek || !kesisir(b, liste[j].oge.visibleBounds, 30, 4)) continue;
                if (j > i) onunde = true; else arkasinda = true;
            }
            // Ic ice "? :" yazma: ExtendScript bunu soldan gruplar, sonuc yanlis cikar.
            if (onunde) katman = "ust";
            else if (arkasinda) katman = "alt";
            else if (i < ilkBebek) katman = "ust";
            else katman = "alt";
        }
        if (katman !== hangi) silinecek.push(liste[i].oge);
    }
    // Arkadan one dogru sil: Illustrator'da silinen ogenin ardindakilerin sirasi kayar, ondekilerinki kaymaz.
    for (i = silinecek.length - 1; i >= 0; i--) silinecek[i].remove();
    bosGruplariSil(kap);
}

function disaYuvarla(b) { return [Math.floor(b[0]), Math.ceil(b[1]), Math.ceil(b[2]), Math.floor(b[3])]; }

// ogeler: onden arkaya dizi. secenek: { rect, cikar:[adlar], yaziKalsin, sahnede }
function aktar(klasor, ad, ogeler, secenek) {
    secenek = secenek || {};
    var i;
    while (tmp.layers[0].pageItems.length) tmp.layers[0].pageItems[0].remove();
    for (i = 0; i < ogeler.length; i++) ogeler[i].duplicate(tmp.layers[0], ElementPlacement.PLACEATEND);
    if (secenek.cikar) for (i = 0; i < secenek.cikar.length; i++) { var c; while ((c = ozyineBul(tmp.layers[0], secenek.cikar[i]))) c.remove(); }
    if (!secenek.yaziKalsin) yazilariSil(tmp.layers[0]);
    if (secenek.katman) katmanAyikla(tmp.layers[0], secenek.gozRenkleri, secenek.katman);
    var r =secenek.rect ? secenek.rect : disaYuvarla(tmp.visibleBounds);
    tmp.artboards[0].artboardRect = r;
    var klasorNesnesi = new Folder(HEDEF + klasor);
    if (!klasorNesnesi.exists) klasorNesnesi.create();
    var o = new ExportOptionsPNG24();
    o.transparency = true; o.artBoardClipping = true; o.antiAliasing = true;
    o.horizontalScale = OLCEK; o.verticalScale = OLCEK;
    tmp.exportFile(new File(HEDEF + klasor + "/" + ad + ".png"), ExportType.PNG24, o);
    // Unity konumu: sayfa ortasi (500,500) = (0,0); 100 birim = 1,08 Unity birimi
    var mx = ((r[0] + r[2]) / 2 - 500) * 0.0108, my = ((r[1] + r[3]) / 2 - 500) * 0.0108;
    kayit.push('  {"ad":"' + ad + '","klasor":"' + klasor + '","x":' + mx.toFixed(3) + ',"y":' + my.toFixed(3) +
        ',"en":' + ((r[2] - r[0]) * 0.0108).toFixed(3) + ',"boy":' + ((r[1] - r[3]) * 0.0108).toFixed(3) +
        ',"sahnede":' + (secenek.sahnede ? "true" : "false") + '}');
    rapor += klasor + "/" + ad + " " + yv(r) + "\n";
    return r;
}

function calis() {
    asil = app.documents.getByName(ASIL);
    var kat = asil.layers[0], i, p, b;
    var elf, panel, noel, ayilar, agac, kamyon, tezgah, zaman, skor, dolap;
    var ikon = {}, canlar = [], dugmeler = [], arka = [], tezgahSonrasi = false;
    for (i = 0; i < kat.pageItems.length; i++) {
        p = kat.pageItems[i]; b = p.visibleBounds;
        if (tezgahSonrasi) {
            if (!dolap && p.typename === "GroupItem" && p.name === "" && b[0] > 100 && b[2] - b[0] < 900 && b[1] - b[3] > 200) dolap = p;
            else arka.push(p);
            continue;
        }
        if (p.name === "Tezgah") { tezgah = p; tezgahSonrasi = true; continue; }
        if (p.name === "NoelBaba_kollu") { noel = p; continue; }
        if (p.name === "YilbasiAgaci") { agac = p; continue; }
        if (p.name === "Kamyon") { kamyon = p; continue; }
        if (p.typename !== "GroupItem") continue;
        if (ozyineBul(p, "elfUst")) elf = p;
        else if (ozyineBul(p, "panel")) panel = p;
        else if (ozyineBul(p, "RafAyi_kollu")) ayilar = p;
        else if (ozyineBul(p, "iRobot")) ikon.IkonRobot = p;
        else if (ozyineBul(p, "iHediye")) ikon.IkonHediye = p;
        else if (ozyineBul(p, "iTeker")) ikon.IkonTeker = p;
        else if (ozyineBul(p, "tik")) ikon.IkonTik = p;
        else if (ozyineBul(p, "can")) canlar.push(p);
        else if (ozyineBul(p, "yuvarlakDugme")) dugmeler.push(p);
        else if (yazisiVar(p, "Zaman")) zaman = p;
        else if (yazisiVar(p, "Skor")) skor = p;
    }
    var eksik = [];
    if (!elf) eksik.push("elf"); if (!panel) eksik.push("panel"); if (!noel) eksik.push("NoelBaba_kollu");
    if (!ayilar) eksik.push("ayiciklar"); if (!agac) eksik.push("agac"); if (!kamyon) eksik.push("Kamyon");
    if (!tezgah) eksik.push("Tezgah"); if (!zaman) eksik.push("Zaman"); if (!skor) eksik.push("Skor"); if (!dolap) eksik.push("dolap");
    if (canlar.length !== 2) eksik.push("can x2 (" + canlar.length + ")");
    if (dugmeler.length !== 3) eksik.push("dugme x3 (" + dugmeler.length + ")");
    if (eksik.length) throw new Error("bulunamadi: " + eksik.join(", "));

    tmp = app.documents.add(DocumentColorSpace.RGB, 1000, 1000);

    // --- Sahne ---
    aktar("Sahne", "ArkaPlan", arka, { rect: [0, 1000, 1000, 0], sahnede: true });
    aktar("Sahne", "Dolap", [dolap], { sahnede: true });
    aktar("Sahne", "YilbasiAgaci", [agac], { sahnede: true });
    aktar("Sahne", "Tezgah", [tezgah], { sahnede: true });
    var ayiListe = [];
    for (i = 0; i < ayilar.pageItems.length; i++) ayiListe.push(ayilar.pageItems[i]);
    ayiListe.sort(function (a, c) { return c.width - a.width; }); // buyukten kucuge
    for (i = 0; i < ayiListe.length; i++) aktar("Sahne", "Ayicik" + (i + 1), [ayiListe[i]], { sahnede: true });

    // --- Karakterler (parcalar ayni tuvalde: ust uste konunca oturur) ---
    var nr = aktar("Karakter", "NoelBaba", [noel]);
    aktar("Karakter", "NoelBaba_Govde", [noel], { rect: nr, cikar: ["KolSol", "KolSag"] });
    aktar("Karakter", "NoelBaba_KolSol", [ozyineBul(noel, "KolSol")], { rect: nr });
    aktar("Karakter", "NoelBaba_KolSag", [ozyineBul(noel, "KolSag")], { rect: nr });
    var noelGoz = ["#1e2a4a", "#3f7fc2"];
    aktar("Karakter", "NoelBaba_Alt", [noel], { rect: nr, katman: "alt", gozRenkleri: noelGoz });
    aktar("Karakter", "NoelBaba_Bebekler", [noel], { rect: nr, katman: "bebek", gozRenkleri: noelGoz });
    aktar("Karakter", "NoelBaba_Ust", [noel], { rect: nr, katman: "ust", gozRenkleri: noelGoz });
    var er = aktar("Karakter", "Elf", [elf], { yaziKalsin: true });
    aktar("Karakter", "Elf_Govde", [elf], { rect: er, cikar: ["ElfKollar"], yaziKalsin: true });
    aktar("Karakter", "Elf_Kollar", [ozyineBul(elf, "ElfKollar")], { rect: er });
    var elfGoz = ["#3a120c", "#8a3a20"];
    aktar("Karakter", "Elf_Alt", [elf], { rect: er, cikar: ["ElfKollar"], yaziKalsin: true, katman: "alt", gozRenkleri: elfGoz });
    aktar("Karakter", "Elf_Bebekler", [elf], { rect: er, cikar: ["ElfKollar"], yaziKalsin: true, katman: "bebek", gozRenkleri: elfGoz });
    aktar("Karakter", "Elf_Ust", [elf], { rect: er, cikar: ["ElfKollar"], yaziKalsin: true, katman: "ust", gozRenkleri: elfGoz });

    // --- Arayuz (yazisiz) ---
    aktar("Arayuz", "ZamanCubugu", [zaman]);
    aktar("Arayuz", "SkorCubugu", [skor]);
    dugmeler.sort(function (a, c) { return c.visibleBounds[1] - a.visibleBounds[1] || a.visibleBounds[0] - c.visibleBounds[0]; }); // ustten alta, soldan saga
    aktar("Arayuz", "DugmeDurdur", [dugmeler[0]]);
    aktar("Arayuz", "DugmeSes", [dugmeler[1]]); // ucuncu dugme simdilik birebir ayni, aktarilmiyor
    aktar("Arayuz", "IkonBos", [ozyineBul(ikon.IkonTik, "madalya")]); // ici bos yuva
    canlar.sort(function (a, c) { return a.visibleBounds[0] - c.visibleBounds[0]; });
    aktar("Arayuz", "Can", [canlar[0]]);
    aktar("Arayuz", "CanSoluk", [canlar[1]]);
    for (var ad in ikon) aktar("Arayuz", ad, [ikon[ad]]);
    aktar("Arayuz", "Panel", [panel], { cikar: ["kurabiye"] });
    aktar("Arayuz", "Kurabiye", [ozyineBul(panel, "kurabiye")]);

    // --- Gorev: tekerlek ---
    aktar("Gorev", "Kamyon", [kamyon], { cikar: ["tekerlek"] });
    aktar("Gorev", "Tekerlek", [ozyineBul(kamyon, "tekerlek")]);

    tmp.close(SaveOptions.DONOTSAVECHANGES);
    var f = new File(HEDEF + "Yerlesim.json");
    f.encoding = "UTF-8"; f.open("w"); f.write("[\n" + kayit.join(",\n") + "\n]\n"); f.close();
    asil.activate();
    return rapor + "toplam:" + kayit.length + " | asil kaydedildi:" + asil.saved + " oge:" + kat.pageItems.length;
}
var eski = app.userInteractionLevel;
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var cikti;
try { cikti = calis(); } catch (e) { cikti = "HATA: " + e.message + " satir:" + e.line + "\n" + rapor; }
app.userInteractionLevel = eski;
cikti;
