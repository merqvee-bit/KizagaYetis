// cizgileri_azalt.jsx ile aynı iş, tek farkla: her şekil koyu kenar kopyasıyla birlikte
// kendi adını taşıyan bir gruba girer. Böylece şekli oynatınca kenarı da onunla gelir.
var KAYMA_X = 1.6, KAYMA_Y = -2.6, TASMA = 1.6;

function beyaza_yakin(r) { return r.typename === "RGBColor" && r.red > 245 && r.green > 245 && r.blue > 235; }

function calistir() {
    var doc = app.activeDocument;
    var liste = [], i;
    for (i = 0; i < doc.pathItems.length; i++) liste.push(doc.pathItems[i]);
    var cift = 0, ince = 0;
    for (i = 0; i < liste.length; i++) {
        var y = liste[i];
        if (y.clipping || !y.stroked || y.pathPoints.length < 2) continue;
        if (!y.closed && y.pathPoints.length === 2) y.filled = false; // düz çizgi siyah dolgu sanılmasın
        if (!y.filled) {
            if (y.strokeWidth <= 8) { y.strokeWidth = y.strokeWidth * 0.7; ince++; }
            continue;
        }
        var grup = y.parent.groupItems.add();
        grup.name = y.name ? y.name : "sekil";
        grup.move(y, ElementPlacement.PLACEBEFORE);
        var alt = y.duplicate();
        alt.name = "koyu_alt";
        alt.fillColor = y.strokeColor;
        alt.strokeWidth = beyaza_yakin(y.fillColor) ? TASMA * 2.4 : TASMA; // beyaz üstünde beyaz kaybolmasın
        alt.strokeJoin = StrokeJoin.ROUNDENDJOIN;
        alt.translate(KAYMA_X, KAYMA_Y);
        y.stroked = false;
        y.move(grup, ElementPlacement.PLACEATBEGINNING);
        alt.move(grup, ElementPlacement.PLACEATEND);
        cift++;
    }
    return "kenarli grup:" + cift + " inceltilen:" + ince;
}
calistir();
