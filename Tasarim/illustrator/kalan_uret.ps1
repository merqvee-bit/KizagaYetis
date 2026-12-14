$kok='C:\Users\Merve\Desktop\2B\Tasarim\illustrator'
[Threading.Thread]::CurrentThread.CurrentCulture='en-US'
$script:no=0; $script:kirp=''
# Depodaki parcanin yeri: kutuya sigar, alt ortaya oturur. F: ayna
function Yer($ad,$x,$y,$w,$h,$ek=''){ $script:no++; "<rect id=`"Yer_${ad}_$($script:no)$(if($ek){'_'+$ek})`" x=`"$x`" y=`"$y`" width=`"$w`" height=`"$h`" fill=`"#010203`"/>" }
$Boya=@{ mor='#B57BF2','#CDA0FA','#FF7C9A'; mavi='#55BDF7','#8ED4FF','#FFE066'; kirmizi='#FF5C7A','#FF8CA1','#FFF8E6'; yesil='#4FD6A0','#8FEBC8','#FF7C9A'; sari='#FFD93F','#FFE98A','#B57BF2'; turuncu='#FF9F45','#FFC27D','#FFF8E6'; krem='#FFEBCB','#FFF8E6','#FF5C7A' }
# Arka plan kutusu (cizgisiz). $alt = tabanin y'si
function Kutu($x,$alt,$w,$h,$renk,$fiyonk=$false){ $c=$Boya[$renk]; $y=$alt-$h; $l=[Math]::Round($h*0.24); $rw=[Math]::Round($w*0.17); $rx=$x+($w-$rw)/2; $mx=$x+$w/2
 $o="<g><rect x=`"$x`" y=`"$($y+4)`" width=`"$w`" height=`"$($h-4)`" rx=`"5`" fill=`"$($c[0])`"/><rect x=`"$($x+$w*0.84)`" y=`"$($y+8)`" width=`"$($w*0.16)`" height=`"$($h-10)`" fill=`"#3A1F66`" opacity=`".14`"/><rect x=`"$rx`" y=`"$y`" width=`"$rw`" height=`"$h`" fill=`"$($c[2])`"/><rect x=`"$($x-5)`" y=`"$y`" width=`"$($w+10)`" height=`"$l`" rx=`"6`" fill=`"$($c[1])`"/><rect x=`"$rx`" y=`"$y`" width=`"$rw`" height=`"$l`" fill=`"$($c[2])`"/>"
 if($fiyonk){ $o+="<g transform=`"translate($mx $($y+2)) scale($([Math]::Round($w/170,3)))`" fill=`"$($c[2])`"><path d=`"M0 0C-34 -44 -74 -24 -60 10C-48 26 -18 14 0 0ZM0 0C34 -44 74 -24 60 10C48 26 18 14 0 0Z`"/><circle r=`"13`"/></g>" }
 $o+'</g>' }
