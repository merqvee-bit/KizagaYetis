// Bir kez calisti (15 Aralik); anamenu_1920.ai varsa durur. Tekrar icin S klasorune kalan_cizimler.ai'nin kopyasi (kalan_kopya.ai) ve sahne_noel_geldi.ai'nin kopyasi (sahne_kopya.ai) konur.
// Ana menu 1920x1080, katmanli, elle duzenlenebilir: Tasarim/illustrator/anamenu_1920.ai
// Kaynak: kalan_cizimler.ai'nin KOPYASI (kalan_kopya.ai, icindeki "Cizim AnaMenu" = anamenu.ai cizimi + genisletilmis arka plan)
// ve sahne_noel_geldi.ai'nin KOPYASI (sahne_kopya.ai, oyundaki kollu Noel Baba). Asil dosyalara dokunmaz.
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var S = "C:/Users/Merve/Desktop/2B/Tasarim/illustrator/kopya/", T = "C:/Users/Merve/Desktop/2B/Tasarim/illustrator/";
function acik(ad) { for (var i = 0; i < app.documents.length; i++) if (app.documents[i].name === ad) return app.documents[i]; return null; }
function ac(ad) { return acik(ad) || app.open(new File(S + ad)); }
function renk(h) { var c = new RGBColor(); c.red = parseInt(h.substr(0, 2), 16); c.green = parseInt(h.substr(2, 2), 16); c.blue = parseInt(h.substr(4, 2), 16); return c; }

// --- goz bebegi ayirma (unity_aktar.jsx ile ayni kural) ---
function hex(c) { if (!c || c.typename !== "RGBColor") return ""; function h(v) { var t = Math.round(v).toString(16); return t.length < 2 ? "0" + t : t; } return "#" + h(c.red) + h(c.green) + h(c.blue); }
function kesisir(a, b, payX, payY) { return !(a[2] < b[0] - payX || a[0] > b[2] + payX || a[1] < b[3] - payY || a[3] > b[1] + payY); }
function irisMi(p, renkler) { if (p.typename !== "PathItem" || !p.filled) return false; var h = hex(p.fillColor); for (var i = 0; i < renkler.length; i++) if (renkler[i] === h) return true; return false; }
function irisleriTopla(kap, renkler, liste) { for (var i = 0; i < kap.pageItems.length; i++) { var p = kap.pageItems[i]; if (irisMi(p, renkler)) liste.push(p.visibleBounds); else if (p.typename === "GroupItem") irisleriTopla(p, renkler, liste); } }
function bebekMi(p, renkler, irisler, enFazla) {
    if (irisMi(p, renkler)) return true;
    if (p.typename !== "PathItem" || !p.filled || hex(p.fillColor) !== "#ffffff" || p.width > enFazla) return false;
    for (var i = 0; i < irisler.length; i++) if (kesisir(p.visibleBounds, irisler[i], -1, -1)) return true;
    return false;
}
function bebekIcerir(p, r, ir, e) { if (bebekMi(p, r, ir, e)) return true; if (p.typename !== "GroupItem") return false; for (var i = 0; i < p.pageItems.length; i++) if (bebekIcerir(p.pageItems[i], r, ir, e)) return true; return false; }
function birimleriTopla(kap, r, ir, e, liste) {
    for (var i = 0; i < kap.pageItems.length; i++) {
        var p = kap.pageItems[i];
        if (p.typename === "PathItem" && p.clipping) continue;
        if (bebekMi(p, r, ir, e)) liste.push({ oge: p, bebek: true });
        else if (p.typename === "GroupItem" && bebekIcerir(p, r, ir, e)) birimleriTopla(p, r, ir, e, liste);
        else liste.push({ oge: p, bebek: false });
    }
}
function bosGruplariSil(kap) {
    for (var i = kap.pageItems.length - 1; i >= 0; i--) {
        var p = kap.pageItems[i]; if (p.typename !== "GroupItem") continue;
        bosGruplariSil(p); var dolu = false;
        for (var j = 0; j < p.pageItems.length; j++) if (!(p.pageItems[j].typename === "PathItem" && p.pageItems[j].clipping)) dolu = true;
        if (!dolu) p.remove();
    }
}
function katmanAyikla(kap, renkler, hangi, enFazla) {
    var irisler = [], liste = [], i, j; irisleriTopla(kap, renkler, irisler); birimleriTopla(kap, renkler, irisler, enFazla, liste);
    var ilkBebek = -1; for (i = 0; i < liste.length; i++) if (liste[i].bebek) { ilkBebek = i; break; }
    if (ilkBebek < 0) throw new Error("goz bebegi bulunamadi");
    var silinecek = [];
    for (i = 0; i < liste.length; i++) {
        var katman;
        if (liste[i].bebek) katman = "bebek";
        else {
            var b = liste[i].oge.visibleBounds, onunde = false, arkasinda = false;
            for (j = 0; j < liste.length; j++) { if (!liste[j].bebek || !kesisir(b, liste[j].oge.visibleBounds, 30, 4)) continue; if (j > i) onunde = true; else arkasinda = true; }
            if (onunde) katman = "ust";
            else if (arkasinda) katman = "alt";
            else if (i < ilkBebek) katman = "ust";
            else katman = "alt";
        }
        if (katman !== hangi) silinecek.push(liste[i].oge);
    }
    for (i = silinecek.length - 1; i >= 0; i--) silinecek[i].remove();
    bosGruplariSil(kap);
}
function enGenisTen(kap, h, en) { // en genis "h" renkli yol (yuz)
    for (var i = 0; i < kap.pageItems.length; i++) { var p = kap.pageItems[i];
        if (p.typename === "GroupItem") en = enGenisTen(p, h, en);
        else if (p.typename === "PathItem" && p.filled && hex(p.fillColor) === h && (!en || p.width > en.width)) en = p; }
    return en;
}

