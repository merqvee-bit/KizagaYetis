// Dış çizgiyi azaltır: kapalı şekillerin çizgisini kaldırır, altına biraz kaymış koyu bir kopya koyar.
// Böylece çizgi sol üstte neredeyse kaybolur, sağ altta kalınlaşır. Arka planda hiç çizgi kalmaz.
var KAYMA_X = 1.6, KAYMA_Y = -2.6, TASMA = 1.6;

function ustKatmanAdi(oge) {
    var p = oge;
    while (p && p.typename !== "Document") {
        if (/^(ArkaPlan|Tezgah|Arayuz)/.test(p.name)) return p.name.replace(/_.*$/, "");
        p = p.parent;
    }
    return "";
}
function dugumVar(y) { return y.pathPoints.length > 1; }
// Düz çizgilerin alanı yoktur; SVG bunları siyah dolgulu sanır, çizgi olarak kalmalılar.
function duzCizgi(y) { return !y.closed && y.pathPoints.length === 2; }
function beyaza_yakin(r) { return r.typename === "RGBColor" && r.red > 245 && r.green > 245 && r.blue > 235; }

function calistir() {
    var doc = app.activeDocument;
    var liste = [], i;
    for (i = 0; i < doc.pathItems.length; i++) liste.push(doc.pathItems[i]);
    var golge = 0, silinen = 0, ince = 0;
    for (i = 0; i < liste.length; i++) {
        var y = liste[i];
        if (y.clipping || !y.stroked || !dugumVar(y)) continue;
        var bolum = ustKatmanAdi(y);
        if (bolum === "Arayuz") continue;
        if (duzCizgi(y)) y.filled = false;
        if (!y.filled) {
            if (bolum !== "ArkaPlan" && y.strokeWidth <= 8) { y.strokeWidth = y.strokeWidth * 0.7; ince++; }
            continue;
        }
        if (bolum === "ArkaPlan" || bolum === "Tezgah") { y.stroked = false; silinen++; continue; }
        var alt = y.duplicate(y, ElementPlacement.PLACEAFTER);
        alt.name = "koyu_alt";
        alt.fillColor = y.strokeColor;
        alt.strokeWidth = beyaza_yakin(y.fillColor) ? TASMA * 2.4 : TASMA; // beyaz üstünde beyaz kaybolmasın
        alt.strokeJoin = StrokeJoin.ROUNDENDJOIN;
        alt.translate(KAYMA_X, KAYMA_Y);
        y.stroked = false;
        golge++;
    }
    return "golge:" + golge + " arka plan cizgisiz:" + silinen + " inceltilen:" + ince;
}
calistir();