function Kar($x,$y,$r,$renk){ "<g stroke=`"$renk`" stroke-width=`"5`" stroke-linecap=`"round`" fill=`"none`"><path d=`"M$x $($y-$r)L$x $($y+$r)M$($x-$r*.87) $($y-$r/2)L$($x+$r*.87) $($y+$r/2)M$($x+$r*.87) $($y-$r/2)L$($x-$r*.87) $($y+$r/2)`"/></g>" }
function Zemin($z1,$z2){ $o="<rect y=`"648`" width=`"1920`" height=`"432`" fill=`"$z1`"/>"; for($i=0;$i -lt 15;$i++){ $o+="<rect x=`"$($i*135)`" y=`"$(648+($i%2)*108)`" width=`"$([Math]::Min(135,1920-$i*135))`" height=`"108`" fill=`"$z2`"/>" }; $o }
function Duvar($a,$b,$z1,$z2,$kar){ $o="<rect width=`"1920`" height=`"1080`" fill=`"$a`"/>"
 for($i=0;$i -lt 10;$i++){ $x=97.2+$i*194.4; $o+="<rect x=`"$x`" y=`"0`" width=`"$([Math]::Min(97.2,1920-$x))`" height=`"669.6`" fill=`"$b`"/>" }
 $o+(Zemin $z1 $z2)+$(if($kar){(Kar 110 330 21 $kar)+(Kar 300 250 17 $kar)+(Kar 1850 330 17 $kar)}) }
function Tezgah($y){ "<rect x=`"-20`" y=`"$y`" width=`"1960`" height=`"$(1100-$y)`" fill=`"#E58A4B`"/><rect x=`"-20`" y=`"$y`" width=`"1960`" height=`"41`" fill=`"#FFB877`"/>" }
function Cam($x,$y,$ol=1){ "<g transform=`"translate($x $y) scale($ol)`"><rect x=`"-9`" y=`"-30`" width=`"18`" height=`"34`" fill=`"#7A5A78`"/><path d=`"M0 -250L-46 -168L-26 -172L-66 -98L-40 -102L-84 -22C-40 -12 40 -12 84 -22L40 -102L66 -98L26 -172L46 -168Z`" fill=`"#3C7FA8`"/><path d=`"M0 -250L-46 -168C-30 -166 -24 -184 -12 -182C0 -180 4 -168 18 -174C30 -178 34 -166 46 -168Z`" fill=`"#E6F3FF`"/></g>" }
function Noktalar($liste,$renk){ $o="<g fill=`"$renk`">"; foreach($n in $liste){ $o+="<circle cx=`"$($n[0])`" cy=`"$($n[1])`" r=`"$($n[2])`"/>" }; $o+'</g>' }
$KAR1=@(60,60,7),@(180,150,5),@(300,70,6),@(420,190,7),@(130,260,6),@(560,90,5),@(700,200,7),@(840,60,6),@(960,160,5),@(1090,90,7),@(1220,210,6),@(1350,70,5),@(1480,170,7),@(1600,60,6),@(1730,150,5),@(1860,90,7),@(60,400,6),@(240,360,5),@(380,470,6),@(620,350,6),@(790,420,5),@(1010,330,7),@(1170,400,5),@(1400,350,6),@(1560,420,7),@(1690,330,5),@(1840,400,6)

# ---------- ODALAR ----------
function Oda1(){ Duvar '#A9E6F5' '#98DCEF' '#FFE9A8' '#FFDF8C' '#C6F2FB' }
function Oda2($raf=$true){ $o=(Duvar '#E6D8FC' '#DACAF8' '#FFE6D6' '#FFD8C4' ''); if(-not $raf){ return $o }
 $o+=(Yer 'Pencere' 574.2 62 292 308)+(Kar 110 330 21 '#F3EAFF')+(Kar 270 210 17 '#F3EAFF')
 # kurdele askisi (agacin yeri)
 $o+='<g><rect x="352" y="112" width="196" height="16" rx="8" fill="#D98A4E"/>'
 $o+='<path d="M404 140L404 330L392 316L380 330L380 140Z" fill="#E8476A"/><path d="M462 140L462 392L450 378L438 392L438 140Z" fill="#E8B92A"/><path d="M520 140L520 300L508 286L496 300L496 140Z" fill="#2FB386"/>'
 foreach($r in @(392,'#FF5C7A','#FF8CA1'),@(450,'#FFD93F','#FFE98A'),@(508,'#4FD6A0','#8FEBC8')){ $o+="<rect x=`"$($r[0]-26)`" y=`"92`" width=`"52`" height=`"56`" rx=`"12`" fill=`"$($r[1])`"/><rect x=`"$($r[0]-26)`" y=`"92`" width=`"14`" height=`"56`" rx=`"7`" fill=`"$($r[2])`"/>" }
 $o+='</g>'
 # kagit rulolari sepeti
 $o+='<g><g transform="rotate(-9 430 640)"><rect x="396" y="440" width="46" height="260" rx="10" fill="#55BDF7"/><ellipse cx="419" cy="446" rx="23" ry="10" fill="#2E86C9"/><path d="M396 500L442 480L442 506L396 526ZM396 570L442 550L442 576L396 596Z" fill="#8ED4FF"/></g><g transform="rotate(8 520 640)"><rect x="492" y="430" width="46" height="260" rx="10" fill="#FF5C7A"/><ellipse cx="515" cy="436" rx="23" ry="10" fill="#B8305A"/><g fill="#FFF8E6"><circle cx="507" cy="490" r="6"/><circle cx="525" cy="530" r="6"/><circle cx="507" cy="570" r="6"/></g></g><rect x="444" y="402" width="48" height="280" rx="10" fill="#FFD93F"/><ellipse cx="468" cy="408" rx="24" ry="10" fill="#C98A12"/><path d="M468 470L474 483L488 484L477 493L481 507L468 499L455 507L459 493L448 484L462 483ZM468 540L474 553L488 554L477 563L481 577L468 569L455 577L459 563L448 554L462 553Z" fill="#FFF3B0"/>'
 $o+='<path d="M372 600L568 600L548 757C546 766 540 770 532 770L408 770C400 770 394 766 392 757Z" fill="#E39A58"/><path d="M380 640L562 640L559 664L383 664ZM388 700L554 700L551 724L391 724Z" fill="#CC8142"/><rect x="362" y="586" width="216" height="30" rx="12" fill="#F7BE7D"/></g>'
 # kutu raflari (dolabin yeri)
 $o+='<rect x="904" y="78" width="572" height="690" rx="14" fill="#F5AE6B"/><rect x="928" y="102" width="524" height="650" fill="#C97F49"/><rect x="928" y="96" width="524" height="20" fill="#B06A38"/>'
 $o+=(Kutu 948 264 104 92 'kirmizi' $true)+(Kutu 1074 264 78 118 'mavi')+(Kutu 1180 264 120 76 'sari' $true)+(Kutu 1330 264 96 104 'yesil')
 $o+=(Kutu 950 430 88 110 'yesil')+(Kutu 1060 430 130 70 'mor' $true)+(Kutu 1222 430 84 112 'turuncu')+(Kutu 1330 430 100 84 'krem' $true)
 $o+=(Kutu 948 596 126 84 'sari')+(Kutu 1102 596 92 112 'krem' )+(Kutu 1222 596 92 80 'kirmizi')+(Kutu 1340 596 88 106 'mor')
 $o+=(Kutu 952 750 150 112 'mavi' )+(Kutu 1136 750 120 92 'yesil')+(Kutu 1288 750 138 112 'turuncu')
 foreach($y in 264,430,596){ $o+="<rect x=`"928`" y=`"$($y+14)`" width=`"524`" height=`"18`" fill=`"#B06A38`"/><rect x=`"922`" y=`"$y`" width=`"536`" height=`"20`" fill=`"#FBC78D`"/>" }
 $o+='<rect x="890" y="66" width="600" height="30" rx="10" fill="#FBC78D"/><rect x="904" y="750" width="572" height="20" rx="4" fill="#E0945A"/>'
 # sagdaki kagit askisi
 $o+='<g><rect x="1556" y="116" width="20" height="300" rx="8" fill="#D98A4E"/><rect x="1820" y="116" width="20" height="300" rx="8" fill="#D98A4E"/>'
 $o+='<path d="M1584 170L1812 170L1812 250L1793 236L1774 250L1755 236L1736 250L1717 236L1698 250L1679 236L1660 250L1641 236L1622 250L1603 236L1584 250Z" fill="#FF5C7A"/><rect x="1540" y="146" width="316" height="46" rx="14" fill="#FF8CA1"/><g fill="#FFF8E6"><circle cx="1620" cy="212" r="7"/><circle cx="1680" cy="212" r="7"/><circle cx="1740" cy="212" r="7"/><circle cx="1788" cy="212" r="7"/></g>'
 $o+='<path d="M1584 334L1812 334L1812 414L1793 400L1774 414L1755 400L1736 414L1717 400L1698 414L1679 400L1660 414L1641 400L1622 414L1603 400L1584 414Z" fill="#55BDF7"/><path d="M1584 366L1812 366L1812 380L1584 380Z" fill="#E6F8FF"/><rect x="1540" y="310" width="316" height="46" rx="14" fill="#8ED4FF"/></g>'
 $o }
function Plaka($a,$b,$c){ $o="<rect width=`"1920`" height=`"1080`" fill=`"$a`"/>"; for($i=0;$i -lt 5;$i++){ $o+="<rect y=`"$(64.8+$i*129.6)`" width=`"1920`" height=`"64.8`" fill=`"$b`"/>" }
 foreach($q in @(150,0),@(1120,0),@(520,1),@(1660,1),@(260,2),@(1500,2),@(90,3),@(1790,3),@(470,4),@(1580,4),@(210,5),@(1400,5),@(60,6),@(1700,6),@(340,7),@(1530,8),@(140,9),@(1830,9)){ $o+="<rect x=`"$($q[0])`" y=`"$($q[1]*64.8)`" width=`"6`" height=`"64.8`" fill=`"$c`"/>" }; $o }
# Garaj kapisi: ic bosluk x..x+w, ustten ust, zemin cizgisi 648
function Kapi($x,$ust,$w){ $script:no++; $id="kapi$($script:no)"; $h=648-$ust; $r=$x+$w
 $script:kirp+="<clipPath id=`"$id`"><rect x=`"$x`" y=`"$ust`" width=`"$w`" height=`"$h`"/></clipPath>"
 $o="<path d=`"M$($x-40) 648L$($x-40) $($ust-14)C$($x-40) $($ust-32) $($x-32) $($ust-40) $($x-14) $($ust-40)L$($r+14) $($ust-40)C$($r+32) $($ust-40) $($r+40) $($ust-32) $($r+40) $($ust-14)L$($r+40) 648Z`" fill=`"#F7BE7D`"/><rect x=`"$($x-10)`" y=`"$($ust-10)`" width=`"$($w+20)`" height=`"$($h+10)`" fill=`"#D98A4E`"/>"
 $o+="<g clip-path=`"url(#$id)`"><rect x=`"$x`" y=`"$ust`" width=`"$w`" height=`"$h`" fill=`"#5566C4`"/><circle cx=`"$($r-130)`" cy=`"$($ust+190)`" r=`"46`" fill=`"#FFF3B0`"/><circle cx=`"$($r-148)`" cy=`"$($ust+176)`" r=`"9`" fill=`"#FFE48A`"/><circle cx=`"$($r-112)`" cy=`"$($ust+206)`" r=`"7`" fill=`"#FFE48A`"/>"
 $o+="<path d=`"M$x 520C$($x+$w*.18) 440 $($x+$w*.34) 450 $($x+$w*.5) 500C$($x+$w*.68) 440 $($x+$w*.86) 430 $r 500L$r 660L$x 660Z`" fill=`"#C3D6F6`"/>"
 $o+=(Cam ($x+76) 560 .9)+(Cam ($r-70) 570 .95)+(Cam ($r-200) 560 .65)
 $o+="<path d=`"M$x 570C$($x+$w*.25) 530 $($x+$w*.4) 590 $($x+$w*.62) 560C$($x+$w*.8) 540 $($x+$w*.9) 560 $r 580L$r 660L$x 660Z`" fill=`"#F3FBFF`"/>"
 $o+=(Noktalar @(@(($x+60),($ust+130),7),@(($x+170),($ust+200),6),@(($x+260),($ust+140),5),@(($x+340),($ust+250),7),@(($x+$w*.5),($ust+160),6),@(($x+$w*.6),($ust+290),7),@(($x+$w*.72),($ust+140),5),@(($x+120),($ust+320),6),@(($x+$w*.45),($ust+360),5),@(($r-240),($ust+230),6),@(($r-50),($ust+300),6)) '#FFFFFF')
 for($i=0;$i -lt 3;$i++){ $o+="<rect x=`"$x`" y=`"$($ust+$i*34)`" width=`"$w`" height=`"34`" fill=`"$(@('#FF5C7A','#FF8CA1','#FF5C7A')[$i])`"/>" }
 $o+="<rect x=`"$x`" y=`"$($ust+96)`" width=`"$w`" height=`"12`" fill=`"#C93A5C`"/></g><rect x=`"$($x+$w/2-34)`" y=`"$($ust+80)`" width=`"68`" height=`"14`" rx=`"7`" fill=`"#FFD93F`"/>"
 $o }
function Aletler($x,$y){ # duvardaki alet tahtasi 200x270
 "<g transform=`"translate($x $y)`"><rect width=`"200`" height=`"270`" rx=`"14`" fill=`"#F7BE7D`"/><rect x=`"14`" y=`"14`" width=`"172`" height=`"242`" rx=`"8`" fill=`"#E5A45C`"/><rect x=`"46`" y=`"66`" width=`"16`" height=`"150`" rx=`"7`" fill=`"#B5601C`"/><rect x=`"28`" y=`"46`" width=`"52`" height=`"30`" rx=`"8`" fill=`"#5F7090`"/><path d=`"M94 92L94 206C94 222 112 222 112 206L112 92C124 84 126 64 114 52L114 72L92 72L92 52C80 64 82 84 94 92Z`" transform=`"translate(6 0)`" fill=`"#C9D3E6`"/><circle cx=`"109`" cy=`"204`" r=`"5`" fill=`"#E5A45C`"/><rect x=`"147`" y=`"44`" width=`"20`" height=`"74`" rx=`"9`" fill=`"#FF5C7A`"/><rect x=`"153`" y=`"116`" width=`"8`" height=`"84`" fill=`"#C9D3E6`"/><rect x=`"149`" y=`"196`" width=`"16`" height=`"18`" rx=`"3`" fill=`"#9DAAC4`"/></g>" }
function GarajRafi($x,$y){ # boya kutulari ve fener
 "<g transform=`"translate($x $y)`"><path d=`"M40 152L64 152L40 190ZM290 152L266 152L290 190Z`" fill=`"#D98A4E`"/><rect y=`"130`" width=`"330`" height=`"22`" rx=`"8`" fill=`"#F7BE7D`"/><g><rect x=`"22`" y=`"62`" width=`"74`" height=`"68`" rx=`"7`" fill=`"#F4F6FC`"/><rect x=`"22`" y=`"84`" width=`"74`" height=`"28`" fill=`"#FF5C7A`"/><rect x=`"17`" y=`"54`" width=`"84`" height=`"14`" rx=`"7`" fill=`"#DDE4F2`"/></g><g><rect x=`"112`" y=`"62`" width=`"74`" height=`"68`" rx=`"7`" fill=`"#F4F6FC`"/><rect x=`"112`" y=`"84`" width=`"74`" height=`"28`" fill=`"#FFD93F`"/><rect x=`"107`" y=`"54`" width=`"84`" height=`"14`" rx=`"7`" fill=`"#DDE4F2`"/></g><g><path d=`"M238 34C238 12 282 12 282 34`" fill=`"none`" stroke=`"#5F7090`" stroke-width=`"6`"/><path d=`"M232 46L288 46L280 32L240 32Z`" fill=`"#5F7090`"/><rect x=`"236`" y=`"46`" width=`"48`" height=`"70`" fill=`"#FFF3B0`"/><circle cx=`"260`" cy=`"84`" r=`"15`" fill=`"#FFC84A`"/><rect x=`"228`" y=`"114`" width=`"64`" height=`"16`" rx=`"5`" fill=`"#5F7090`"/></g></g>" }
function Oda3($ic=$true){ $o=(Plaka '#BBD0EE' '#AFC5E7' '#A2B9DE')+(Zemin '#E3E6F3' '#D3D8EA'); if(-not $ic){ return $o }
 $o+=(Kapi 640 96 720)+(Aletler 380 120)+(GarajRafi 1500 150)
 $o+='<path d="M600 648L1400 648L1440 690C1380 682 1330 700 1260 690C1180 680 1120 704 1030 692C940 682 880 704 790 692C700 682 640 698 560 690Z" fill="#F3FBFF"/><ellipse cx="1000" cy="752" rx="330" ry="17" fill="#C3CADF"/>'
 $o+=(Yer 'Kizak' 690 330 620 425)
 $o+='<g><path d="M1462 640C1462 610 1538 610 1538 640" fill="none" stroke="#B5703A" stroke-width="12"/><rect x="1410" y="640" width="180" height="104" rx="12" fill="#FF8326"/><rect x="1402" y="632" width="196" height="34" rx="10" fill="#FFB05E"/><rect x="1484" y="654" width="32" height="26" rx="6" fill="#FFF3B0"/></g>'
 $o }

# ---------- HIKAYE ----------
function Saat($x,$y,$ol,$cin=$true){ $o="<g transform=`"translate($x $y) scale($ol)`" stroke-linejoin=`"round`" stroke-linecap=`"round`">"
 if($cin){ $o+="<path d=`"M-62 78L-80 106M62 78L80 106`" stroke=`"#A81E45`" stroke-width=`"18`" fill=`"none`"/><path d=`"M-92 -54C-104 -92 -66 -120 -34 -100ZM92 -54C104 -92 66 -120 34 -100Z`" fill=`"#FFD93F`" stroke=`"#C07A0C`" stroke-width=`"5`"/><path d=`"M0 -96L0 -122`" stroke=`"#C07A0C`" stroke-width=`"11`" fill=`"none`"/><circle cy=`"-126`" r=`"11`" fill=`"#FFD93F`" stroke=`"#C07A0C`" stroke-width=`"5`"/><circle r=`"96`" fill=`"#FF5C7A`" stroke=`"#A81E45`" stroke-width=`"5`"/>" } else { $o+="<circle r=`"96`" fill=`"#FF5C7A`"/>" }
 $o+"<circle r=`"72`" fill=`"#FFFDF4`"/><g fill=`"#4B3563`"><circle cy=`"-58`" r=`"6`"/><circle cy=`"58`" r=`"6`"/><circle cx=`"58`" r=`"6`"/><circle cx=`"-58`" r=`"6`"/></g><path d=`"M0 0L-16 -32M0 0L-4 -47`" stroke=`"#4B3563`" stroke-width=`"11`" fill=`"none`"/><circle r=`"8`" fill=`"#FF5C7A`"/><path d=`"M-76 -38C-68 -54 -56 -66 -42 -74`" stroke=`"#FFC6D0`" stroke-width=`"10`" fill=`"none`"/></g>" }
function Kalp($x,$y,$ol,$aci=0,$renk='#FF5C7A'){ "<g transform=`"translate($x $y) rotate($aci) scale($ol)`"><path d=`"M0 40C-52 6 -46 -42 -18 -42C-6 -42 0 -34 0 -24C0 -34 6 -42 18 -42C46 -42 52 6 0 40Z`" fill=`"$renk`"/><path d=`"M-28 -16C-28 -24 -24 -29 -18 -30`" stroke=`"#FFD9E0`" stroke-width=`"7`" stroke-linecap=`"round`" fill=`"none`"/></g>" }
function Golge($liste){ $o='<g fill="#D67B3E">'; foreach($q in $liste){ $o+="<ellipse cx=`"$($q[0])`" cy=`"$($q[1])`" rx=`"$($q[2])`" ry=`"13`"/>" }; $o+'</g>' }
$h1=(Oda1)+(Yer 'Pencere' 250 62 292 308)+(Yer 'Pencere' 1378 62 292 308)+(Yer 'IsikZinciri' 0 -10 520 117)+(Yer 'IsikZinciri' 700 -10 520 117)+(Yer 'IsikZinciri' 1400 -10 520 117)
$h1+='<g stroke="#FFF8E2" stroke-width="18" stroke-linecap="round" fill="none"><path d="M640 226L594 184M604 312L552 300M1226 220L1272 178M1256 306L1312 294"/></g>'
$h1+=(Yer 'ElfEyvah' 560 120 800 730)+(Tezgah 822)
$h1+=(Golge @(@(300,868,190),@(1506,868,140),@(1742,868,104),@(545,868,70)))
$h1+=(Yer 'AyiAcik' 130 420 340 450)+(Yer 'RoketYarim' 1390 440 250 430)
$h1+=(Saat 1742 758 .98)+'<g stroke="#FFF8E2" stroke-width="12" stroke-linecap="round" fill="none"><path d="M1630 640C1614 656 1608 672 1606 690M1854 640C1870 656 1876 672 1878 690"/></g>'
$h1+='<g transform="translate(540 846)" stroke-width="5" stroke-linejoin="round"><rect x="-34" y="-58" width="68" height="62" fill="#FF5C7A" stroke="#A81E45"/><path d="M-32 -42L32 -32M-32 -24L32 -14" stroke="#FFC6D0" stroke-width="6" fill="none"/><rect x="-44" y="-74" width="88" height="20" rx="7" fill="#E5A45C" stroke="#A8621E"/><rect x="-44" y="0" width="88" height="20" rx="7" fill="#E5A45C" stroke="#A8621E"/></g>'

$h2=(Oda2 $false)+(Yer 'Pencere' 814 40 292 308)
$h2+='<rect x="52" y="116" width="536" height="16" fill="#C9B4EE"/><rect x="52" y="326" width="536" height="16" fill="#C9B4EE"/><rect x="52" y="536" width="536" height="16" fill="#C9B4EE"/><rect x="40" y="90" width="560" height="26" rx="8" fill="#FBC78D"/><rect x="40" y="300" width="560" height="26" rx="8" fill="#FBC78D"/><rect x="40" y="510" width="560" height="26" rx="8" fill="#FBC78D"/>'
$h2+=(Kutu 80 300 120 110 'kirmizi' $true)+(Kutu 236 300 90 150 'mavi')+(Kutu 364 300 150 96 'sari' $true)+(Kutu 84 510 100 140 'yesil')+(Kutu 222 510 140 100 'mor' $true)+(Kutu 402 510 110 130 'turuncu')
$h2+='<g transform="translate(1330 60)"><rect x="-30" y="20" width="560" height="18" rx="9" fill="#D98A4E"/>'
foreach($r in @(30,'#FF5C7A','#FF8CA1','#E8476A',230),@(146,'#FFD93F','#FFE98A','#E8B92A',300),@(262,'#4FD6A0','#8FEBC8','#2FB386',200),@(378,'#55BDF7','#8ED4FF','#3A9BDB',270),@(494,'#B57BF2','#CDA0FA','#9257D6',190)){ $q=$r[0]; $h2+="<path d=`"M$($q+20) 50L$($q+20) $($r[4])L$q $($r[4]-22)L$($q-20) $($r[4])L$($q-20) 50Z`" fill=`"$($r[3])`"/><rect x=`"$($q-40)`" y=`"-8`" width=`"80`" height=`"76`" rx=`"16`" fill=`"$($r[1])`"/><rect x=`"$($q-40)`" y=`"-8`" width=`"22`" height=`"76`" rx=`"11`" fill=`"$($r[2])`"/>" }
$h2+='</g>'+(Yer 'ElfFiyonklu' 560 150 860 738)
$h2+=(Tezgah 822)+(Golge @(@(190,868,150),@(436,868,110),@(1590,872,240)))
$h2+=(Yer 'ElfFiyonkluKol' 560 150 860 738)+(Yer 'AyiBiten' 50 520 280 348)+(Yer 'RoketBoyali' 330 490 220 380)+(Yer 'KutuAyili' 1310 470 560 406)

$h3=(Oda3 $false)+(Kapi 760 90 1040)+(Aletler 40 60)
$h3+='<path d="M720 648L1840 648L1900 700C1800 688 1700 712 1580 700C1460 690 1340 714 1200 702C1060 692 920 712 800 700C740 694 700 704 660 700Z" fill="#F3FBFF"/><ellipse cx="1330" cy="792" rx="480" ry="20" fill="#C3CADF"/>'
$h3+=(Saat 600 156 1 $false)
$h3+=(Yer 'Kizak' 860 195 920 600)+(Yer 'NoelNormal' 1200 165 310 440)+(Yer 'KizakOn' 860 195 920 600)
$h3+=(Yer 'ElfPilli' 60 190 740 700)+(Tezgah 822)+(Golge @(,@(880,872,130)))+(Yer 'ElfPilliKol' 60 190 740 700)+(Yer 'Robot' 770 570 220 305)

$h4='<rect width="1920" height="1080" fill="#5566C4"/><path d="M0 0L1920 0L1920 300C1500 420 900 250 0 380Z" fill="#4757B3"/>'+(Noktalar $KAR1 '#FFFFFF')
$h4+='<circle cx="980" cy="140" r="92" fill="#FFF3B0"/><circle cx="950" cy="110" r="17" fill="#FFE48A"/><circle cx="1010" cy="166" r="12" fill="#FFE48A"/><circle cx="1006" cy="100" r="8" fill="#FFE48A"/>'
$h4+='<path d="M0 560C260 440 520 470 800 560C1100 450 1500 430 1920 560L1920 1080L0 1080Z" fill="#C3D6F6"/>'
$h4+=(Cam 120 640 1.3)+(Cam 1810 650 1.35)+(Cam 1690 610 .85)
$h4+='<path d="M0 640C400 560 900 620 1300 610C1560 600 1760 620 1920 660L1920 1080L0 1080Z" fill="#E3EEFC"/>'
$h4+=(Yer 'ElfVerir' 110 190 800 720)+(Yer 'NoelAlir' 1030 130 680 770)
$h4+=(Yer 'RobotBiten' 838 526 250 345)+(Yer 'Fiyonk' 900 494 126 90)+(Yer 'ElfVerirKol' 110 190 800 720)+(Yer 'NoelAlirKol' 1030 130 680 770)
$h4+=(Kalp 963 404 1.25 -8)+(Kalp 1049 334 .7 14 '#FF8CA1')+(Kalp 889 328 .6 -16 '#FF8CA1')
$h4+='<path d="M-20 900C220 850 480 880 760 872C1060 862 1360 890 1600 866C1740 852 1860 870 1940 890L1940 1100L-20 1100Z" fill="#F8FCFF"/><path d="M-20 990C300 950 620 1000 960 980C1300 960 1640 1000 1940 970L1940 1100L-20 1100Z" fill="#E3EEFC"/>'

# ---------- BOLUM SECIMI ----------
$bs='<rect width="1920" height="1080" fill="#5566C4"/><path d="M0 0L1920 0L1920 220C1400 340 800 180 0 300Z" fill="#4757B3"/>'+(Noktalar $KAR1 '#FFFFFF')
$bs+='<circle cx="1660" cy="190" r="74" fill="#FFF3B0"/><circle cx="1636" cy="168" r="14" fill="#FFE48A"/><circle cx="1686" cy="212" r="10" fill="#FFE48A"/>'
$bs+='<path d="M0 620C300 480 620 520 960 620C1260 500 1600 480 1920 600L1920 1080L0 1080Z" fill="#8FA9E2"/><path d="M0 720C260 640 560 690 860 730C1200 660 1600 650 1920 730L1920 1080L0 1080Z" fill="#C3D6F6"/>'
$bs+=(Cam 60 820 1.3)+(Cam 660 790 1.05)+(Cam 1260 790 1.05)+(Cam 1870 820 1.3)
$bs+='<path d="M0 870C340 800 700 850 1000 860C1360 830 1640 820 1920 880L1920 1080L0 1080Z" fill="#F3FBFF"/><path d="M0 985C420 940 860 990 1200 970C1500 955 1740 975 1920 1000L1920 1080L0 1080Z" fill="#DCE9FB"/>'
$bs+=(Yer 'IsikZinciri' 0 -10 560 126)+(Yer 'IsikZinciri' 680 -10 560 126)+(Yer 'IsikZinciri' 1360 -10 560 126)
# kart: 480 x 640
function KartIc($n){ if($n -eq 1){ $o='<g transform="translate(-250 -30) scale(.55)">'+(Oda1)+'</g>'+(Yer 'Pencere' 290 44 136 144)+'<rect x="0" y="318" width="480" height="120" fill="#E58A4B"/><rect x="0" y="318" width="480" height="20" fill="#FFB877"/>'+(Yer 'AyiAcik' 70 110 196 236)+(Yer 'RoketYarim' 286 150 130 196) }
 if($n -eq 2){ $o='<g transform="translate(-250 -30) scale(.55)">'+(Oda2 $false)+'</g><rect x="28" y="134" width="424" height="10" fill="#C9B4EE"/><rect x="20" y="122" width="440" height="14" fill="#FBC78D"/>'+(Kutu 130 122 70 62 'kirmizi' $true)+(Kutu 218 122 48 80 'mavi')+(Kutu 290 122 76 54 'sari' $true)+(Kutu 388 122 50 72 'yesil')+'<rect x="0" y="318" width="480" height="120" fill="#E58A4B"/><rect x="0" y="318" width="480" height="20" fill="#FFB877"/>'+(Yer 'KutuAyili' 88 142 304 212) }
 if($n -eq 3){ $o='<g transform="translate(-250 -30) scale(.55)">'+(Oda3 $false)+'</g><g transform="translate(-340 -10) scale(.58)">'+(Kapi 660 80 680)+'</g><path d="M42 366L438 366L470 396L10 396Z" fill="#F3FBFF"/>'+(Yer 'Kizak' 70 150 350 222) }
 $o }
function Kart($n,$kilit){ $script:no++; $id="kart$($script:no)"; $script:kirp+="<clipPath id=`"$id`"><rect x=`"26`" y=`"26`" width=`"428`" height=`"372`" rx=`"26`"/></clipPath>"
 $o='<g id="KartGovde'+$n+$kilit+'"><rect width="480" height="640" rx="46" fill="#FFF"/><rect x="12" y="12" width="456" height="616" rx="36" fill="#FFE066"/><path d="M12 480C120 450 220 506 320 478C390 460 430 470 468 486L468 592C468 616 452 628 432 628L48 628C28 628 12 616 12 592Z" fill="#FFD23F"/>'
 $o+="<rect x=`"20`" y=`"20`" width=`"440`" height=`"384`" rx=`"30`" fill=`"#FFF`"/><g clip-path=`"url(#$id)`">$(KartIc $n)</g>"
 $o+='<rect x="30" y="376" width="420" height="92" rx="28" fill="#FFF"/><rect x="37" y="383" width="406" height="78" rx="22" fill="#FF5C7A"/><path d="M59 383L421 383C435 383 443 391 443 405L443 420L37 420L37 405C37 391 45 383 59 383Z" fill="#FF8CA1"/><rect x="48" y="492" width="384" height="112" rx="26" fill="#FFF8E6"/>'
 $o+='<g transform="translate(44 44) scale(1.02)"><circle r="66" fill="#FFF"/><circle r="59" fill="#FFCB1F" stroke="#E09A0C" stroke-width="4"/><circle r="42" fill="#E9A90F"/><path d="M-44 -30C-34 -44 -18 -51 0 -51" stroke="#FFF3B8" stroke-width="9" fill="none" stroke-linecap="round"/></g></g>'
 if($kilit){ $o+='<g id="KilitSimge'+$n+'" transform="translate(240 222)" stroke-linejoin="round"><circle r="112" fill="#FFF"/><circle r="100" fill="#5566C4"/><path d="M-34 -8L-34 -34C-34 -78 34 -78 34 -34L34 -8" fill="none" stroke="#8D9AC4" stroke-width="27"/><path d="M-34 -8L-34 -34C-34 -78 34 -78 34 -34L34 -8" fill="none" stroke="#E6ECF8" stroke-width="17"/><rect x="-54" y="-14" width="108" height="82" rx="18" fill="#FFD93F" stroke="#C07A0C" stroke-width="5"/><path d="M-40 4C-40 -2 -36 -4 -30 -4L-6 -4" stroke="#FFF6C6" stroke-width="10" stroke-linecap="round" fill="none"/><circle cy="20" r="12" fill="#6A3350"/><path d="M-6 24L6 24L10 50L-10 50Z" fill="#6A3350"/></g>' }
 $o }

# ---------- ROZET ----------
function Rozet($ic,$orta,$r1,$r2){ "<g stroke-linejoin=`"round`"><path d=`"M-66 70L-104 178L-64 164L-38 196L-4 100Z`" fill=`"$r1`" stroke=`"$r2`" stroke-width=`"5`"/><path d=`"M66 70L104 178L64 164L38 196L4 100Z`" fill=`"$r1`" stroke=`"$r2`" stroke-width=`"5`"/></g><circle r=`"132`" fill=`"#FFF`"/><circle r=`"121`" fill=`"#FFCB1F`" stroke=`"#E09A0C`" stroke-width=`"5`"/><circle r=`"96`" fill=`"$ic`"/><path d=`"M-96 -52C-78 -84 -48 -104 -12 -109`" stroke=`"#FFF3B8`" stroke-width=`"11`" fill=`"none`" stroke-linecap=`"round`"/>$orta" }
$g='<g transform="translate(0 -2) scale(.25) translate(-350 -400)"><path d="M140 500C95 445 35 430 0 442C12 515 75 580 145 572ZM560 500C605 445 665 430 700 442C688 515 625 580 555 572ZM120 510C120 380 230 325 350 325C470 325 580 380 580 510C580 625 490 665 350 665C210 665 120 625 120 510ZM136 350C136 210 230 130 350 130C470 130 564 210 564 350Z" fill="#9C86EE"/>'
$g+='<path d="M122 486C80 440 35 430 0 442C12 515 70 572 132 572M578 486C620 440 665 430 700 442C688 515 630 572 568 572M146 590C186 650 270 665 350 665C430 665 514 650 554 590M140 320C150 200 240 130 350 130C460 130 550 200 560 320" fill="none" stroke="#FFF" stroke-width="24" stroke-linecap="round" stroke-dasharray="42 42"/><rect x="108" y="330" width="484" height="78" rx="39" fill="#B7A6F5" stroke="#FFF" stroke-width="3"/>'
$g+='<ellipse cx="232" cy="528" rx="78" ry="76" fill="#FFF"/><ellipse cx="468" cy="528" rx="78" ry="76" fill="#FFF"/><circle cx="262" cy="528" r="36" fill="#3A120C"/><circle cx="498" cy="528" r="36" fill="#3A120C"/><circle cx="250" cy="514" r="13" fill="#FFF"/><circle cx="486" cy="514" r="13" fill="#FFF"/></g>'
$z='<path d="M-84 -40L-58 -40M-90 -12L-62 -12M-86 16L-60 16" fill="none" stroke="#FFF" stroke-width="11" stroke-linecap="round"/>'
$z+='<g transform="translate(-2 -8) rotate(14)" stroke-linejoin="round" stroke-linecap="round"><path d="M-20 34L20 34L24 74L-24 74Z" fill="#83A6FA" stroke="#3A56B5" stroke-width="5"/><g fill="#FFD3AE" stroke="#C04A20" stroke-width="5"><rect x="-8" y="-46" width="17" height="56" rx="8.5" transform="translate(-21 -4) rotate(-16)"/><rect x="-8" y="-50" width="17" height="58" rx="8.5" transform="translate(-7 -10) rotate(-5)"/><rect x="-8" y="-50" width="17" height="58" rx="8.5" transform="translate(9 -9) rotate(6)"/><rect x="-8" y="-44" width="17" height="52" rx="8.5" transform="translate(24 -3) rotate(18)"/><rect x="-9" y="-36" width="18" height="46" rx="9" transform="translate(-26 20) rotate(-58)"/><path d="M-30 -8C-30 -16 30 -18 32 -6C36 16 28 40 0 40C-26 40 -34 16 -30 -8Z"/></g><path d="M-27 -8C-20 -14 22 -15 29 -6C31 14 24 35 0 35C-22 35 -30 14 -27 -8Z" fill="#FFD3AE"/><rect x="-29" y="30" width="58" height="17" rx="8" fill="#FFF" stroke="#8D8FC4" stroke-width="5"/></g>'
$z+='<g transform="translate(40 50)" stroke-linejoin="round" stroke-linecap="round"><path d="M0 -36L0 -48M-9 -50L9 -50" stroke="#C07A0C" stroke-width="11" fill="none"/><circle r="38" fill="#FFD93F" stroke="#C07A0C" stroke-width="5"/><circle r="27" fill="#FFFDF4"/><path d="M0 0L0 -27C14 -27 24 -18 26 -8Z" fill="#FF5C7A"/><path d="M0 0L0 -18M0 0L12 -4" stroke="#4B3563" stroke-width="6" fill="none"/></g>'
$p='<g stroke-linejoin="round" stroke-linecap="round"><path d="M0 60C-84 8 -76 -64 -32 -64C-12 -64 0 -50 0 -36C0 -50 12 -64 32 -64C76 -64 84 8 0 60Z" fill="#FF4A5E" stroke="#B01F3C" stroke-width="5"/><path d="M-11 -50C-5 -44 0 -38 0 -33C0 -38 5 -44 11 -50L11 52L0 60L-11 52Z" fill="#FFD93F"/><path d="M-54 -24C-53 -38 -46 -46 -38 -49" stroke="#FFB0B8" stroke-width="10" fill="none"/></g>'
$p+='<g transform="translate(0 -36) scale(.8)" stroke-width="5" stroke-linejoin="round"><path d="M0 0C-34 -44 -74 -24 -60 12C-48 36 -18 22 0 0Z" fill="#FFE066" stroke="#C07A0C"/><path d="M0 0C34 -44 74 -24 60 12C48 36 18 22 0 0Z" fill="#FFE066" stroke="#C07A0C"/><circle r="14" fill="#FFF0A8" stroke="#C07A0C"/></g>'
$p+='<g stroke-linejoin="round" stroke-linecap="round" stroke-width="5"><path d="M-90 34L-58 58L-50 78L-64 70C-78 60 -88 48 -90 34Z" fill="#83A6FA" stroke="#3A56B5"/><path d="M-72 40C-66 26 -50 24 -40 34C-28 44 -18 58 -24 70C-32 84 -56 76 -66 62C-74 52 -75 46 -72 40Z" fill="#FFD3AE" stroke="#C04A20"/><path d="M90 34L58 58L50 78L64 70C78 60 88 48 90 34Z" fill="#FF4A5E" stroke="#B01F3C"/><path d="M72 40C66 26 50 24 40 34C28 44 18 58 24 70C32 84 56 76 66 62C74 52 75 46 72 40Z" fill="#3BB273" stroke="#1F7A4A"/><path d="M-60 36C-50 40 -42 50 -40 60" fill="none" stroke="#C04A20" stroke-width="4"/><path d="M60 36C50 40 42 50 40 60" fill="none" stroke="#1F7A4A" stroke-width="4"/></g>'

# ---------- ANA MENU ----------
$am='<rect width="1920" height="1080" fill="#A9E6F5"/>'; for($i=-3;$i -lt 8;$i++){ $x=[Math]::Max(0,517.2+$i*194.4); $x2=[Math]::Min(1920,517.2+$i*194.4+97.2); if($x2 -gt $x){ $am+="<rect x=`"$x`" y=`"0`" width=`"$($x2-$x)`" height=`"669.6`" fill=`"#98DCEF`"/>" } }
$am+='<rect y="648" width="1920" height="432" fill="#FFE9A8"/>'; for($i=-4;$i -lt 12;$i++){ $x=420+$i*135; $x2=[Math]::Min(1920,$x+135); $xx=[Math]::Max(0,$x); $am+="<rect x=`"$xx`" y=`"$(648+([Math]::Abs($i)%2)*108)`" width=`"$($x2-$xx)`" height=`"108`" fill=`"#FFDF8C`"/>" }
$am+=(Kar 1480 300 21 '#C6F2FB')+(Kar 60 400 17 '#C6F2FB')+(Kar 1870 470 17 '#C6F2FB')
$am+=(Yer 'CorapKirmizi' 130 150 96 153)+(Yer 'CorapYesil' 226 150 96 153)+(Yer 'CorapMor' 322 150 96 153)
$am+='<rect x="-10" y="491.4" width="440" height="313.2" fill="#F5AE6B"/><rect x="-10" y="469.8" width="440" height="36.7" fill="#FBC78D"/><rect x="56" y="534.6" width="270" height="108" rx="11" fill="#FBBB7C"/><rect x="56" y="664.2" width="270" height="108" rx="11" fill="#FBBB7C"/><circle cx="191" cy="588.6" r="16" fill="#FFF8E6"/><circle cx="191" cy="718.2" r="16" fill="#FFF8E6"/>'
$am+=(Yer 'HediyeYigini2' 60 335 190 145)+(Yer 'RoketBoyali' 300 296 110 184)
$am+='<rect id="Menu_MEsya" width="10" height="10"/><rect x="396" y="469.8" width="46" height="36.7" fill="#FBC78D"/>'+(Yer 'YilbasiAgaci' 1530 190 340 625)+'<rect id="Menu_MNoel" width="10" height="10"/><rect id="Menu_MElf" width="10" height="10"/>'+(Tezgah 864)+'<rect id="Menu_MTezgah" width="10" height="10"/><path d="M1180 1042C1290 1028 1370 1050 1470 1038M120 985C220 972 290 992 380 980M1560 968C1660 956 1740 978 1830 964" stroke="#CF7338" stroke-width="6" fill="none" stroke-linecap="round"/><path d="M1180 877L1420 877M1490 877L1556 877" stroke="#FFE0B5" stroke-width="8" stroke-linecap="round" fill="none"/><rect id="Menu_MKollar" width="10" height="10"/><rect id="Menu_MZzz" width="10" height="10"/>'

# ---------- BIRLESTIR: her cizim kendi yerinde ----------
$sahne=[ordered]@{ ArkaPlan2=(Oda2); ArkaPlan3=(Oda3); AnaMenu=$am; Hikaye1=$h1; Hikaye2=$h2; Hikaye3=$h3; HikayeSon=$h4; BolumSecimiArkaPlan=$bs }
$out=''; $i=0; foreach($a in $sahne.Keys){ $out+="<g id=`"Cizim_$a`" transform=`"translate($(($i%3)*2320) $([Math]::Floor($i/3)*1480))`">$($sahne[$a])</g>`n"; $i++ }
$y=4540; foreach($n in 1,2,3){ $out+="<g id=`"Cizim_BolumKarti$n`" transform=`"translate($(($n-1)*700) $y)`">$(Kart $n '')</g><g id=`"Cizim_BolumKarti${n}Kilitli`" transform=`"translate($(($n-1)*700+2300) $y)`">$(Kart $n 'K')</g>`n" }
$y=5560; $rz=[ordered]@{ RozetGorunmezElf=(Rozet '#6F57CF' $g '#B57BF2' '#6C35A8'); RozetHizliEller=(Rozet '#3FA9EC' $z '#55BDF7' '#2468B0'); RozetPaylasanKalp=(Rozet '#FFD0DB' $p '#FF5C7A' '#A81E45') }
$i=0; foreach($a in $rz.Keys){ $out+="<g id=`"Cizim_$a`" transform=`"translate($($i*500+150) $y)`">$($rz[$a])</g><g id=`"Cizim_${a}Soluk`" transform=`"translate($($i*500+1850) $y)`">$($rz[$a])</g>`n"; $i++ }
$out+="<g id=`"Cizim_DugmeGeri`" transform=`"translate(3500 $y) scale(1.25)`"><circle r=`"32`" fill=`"#FFF`" stroke=`"#E23A5E`" stroke-width=`"4`"/><circle r=`"24`" fill=`"#FF5C7A`"/><path d=`"M13 0L-12 0M-2 -11L-13 0L-2 11`" stroke=`"#FFF`" stroke-width=`"8`" fill=`"none`" stroke-linecap=`"round`" stroke-linejoin=`"round`"/></g>"
$svg="<svg xmlns=`"http://www.w3.org/2000/svg`" xmlns:xlink=`"http://www.w3.org/1999/xlink`" viewBox=`"0 0 6600 5900`" width=`"6600`" height=`"5900`"><defs>$($script:kirp)</defs>`n$out</svg>"
[IO.File]::WriteAllText("$kok\kalan_kaynak.svg",$svg,(New-Object Text.UTF8Encoding $false)); $t=New-Object xml; $t.LoadXml($svg); "svg tamam, $($svg.Length) karakter"
