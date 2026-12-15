# Son animasyonun parcalari -> son_kaynak.svg (her parca kendi "Cizim_<Ad>" grubunda, kenar sinirlari asagidaki $kutu listesinde)
# Karakterler ve kizak "Yer_<Ad>_<no>" kutulari: son_kur.jsx bunlari kalan_depo.ai'deki onayli parcalarla degistirir.
param($cikis)
$no=0
function Yer($ad,$x,$y,$w,$h){ $script:no++; "<rect id=`"Yer_${ad}_$($script:no)`" x=`"$x`" y=`"$y`" width=`"$w`" height=`"$h`" fill=`"#010203`"/>" }
function Cam($x,$y,$ol,$govde,$yaprak,$kar){ "<g transform=`"translate($x $y) scale($ol)`"><rect x=`"-9`" y=`"-30`" width=`"18`" height=`"34`" fill=`"$govde`"/><path d=`"M0 -250L-46 -168L-26 -172L-66 -98L-40 -102L-84 -22C-40 -12 40 -12 84 -22L40 -102L66 -98L26 -172L46 -168Z`" fill=`"$yaprak`"/><path d=`"M0 -250L-46 -168C-30 -166 -24 -184 -12 -182C0 -180 4 -168 18 -174C30 -178 34 -166 46 -168Z`" fill=`"$kar`"/></g>" }
function Yildiz($x,$y,$r,$renk,$aci=0){ $p=''; for($i=0;$i -lt 10;$i++){ $a=($i*36-90+$aci)*[Math]::PI/180; $rr= if($i%2){$r*0.45}else{$r}; $p+= $(if($i){'L'}else{'M'}) + [Math]::Round($x+$rr*[Math]::Cos($a),1) + ' ' + [Math]::Round($y+$rr*[Math]::Sin($a),1) }; "<path d=`"${p}Z`" fill=`"$renk`" stroke-linejoin=`"round`"/>" }
function Parilti($x,$y,$r,$renk){ $k=$r*0.22; "<path d=`"M$x $($y-$r)C$($x+$k) $($y-$k) $($x+$k) $($y-$k) $($x+$r) $y C$($x+$k) $($y+$k) $($x+$k) $($y+$k) $x $($y+$r)C$($x-$k) $($y+$k) $($x-$k) $($y+$k) $($x-$r) $y C$($x-$k) $($y-$k) $($x-$k) $($y-$k) $x $($y-$r)Z`" fill=`"$renk`"/>" }
$rnd=New-Object Random 7

# 1) Gece gokyuzu 1920x1080: duz renk bantlar, kucuk yildizlar, birkac parilti
$g='<rect width="1920" height="1080" fill="#5566C4"/><path d="M0 0L1920 0L1920 520C1500 600 900 470 0 600Z" fill="#4D5DBC"/><path d="M0 0L1920 0L1920 250C1400 330 800 200 0 300Z" fill="#4454B0"/>'
$g+='<g fill="#FFFFFF">'; for($i=0;$i -lt 70;$i++){ $x=$rnd.Next(20,1900); $y=$rnd.Next(15,820); $r=@(2.5,3,3.5,4.5)[$rnd.Next(4)]; $g+="<circle cx=`"$x`" cy=`"$y`" r=`"$r`"/>" }; $g+='</g>'
foreach($p in @(@(210,150,20),@(640,90,14),@(1180,230,18),@(1500,110,13),@(1760,330,16),@(380,420,12),@(890,380,15),@(1340,520,11),@(120,610,13),@(1660,640,12))){ $g+=(Parilti $p[0] $p[1] $p[2] '#FFF3B0') }

# 2) Buyuk ay: 560x560 kutu, ortasi (280,280)
$ay='<circle cx="280" cy="280" r="276" fill="#5F6FC9"/><circle cx="280" cy="280" r="246" fill="#7482D4"/><circle cx="280" cy="280" r="210" fill="#FFF3B0"/>'
$ay+='<path d="M280 70C396 70 490 164 490 280C490 396 396 490 280 490C360 450 420 370 420 280C420 190 360 110 280 70Z" fill="#FFE48A"/>'
$ay+='<circle cx="210" cy="200" r="38" fill="#FFE48A"/><circle cx="330" cy="330" r="27" fill="#FFE48A"/><circle cx="196" cy="350" r="18" fill="#FFE48A"/><circle cx="352" cy="176" r="14" fill="#FFE48A"/><circle cx="268" cy="262" r="10" fill="#FFE48A"/>'
$ay+='<path d="M120 230C134 166 176 120 236 100" stroke="#FFFFFF" stroke-width="16" fill="none" stroke-linecap="round"/>'

# 3) Arka tepeler 1920x480 (ustu bos): acik mavi tepe + soluk camlar
$ta='<path d="M0 230C220 120 470 130 700 220C930 110 1240 100 1460 210C1640 140 1800 150 1920 200L1920 480L0 480Z" fill="#C3D6F6"/>'
foreach($c in @(@(90,250,.62),@(190,205,.72),@(560,215,.6),@(640,240,.5),@(1040,180,.66),@(1130,205,.55),@(1520,215,.6),@(1610,190,.7),@(1830,215,.55))){ $ta+=(Cam $c[0] $c[1] $c[2] '#6E6A90' '#7C98CF' '#E6F0FF') }
$ta+='<path d="M0 330C300 280 640 320 960 300C1280 280 1620 320 1920 290L1920 480L0 480Z" fill="#D3E2F9"/>'

