// Once elle kopya al: sahne_noel_geldi.ai -> sahne_kopya.ai, anamenu.ai -> anamenu_kopya.ai, gorevler.ai -> gorevler_kopya.ai
// Onayli .ai KOPYALARINDAN ad verilmis parca deposu kurar: depo.ai
app.userInteractionLevel = UserInteractionLevel.DONTDISPLAYALERTS;
var S="C:/Users/Merve/Desktop/2B/Tasarim/illustrator/", T="C:/Users/Merve/Desktop/2B/Tasarim/illustrator/";
function acik(ad){for(var i=0;i<app.documents.length;i++)if(app.documents[i].name===ad)return app.documents[i];return null;}
function ac(ad){return acik(ad)||app.open(new File(S+ad));}
function cocuk(kap, ad) { for (var i = 0; i < kap.pageItems.length; i++) if (kap.pageItems[i].name === ad) return kap.pageItems[i]; throw new Error("yok: " + ad); }
function bul(kap, ad) { for (var i = 0; i < kap.pageItems.length; i++) { var p = kap.pageItems[i]; if (p.name === ad) return p; if (p.typename === "GroupItem") { var r = bul(p, ad); if (r) return r; } } return null; }
function aralik(a, b) { var s = []; for (var i = a; i <= b; i++) s.push(i); return s; }
function sec(g, n) { var s = []; for (var i = 0; i < n.length; i++) s.push(g.pageItems[n[i]]); return s; }
var depo, L, sayac=0;
function ekle(ad, ogeler) {
  var d=[],i; for(i=0;i<ogeler.length;i++) d.push(ogeler[i].duplicate(L, ElementPlacement.PLACEATEND));
  var g=L.groupItems.add(); for(i=0;i<d.length;i++) d[i].move(g, ElementPlacement.PLACEATEND); g.name=ad;
  return g;
}
function diz(g){ var b=g.visibleBounds, x=(sayac%8)*760, y=-Math.floor(sayac/8)*800; g.translate(x-b[0], y-b[1]); sayac++; return g; }
// karakter olcusundeki ek cizimi hedefe oturtur. f: {x,y: (0,0)'in yeri, s: olcek}
function oturt(svgL, ad, f, hedef, yer) {
  var k=bul(svgL, ad).duplicate(L, ElementPlacement.PLACEATBEGINNING); k.resize(f.s*100,f.s*100,true,true,true,true,f.s*100);
  var c=bul(k,"Cerceve"), b=c.geometricBounds; k.translate(f.x-b[0], f.y-b[1]); c.remove();
  if (hedef.typename==="GroupItem" && yer==="ustune") k.move(hedef, ElementPlacement.PLACEATBEGINNING); else k.move(hedef, ElementPlacement.PLACEBEFORE);
  return k;
}
function sigdir(g, kutu) { var b=g.visibleBounds, o=Math.min((kutu[2]-kutu[0])/(b[2]-b[0]), (kutu[1]-kutu[3])/(b[1]-b[3])); g.resize(o*100,o*100,true,true,true,true,o*100); b=g.visibleBounds; g.translate((kutu[0]+kutu[2])/2-(b[0]+b[2])/2, kutu[3]-b[3]); return g; }
function renk(h) { var c = new RGBColor(); c.red = parseInt(h.substr(0, 2), 16); c.green = parseInt(h.substr(2, 2), 16); c.blue = parseInt(h.substr(4, 2), 16); return c; }
function hex(c) { function h(v) { var t = Math.round(v).toString(16); return t.length < 2 ? "0" + t : t; } return c.typename === "RGBColor" ? h(c.red) + h(c.green) + h(c.blue) : ""; }
function boya(p, m) { if (p.typename === "GroupItem") { for (var i = 0; i < p.pageItems.length; i++) boya(p.pageItems[i], m); return; } if (p.typename !== "PathItem") return; if (p.filled && m[hex(p.fillColor)]) p.fillColor = renk(m[hex(p.fillColor)]); if (p.stroked && m[hex(p.strokeColor)]) p.strokeColor = renk(m[hex(p.strokeColor)]); }
function kenarStili(kap) {
    var liste = [], i;
    (function topla(k) { for (var j = 0; j < k.pageItems.length; j++) { var p = k.pageItems[j]; if (p.typename === "GroupItem") topla(p); else if (p.typename === "PathItem") liste.push(p); } })(kap);
    for (i = 0; i < liste.length; i++) {
        var y = liste[i]; if (!y.stroked || y.clipping) continue;
        if (!y.filled) { y.strokeWidth *= 0.8; continue; }
        var alt = y.duplicate(y, ElementPlacement.PLACEAFTER); alt.fillColor = y.strokeColor; alt.strokeWidth = 1.8; alt.strokeJoin = StrokeJoin.ROUNDENDJOIN; alt.translate(1.7, -2.8); y.stroked = false;
    }
}
function roketBoya(g) { var k=g.pageItems[5].pageItems[1].pageItems[1], b=g.visibleBounds; k.setEntirePath([[b[0]-20,b[1]+20],[b[2]+20,b[1]+20],[b[2]+20,b[3]-20],[b[0]-20,b[3]-20]]); k.closed=true;
  boya(g.pageItems[7],{"8a93a8":"a81e45"}); for(var i=8;i<=9;i++) boya(g.pageItems[i],{"c9ceda":"ffd93f","8a93a8":"c07a0c"}); for(i=10;i<=11;i++) boya(g.pageItems[i],{"dde2ec":"55bdf7","8a93a8":"2468b0"}); }
