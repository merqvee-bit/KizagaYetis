// Yumuşak (çizgisiz, kağıt dokulu) tarz: SVG'yi açar, yazı fontunu düzeltir,
// en üste kağıt dokusunu koyar, .ai ve .png olarak kaydeder.
var KLASOR = "C:/Users/Merve/Desktop/2B/Tasarim/illustrator/";
var AD = "sahne_yumusak";

function calistir() {
    var eski = app.userInteractionLevel;
    app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
    var doc = app.open(new File(KLASOR + AD + "_kaynak.svg"));

    var font = null, i;
    try { font = app.textFonts.getByName("ComicSansMS-Bold"); } catch (e) {}
    if (font) for (i = 0; i < doc.textFrames.length; i++) doc.textFrames[i].textRange.characterAttributes.textFont = font;

    var ab = doc.artboards[0].artboardRect; // sol, üst, sağ, alt
    var katman = doc.layers.add();
    katman.name = "Doku";
    var doku = katman.placedItems.add();
    doku.file = new File(KLASOR + "doku_kagit.png");
    doku.width = ab[2] - ab[0];
    doku.height = ab[1] - ab[3];
    doku.position = [ab[0], ab[1]];
    doku.embed();

    doc.saveAs(new File(KLASOR + AD + ".ai"), new IllustratorSaveOptions());
    var png = new ExportOptionsPNG24();
    png.artBoardClipping = true;
    png.antiAliasing = true;
    png.transparency = false;
    doc.exportFile(new File(KLASOR + AD + ".png"), ExportType.PNG24, png);
    app.userInteractionLevel = eski;
    return "tamam: yazi " + doc.textFrames.length + ", font " + (font ? font.name : "yok") + ", sayfa " + (ab[2] - ab[0]) + "x" + (ab[1] - ab[3]);
}
calistir();