var KATMAN = { arka: "arka plan", sus: "s\u00fcsler", agac: "a\u011fa\u00e7", noel: "Noel Baba", bebek: "Noel Baba g\u00f6z bebekleri", kapak: "Noel Baba g\u00f6z kapaklar\u0131",
    elf: "elf", tezgah: "tezgah", eller: "elf elleri", zzz: "Zzz", kilavuz: "k\u0131lavuz (PNG'ye \u00e7\u0131kmaz)" };
var SIRA = ["arka", "sus", "agac", "noel", "bebek", "kapak", "elf", "tezgah", "eller", "zzz", "kilavuz"]; // alttan uste

function calis() {
    var e = acik("anamenu_1920.ai"); if (e) throw new Error("anamenu_1920.ai zaten acik"); for (var u = app.documents.length - 1; u >= 0; u--) if (/^Untitled/.test(app.documents[u].name)) app.documents[u].close(SaveOptions.DONOTSAVECHANGES);
    if (new File(T + "anamenu_1920.ai").exists) throw new Error("anamenu_1920.ai zaten var, ustune yazilmaz");
    var kaynak = ac("kalan_kopya.ai").layers[0], am = null, i, j;
    for (i = 0; i < kaynak.pageItems.length; i++) if (kaynak.pageItems[i].name.split("_").join(" ") === "Cizim AnaMenu") am = kaynak.pageItems[i];
    var sh = ac("sahne_kopya.ai").layers[0], noel = null;
    for (i = 0; i < sh.pageItems.length; i++) if (sh.pageItems[i].name === "NoelBaba_kollu") noel = sh.pageItems[i];
    var abAd = null, kb = acik("kalan_kopya.ai"); kb.activate(); for (i = 0; i < kb.artboards.length; i++) if (kb.artboards[i].name.indexOf("AnaMenu") >= 0) abAd = kb.artboards[i].artboardRect;

    var d = app.documents.add(DocumentColorSpace.RGB, 1920, 1080), K = {}, ilk = d.layers[0];
    d.artboards[0].artboardRect = [0, 1080, 1920, 0]; d.artboards[0].name = "AnaMenu";
    for (i = 0; i < SIRA.length; i++) { var L = d.layers.add(); L.name = KATMAN[SIRA[i]]; K[SIRA[i]] = L; } // her eklenen en uste gelir
    ilk.remove();
    var dx = -abAd[0], dy = 1080 - abAd[1];

    // hangi parca hangi katmana (am icindeki sira: 0 en onde)
    function hedef(p, idx) {
        var ad = p.name;
        if (ad === "MZzz") return "zzz"; if (ad === "MKollar") return "eller"; if (ad === "MElf") return "elf"; if (ad === "MNoel") return null;
        if (ad === "YilbasiAgaci") return "agac";
        if (ad === "MTezgah" || idx <= 6) return "tezgah";
        if (/^(Corap|Hediye|Roket)/.test(ad)) return "sus";
        return "arka";
    }
    var kopyalar = [];
    for (i = am.pageItems.length - 1; i >= 0; i--) { // arkadan one: her kopya katmanin en ustune
        var p = am.pageItems[i], k = hedef(p, i); if (!k) continue;
        if (p.name === "MEsya") { // icinde: ayicik (sus); sifonyer, pencere ve duvardaki kar taneleri (arka)
            for (j = p.pageItems.length - 1; j >= 0; j--) { var q = p.pageItems[j], kk = q.name === "RafAyi" ? "sus" : "arka";
                var c = q.duplicate(K[kk], ElementPlacement.PLACEATBEGINNING); c.translate(dx, dy); }
            continue;
        }
        var c2 = p.duplicate(K[k], ElementPlacement.PLACEATBEGINNING); c2.translate(dx, dy);
        if (k === "agac") c2.name = "YilbasiAgaci";
    }
    // belgeler arasi kopyada konum kayar: duvari (1920x1080 mavi dikdortgen) ekranin tam ustune oturt, ayni kaymayi hepsine uygula
    var duvar = null; for (i = 0; i < K.arka.pageItems.length; i++) { var w = K.arka.pageItems[i]; if (w.typename === "PathItem" && w.filled && hex(w.fillColor) === "#a9e6f5" && Math.abs(w.width - 1920) < 2) duvar = w; }
    if (!duvar) throw new Error("duvar bulunamadi");
    var kx = -duvar.geometricBounds[0], ky = 1080 - duvar.geometricBounds[1];
    for (x in K) if (x !== "kilavuz") for (i = 0; i < K[x].pageItems.length; i++) K[x].pageItems[i].translate(kx, ky);
    var x;
    // eski menu Noel'inin yuzu: oyundaki kollu Noel ayni yuz boyuyla oraya oturur
    var mn = am.pageItems.getByName("MNoel"), yuzEski = enGenisTen(mn, "#ffcda8", null);
    if (!yuzEski) throw new Error("menu Noel yuzu bulunamadi");
    var yb = yuzEski.visibleBounds, hedefYuz = [yb[0] + dx, yb[1] + dy, yb[2] + dx, yb[3] + dy];
    var adlar = { noel: "NoelBaba", bebek: "NoelBaba_GozBebekleri", kapak: "NoelBaba_GozKapaklari" }, katman = { noel: "alt", bebek: "bebek", kapak: "ust" }, olcek = 0, x;
    for (x in adlar) {
        var n = noel.duplicate(K[x], ElementPlacement.PLACEATBEGINNING), yz = enGenisTen(n, "#ffcda8", null), b = yz.visibleBounds;
        olcek = (hedefYuz[2] - hedefYuz[0]) / (b[2] - b[0]) * 100;
        n.resize(olcek, olcek, true, true, true, true, olcek);
        b = yz.visibleBounds; n.translate((hedefYuz[0] + hedefYuz[2]) / 2 - (b[0] + b[2]) / 2, (hedefYuz[1] + hedefYuz[3]) / 2 - (b[1] + b[3]) / 2);
        n.name = adlar[x];
        katmanAyikla(K[x], ["#1e2a4a", "#3f7fc2"], katman[x], 14 * olcek / 100);
    }

    // kilavuz: baslik, dugme, logo ve ses yerleri (oyundaki yerler, SahneKurucuMenu.cs ve YerlesimAnaMenu.json)
    var KL = K.kilavuz, pembe = renk("ff00aa");
    function kutu(x0, y0, en, boy, yazi) { // ekran pikseli, y asagi
        var r = KL.pathItems.rectangle(1080 - y0, x0, en, boy); r.filled = false; r.stroked = true; r.strokeColor = pembe; r.strokeWidth = 3; r.strokeDashes = [14, 8];
        var t = KL.textFrames.add(); t.contents = yazi; t.textRange.characterAttributes.size = Math.min(30, boy * 0.4); t.textRange.characterAttributes.fillColor = pembe;
        var tb = t.visibleBounds; t.translate(x0 + en / 2 - (tb[0] + tb[2]) / 2, 1080 - y0 - boy / 2 - (tb[1] + tb[3]) / 2);
    }
    kutu(360, 2, 1200, 180, "Ba\u015fl\u0131k: K\u0131za\u011fa Yeti\u015f!");
    kutu(1761 - 134, 69 - 50, 268, 100, "Logo");
    kutu(60 - 37, 60 - 37, 74, 74, "Ses");
    var dug = ["Skorlar", "Oyna", "Rozetler", "\u00c7\u0131k\u0131\u015f*"];
    for (i = 0; i < 4; i++) kutu(318 + i * 328, 995.8 - 46, 300, 92, dug[i]);
    var not = KL.textFrames.add(); not.contents = "* \u00c7\u0131k\u0131\u015f taray\u0131c\u0131da yok; o zaman kalan \u00fc\u00e7 d\u00fc\u011fme ortalan\u0131r. Bu katman PNG'ye \u00e7\u0131kmaz.";
    not.textRange.characterAttributes.size = 20; not.textRange.characterAttributes.fillColor = pembe; not.left = 330; not.top = 1080 - 1050;
    KL.printable = false;

    d.saveAs(new File(T + "anamenu_1920.ai"), new IllustratorSaveOptions());
    var rapor = "kaydedildi, Noel olcek %" + olcek.toFixed(1) + "\n";
    for (i = 0; i < d.layers.length; i++) rapor += d.layers[i].name + ": " + d.layers[i].pageItems.length + "\n";
    return rapor;
}
var cikti; try { cikti = calis(); } catch (e) { cikti = "HATA: " + e.message + " satir:" + e.line; }
app.userInteractionLevel = UserInteractionLevel.DISPLAYALERTS; cikti;