var robotRapor="";
function robotTamamla(g) { var i; for(i=0;i<g.pageItems.length;i++){var p=g.pageItems[i],b=p.visibleBounds,gb=g.visibleBounds; if(p.typename==="PathItem"&&p.filled) robotRapor+=i+":"+hex(p.fillColor)+" "+Math.round(b[0]-gb[0])+","+Math.round(gb[1]-b[1])+" "+Math.round(b[2]-b[0])+"|";}
  boya(g.pageItems[1],{"b9c2d3":"ffe14a"}); var pil=g.pageItems[20]; var y=pil.duplicate(g, ElementPlacement.PLACEATBEGINNING); y.translate(0,-72); }
function calis(){
  var e=acik("kalan_depo.ai"); if(e) e.close(SaveOptions.DONOTSAVECHANGES);
  e=acik("kalan_yuzler.svg"); if(e) e.close(SaveOptions.DONOTSAVECHANGES);
  var sh=ac("sahne_kopya.ai").layers[0], gr=ac("gorevler_kopya.ai").layers[0], mn=ac("anamenu_kopya.ai").layers[0];
  var p1=acik("paket1_kaynak.svg")||app.open(new File(T+"paket1_kaynak.svg")); var yz=app.open(new File(S+"kalan_yuzler.svg"));
  depo=app.documents.add(DocumentColorSpace.RGB, 1000, 1000); L=depo.layers[0];
  var i, par=function(n,ad){return cocuk(cocuk(gr,"G"+n+" "+ad),"Parcalar "+n);};
  var elf=sh.pageItems[0], noel=cocuk(sh,"NoelBaba_kollu");
  function elfYap(ad, yuz, kol, esya) {
    var g=ekle(ad,[elf]); var goz=bul(g,"gozPanik"), gb=goz.visibleBounds, s=(gb[2]-gb[0])/383, f={s:s, x:gb[0]-158.5*s, y:gb[1]+470.5*s};
    if (yuz) { oturt(yz.layers[0], yuz, f, goz, "once"); goz.remove(); }
    if (kol) { bul(g,"ElfKollar").remove();
      if (esya) { var d=depo.layers[0].pageItems.getByName(esya.ad).duplicate(L, ElementPlacement.PLACEATBEGINNING); if(esya.aci) d.rotate(esya.aci);
        var k=esya.kutu; sigdir(d,[f.x+k[0]*s, f.y-k[1]*s, f.x+k[2]*s, f.y-k[3]*s]); d.move(g, ElementPlacement.PLACEATBEGINNING); }
      oturt(yz.layers[0], kol, f, g, "ustune"); }
    return diz(g);
  }
  function noelYap(ad, ust, kolSolYok, gozSil) {
    var g=ekle(ad,[noel]).pageItems[0], i, yuz=g.pageItems[29].geometricBounds, s=(yuz[2]-yuz[0])/280, f={s:s, x:yuz[0]-640*s, y:yuz[1]+310*s};
    if (gozSil) { var eski=[]; for(i=19;i<=27;i++) eski.push(g.pageItems[i]); oturt(yz.layers[0],"NoelGozMutlu",f,g.pageItems[27],"once"); for(i=0;i<eski.length;i++) eski[i].remove(); g.pageItems[0].remove(); }
    if (kolSolYok) bul(g,"KolSol").remove();
    for (i=0;i<ust.length;i++) oturt(yz.layers[0],ust[i],f,g,"ustune");
    return diz(g.parent);
  }
  diz(ekle("Fiyonk", sec(par("04","Paketleme"),[0]))); diz(ekle("Pil", sec(par("05","RobotPili"),[25])));
  elfYap("ElfPanik"); elfYap("ElfEyvah","YuzEyvah","KollarEyvah"); elfYap("ElfFiyonklu","YuzMutlu","KollarHavada",{ad:"Fiyonk",kutu:[540,520,724,650]});
  elfYap("ElfPilli",null,"KollarHavada",{ad:"Pil",aci:70,kutu:[590,520,672,648]}); elfYap("ElfVerir","YuzSevgi","KollarVerir"); elfYap("ElfSevinc","YuzMutlu");
  noelYap("NoelNormal",[]); noelYap("NoelYiyor",["NoelYer","NoelKolYer"],true,true); noelYap("NoelMutlu",["NoelAgizMutlu"],false,true);
  noelYap("NoelAlir",["NoelAgizMutlu","NoelKolAl"],true,true); var kz=par("10","KizakParlatma"); diz(ekle("Kizak", sec(kz, aralik(14,25)))); diz(ekle("KizakOn", sec(kz,[14,15,16,17,18,23,24,25])));
  diz(ekle("AyiBiten", sec(par("07","Pamuk"),[10]))); diz(ekle("AyiAcik", sec(par("02","Dikme"),[2,3,4,5])));
  var rk=par("03","Boyama"); diz(ekle("RoketYarim", sec(rk,aralik(6,19)))); roketBoya(diz(ekle("RoketBoyali", sec(rk,aralik(6,19))))); 
  var kp=par("04","Paketleme"); diz(ekle("KutuAyili", sec(kp,aralik(2,25)))); diz(ekle("KagitRulo", sec(kp,[26])));
  diz(ekle("Robot", sec(par("05","RobotPili"),aralik(5,45)))); robotTamamla(diz(ekle("RobotBiten", sec(par("05","RobotPili"),aralik(5,45))))); diz(ekle("Fare", sec(par("06","Kurma"),aralik(3,31))));
  diz(ekle("Lokomotif", sec(par("08","Tren"),aralik(5,25)))); diz(ekle("Vagon", sec(par("08","Tren"),[4])));
  var ks=par("09","Ksilofon"); diz(ekle("Ksilofon", sec(ks,aralik(13,17).concat(aralik(20,52)))));
  diz(ekle("YilbasiAgaci",[cocuk(sh,"YilbasiAgaci")])); diz(ekle("Pencere",[cocuk(sh,"Pencere")])); diz(ekle("KamyonSus",[cocuk(sh,"Kamyon")]));
  diz(ekle("Ayicik",[sh.pageItems[3].pageItems[2]])); diz(ekle("Kurabiye",[bul(sh,"kurabiye")]));
  var sus=["IsikZinciri","CorapKirmizi","CorapYesil","CorapMor","HediyeYigini1","HediyeYigini2"]; for(i=0;i<sus.length;i++) { var sg=diz(ekle(sus[i],[bul(p1.layers[0],sus[i])])); if(sus[i].indexOf("Hediye")===0) kenarStili(sg); }
  // ana menu: yerleri bozulmasin diye dizilmez, oldugu yerde kalir (adi "M" ile baslar)
  var at=bul(mn,"atolye"); ekle("MEsya", sec(at,[0,1,4,5])); ekle("MNoel",[cocuk(mn,"NoelBaba")]); ekle("MElf",[cocuk(mn,"Elf")]); ekle("MTezgah", sec(bul(mn,"tezgah"),[0,1])); ekle("MKollar",[cocuk(mn,"ElfKollar")]); ekle("MZzz",[cocuk(mn,"Zzz")]);
  var ar=cocuk(mn,"Arayuz"); ekle("MYesil",[bul(ar,"cubukYesil")]); ekle("MPembe",[bul(ar,"cubuk")]); ekle("MLogo",[cocuk(ar,"LogoYeri").pageItems[1]]); 
  var o=new IllustratorSaveOptions(); depo.saveAs(new File(S+"kalan_depo.ai"),o);
  yz.close(SaveOptions.DONOTSAVECHANGES); p1.close(SaveOptions.DONOTSAVECHANGES);
  // gosterim
  depo.artboards[0].artboardRect=[-60,60,6100,-4060];
  var x=new ExportOptionsPNG24(); x.artBoardClipping=true; x.transparency=false; x.horizontalScale=40; x.verticalScale=40; x.matte=true;
  var mc=new RGBColor(); mc.red=190;mc.green=205;mc.blue=225; x.matteColor=mc; depo.exportFile(new File(S+"depo.png"),ExportType.PNG24,x);
  return "tamam "+L.pageItems.length+"\n"+robotRapor;
}
var c; try{c=calis();}catch(e){c="HATA "+e.message+" satir "+e.line;} app.userInteractionLevel = UserInteractionLevel.DISPLAYALERTS; c;