# 4) On tepeler 1920x420: karli, koyu camlar
$to='<path d="M0 170C260 90 520 110 780 180C1040 100 1380 80 1640 150C1760 120 1860 120 1920 140L1920 420L0 420Z" fill="#E3EEFC"/>'
foreach($c in @(@(150,190,1.05),@(290,170,.8),@(1240,140,.95),@(1360,160,.75),@(1780,160,1.1))){ $to+=(Cam $c[0] $c[1] $c[2] '#7A5A78' '#3C7FA8' '#E6F3FF') }
$to+='<path d="M0 270C280 230 600 280 960 262C1320 244 1660 286 1920 250L1920 420L0 420Z" fill="#F8FCFF"/>'
$to+='<g fill="#FFFFFF"><circle cx="420" cy="300" r="5"/><circle cx="980" cy="330" r="4"/><circle cx="1500" cy="310" r="5"/></g>'

# 5) Ucan kizak 760x560: kizak (onu sola-saga: yuksek arka solda, kivrik on sagda), arkada Noel Baba, onde elf
$kz=(Yer 'Kizak' 20 160 720 470)+(Yer 'NoelMutlu' 120 30 290 400)+(Yer 'ElfSevinc' 360 50 300 330)+(Yer 'KizakOn' 20 160 720 470)+(Yer 'ElfSevincKol' 360 50 300 330)

# 6) Yildiz izi 1100x300: sagdaki ucu kizagin arkasina gelir, sola dogru incelir
# incelen serit: egri boyunca noktalar, kalinlik sagdan sola azalir
function Serit($w0,$w1,$renk){ $P=@(@(1090,170),@(900,120),@(760,230),@(560,190),@(560,190),@(380,154),@(260,90),@(20,130)); $ust=@(); $alt=@()
  for($s=0;$s -lt 2;$s++){ $q=$P[($s*4)..($s*4+3)]; for($k=0;$k -le 20;$k++){ if($s -eq 1 -and $k -eq 0){continue}; $u=$k/20; $m=1-$u
    $x=$m*$m*$m*$q[0][0]+3*$m*$m*$u*$q[1][0]+3*$m*$u*$u*$q[2][0]+$u*$u*$u*$q[3][0]; $y=$m*$m*$m*$q[0][1]+3*$m*$m*$u*$q[1][1]+3*$m*$u*$u*$q[2][1]+$u*$u*$u*$q[3][1]
    $dx=3*$m*$m*($q[1][0]-$q[0][0])+6*$m*$u*($q[2][0]-$q[1][0])+3*$u*$u*($q[3][0]-$q[2][0]); $dy=3*$m*$m*($q[1][1]-$q[0][1])+6*$m*$u*($q[2][1]-$q[1][1])+3*$u*$u*($q[3][1]-$q[2][1]); $l=[Math]::Sqrt($dx*$dx+$dy*$dy)
    $t2=($s+$u)/2; $w=($w0+($w1-$w0)*$t2)/2; $ust+="$([Math]::Round($x-$dy/$l*$w,1)) $([Math]::Round($y+$dx/$l*$w,1))"; $alt=@("$([Math]::Round($x+$dy/$l*$w,1)) $([Math]::Round($y-$dx/$l*$w,1))")+$alt } }
  "<path d=`"M$($ust -join 'L')L$($alt -join 'L')Z`" fill=`"$renk`" stroke-linejoin=`"round`"/>" }
$iz=(Serit 44 4 '#FFE48A')+(Serit 18 2 '#FFFBE0')
foreach($y in @(@(1010,140,30,10),@(880,170,24,-8),@(745,205,20,14),@(610,196,16,-4),@(480,168,13,10),@(350,128,10,-12),@(230,108,8,6))){ $iz+=(Yildiz $y[0] $y[1] $y[2] '#FFD93F' $y[3]) }
foreach($p in @(@(960,92,12),@(820,236,10),@(680,150,9),@(540,240,8),@(410,110,7),@(290,170,6),@(170,80,5),@(80,150,4))){ $iz+=(Parilti $p[0] $p[1] $p[2] '#FFFFFF') }

# yerlesim: her parca ayri bolgede (cakismasin)
$parca=[ordered]@{ SonGokyuzu=@(0,0,$g); SonAy=@(2100,0,$ay); SonTepelerArka=@(0,1200,$ta); SonTepelerOn=@(0,1800,$to); SonKizak=@(2100,700,$kz); SonYildizIzi=@(2100,1400,$iz) }
$out=''; foreach($a in $parca.Keys){ $v=$parca[$a]; $out+="<g id=`"Cizim_$a`" transform=`"translate($($v[0]) $($v[1]))`">$($v[2])</g>`n" }
$svg="<svg xmlns=`"http://www.w3.org/2000/svg`" viewBox=`"0 0 3300 2300`" width=`"3300`" height=`"2300`">`n$out</svg>"
$x=New-Object xml; $x.LoadXml($svg)
[IO.File]::WriteAllText($cikis,$svg,(New-Object Text.UTF8Encoding $false)); "svg tamam, $($svg.Length) karakter"
