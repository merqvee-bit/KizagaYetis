// kalan_kaynak.svg + depo.ai -> kalan_calisma belgesi (acik kalir). Asil .ai dosyalarina dokunmaz.
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var KOK = "C:/Users/Merve/Desktop/2B/Tasarim/illustrator/";
function acik(ad) { for (var i = 0; i < app.documents.length; i++) if (app.documents[i].name === ad) return app.documents[i]; return null; }
function kalin(p, n) { return p.name.split("_").join(" ").split(" ")[n]; }
var depo, belge, L, AB, KX, KY;

// Cizgiyi kaldirip sag alta kayan koyu kenar yapar (onceki paketlerle ayni stil)
function kenarStili(kap) {
    var liste = [], i;
    (function topla(k) { for (var j = 0; j < k.pageItems.length; j++) { var p = k.pageItems[j]; if (p.typename === "GroupItem") topla(p); else if (p.typename === "PathItem") liste.push(p); } })(kap);
    for (i = 0; i < liste.length; i++) {
        var y = liste[i]; if (!y.stroked || y.clipping) continue;
        if (!y.filled) { y.strokeWidth *= 0.8; continue; }
        var alt = y.duplicate(y, ElementPlacement.PLACEAFTER); alt.fillColor = y.strokeColor; alt.strokeWidth = 1.8; alt.strokeJoin = StrokeJoin.ROUNDENDJOIN; alt.translate(1.7, -2.8); y.stroked = false;
    }
}
function topla(kap, onek, liste) { for (var i = 0; i < kap.pageItems.length; i++) { var p = kap.pageItems[i]; if (p.name.indexOf(onek) === 0) liste.push(p); else if (p.typename === "GroupItem") topla(p, onek, liste); } return liste; }
function depodan(ad) { for (var i = 0; i < depo.layers[0].pageItems.length; i++) if (depo.layers[0].pageItems[i].name === ad) return depo.layers[0].pageItems[i]; throw new Error("depoda yok: " + ad); }
// Gruptan bolgeye: "asil" gorunen sinirlar icinde asil parcayi yerine koyar
function yerlestir(y) {
    var ad = kalin(y, 1), kb = y.geometricBounds, ayna = kalin(y, 3) === "F";
    var kolu = /Kol$/.test(ad), asil = depodan(kolu ? ad.replace(/Kol$/, "") : ad);
    var k = asil.duplicate(L, ElementPlacement.PLACEATBEGINNING); k.move(y, ElementPlacement.PLACEAFTER);
    if (ayna) k.resize(-100, 100);
    var b = k.visibleBounds, o = Math.min((kb[2] - kb[0]) / (b[2] - b[0]), (kb[1] - kb[3]) / (b[1] - b[3]));
    k.resize(o * 100, o * 100, true, true, true, true, o * 100);
    b = k.visibleBounds; k.translate((kb[0] + kb[2]) / 2 - (b[0] + b[2]) / 2, kb[3] - b[3]);
    if (kolu) { // sadece kollar ve eldeki sey: tezgahin onunde durur
        var kol = topla(k, "Kollar", []).concat(topla(k, "NoelKol", []))[0], kalan = [kol], i;
        for (i = 0; i < kol.parent.pageItems.length; i++) if (/^(Fiyonk|Pil)$/.test(kol.parent.pageItems[i].name)) kalan.push(kol.parent.pageItems[i]);
        for (i = 0; i < kalan.length; i++) kalan[i].move(k, ElementPlacement.PLACEBEFORE);
        k.remove();
    }
    y.remove();
}
function menuKoy(y) { // ana menu cizimi: ayni duzen, 1,08 kat, ortada
    var ad = kalin(y, 1), k = depodan(ad).duplicate(L, ElementPlacement.PLACEATBEGINNING), b0 = depodan(ad).visibleBounds;
    k.move(y, ElementPlacement.PLACEAFTER); k.resize(108, 108, true, true, true, true, 108);
    var b = k.visibleBounds, sx = AB[0] + 2 * 2320 + 420, sy = AB[1];
    var hx = sx + ((b0[0] + b0[2]) / 2 - KX) * 1.08, hy = sy - (1000 - ((b0[1] + b0[3]) / 2 - KY)) * 1.08;
    k.translate(hx - (b[0] + b[2]) / 2, hy - (b[1] + b[3]) / 2); y.remove();
}
function gri(kap, hedef, oran) { // rengi griye yaklastirir; hedef: [koyu, acik]
    function c(r) { if (!r || r.typename !== "RGBColor") return r; var l = (0.3 * r.red + 0.59 * r.green + 0.11 * r.blue) / 255, n = new RGBColor(), a = ["red", "green", "blue"];
        for (var i = 0; i < 3; i++) n[a[i]] = r[a[i]] * (1 - oran) + (hedef[0][i] + (hedef[1][i] - hedef[0][i]) * l) * oran; return n; }
    for (var i = 0; i < kap.pageItems.length; i++) { var p = kap.pageItems[i];
        if (p.typename === "GroupItem") gri(p, hedef, oran);
        else { var ic = p.typename === "CompoundPathItem" ? p.pathItems[0] : p; if (!ic || ic.clipping) continue; if (ic.filled) ic.fillColor = c(ic.fillColor); if (ic.stroked) ic.strokeColor = c(ic.strokeColor); } }
}
function calis() {
    var e = acik("kalan_kaynak.svg"); if (e) e.close(SaveOptions.DONOTSAVECHANGES);
    e = acik("kalan_cizimler.ai"); if (e) e.close(SaveOptions.DONOTSAVECHANGES);
    depo = acik("kalan_depo.ai") || app.open(new File(KOK + "kalan_depo.ai"));
    belge = app.open(new File(KOK + "kalan_kaynak.svg")); L = belge.layers[0]; AB = belge.artboards[0].artboardRect;
    var mn = depodan("MNoel").visibleBounds; KX = Math.round(mn[0] - 527); KY = Math.round(mn[1] - 735);
    var i, liste; kenarStili(L);
    liste = topla(L, "Yer", []); for (i = 0; i < liste.length; i++) yerlestir(liste[i]);
    liste = topla(L, "Menu", []); for (i = 0; i < liste.length; i++) menuKoy(liste[i]);
    liste = topla(L, "Cizim", []);
    for (i = 0; i < liste.length; i++) {
        if (/Soluk$/.test(liste[i].name)) gri(liste[i], [[104, 112, 146], [238, 241, 248]], 1);
        if (/Kilitli$/.test(liste[i].name)) gri(topla(liste[i], "KartGovde", [])[0], [[70, 84, 140], [214, 222, 240]], 0.82);
    }
    return "tamam AB " + AB.join(",") + " K " + KX + "," + KY + " cizim " + liste.length;
}
var cikti; try { cikti = calis(); } catch (e) { cikti = "HATA: " + e.message + " satir:" + e.line; }
app.userInteractionLevel = UserInteractionLevel.DISPLAYALERTS; cikti;
