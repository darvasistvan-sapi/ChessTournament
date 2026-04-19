
<a id="tournament-phase-length"></a>
Verseny fázis hossza: hány környi parti zajlik le a verseny fázis alatt. Az értéke egyenlő logaritmus kettes alapon a versenyzők száma plusz egy

<a id="leaderboard"></a>
**Ranglista**

A verseny végén megjelenő eredménylista.

# User requirements

<a id="ur-1"></a>
**UR-1**: Bármelyik panelen vagyunk ha a játék állapota nem változik akkor a játék által lefoglalt memória mennyisége sem szabad változzon

## Vissza a menübe gomba

<a id="ur-btm-1"></a>
**UR-BTM-1**: Ha a játékos megnyomja a gombot akkor a rendszer a [menü](Általános_leírás.md#menu) panelre navigál  
<a id="ur-btm-2"></a>
**UR-BTM-2**: Ha a játékos megnyomja a gombot akkor a korábbi panelek által lefoglalt memória fel kell szabaduljon

## Menü UR

<a id="ur-m-1"></a>
* **UR-M-1**: A játék indításakor a menü panel nyíljon meg

### Egy játékos gomb

<a id="ur-sp-1"></a>
* **UR-SP-1**: A panel tartalmazzon egy gombot "Egy játékos játék" felirattal  
<a id="ur-sp-2"></a>
* **UR-SP-2**: A gomb megnyomásakor a rendszer navigáljon az [Egy játékos játék beállítások](Általános_leírás.md#single-player-settings) panelre

### Több játékos gomb

* **UR-MP-1**: A panel tartalmazzon egy gombot "Több játékos játék" felirattal  
* **UR-MP-2**: A gomb megnyomásakor a rendszer navigáljon a [Több játékos játék beállítások](Általános_leírás.md#multiplayer-settings) panelre

### Kilépés gomb

* **UR-E-1**: A panel tartalmazzon egy gombot "Kilépés" felirattal  
* **UR-E-2**: A gomb megnyomásával a játék záródjon be  
* **UR-E-3**: A gomb megnyomásával szabaduljon fel minden memória amit a játék lefoglalt

## Egy játékos játék beállítások UR

<a id="ur-sp-pc"></a>
### Versenyzők száma

* **UR-SP-PC-1**: A panel tartalmazzon egy text inputot egy "Versenyzők száma" címkével  
* **UR-SP-PC-2**: Az inputba csak számokat lehessen beírni  
* **UR-SP-PC-3**: Az inputnak legyen 20 az alapértelmezett értéke  
* **UR-SP-PC-4**: Ha az inputba páratlan szám íródik akkor a beírt értékhez automatikusan hozzá kell adódjon 1 amint az inputról lekerül a fókusz  
* **UR-SP-PC-5**: Ha az inputba 0 íródik akkor az input értéke automatikusan 2-re kell átíródjon amint az inputról lekerül a fókusz  
* **UR-SP-PC-6**: Ha az inputba 200-nál nagyobb érték íródik akkor az input értéke automatikusan 200-ra kell átíródjon amint az inputról lekerül a fókusz

<a id="ur-sp-bpl"></a>
### Figura gyűjtő fázis hossza

* **UR-SP-BPL-1**: A panel tartalmazzon egy text inputot egy "Figura gyűjtő fázis hossza" címkével  
* **UR-SP-BPL-2**: Az inputba csak számokat lehessen beírni  
* **UR-SP-BPL-3**: Az inputnak legyen 20 az alapértelmezett értéke  
* **UR-SP-BPL-4**: Ha az inputba 0 íródik akkor az input értéke automatikusan 1-re kell átíródjon amint az inputról lekerül a fókusz  
* **UR-SP-BPL-5**: Ha az inputba 40-nál nagyobb érték íródik akkor az input értéke automatikusan 40-re kell átíródjon amint az inputról lekerül a fókusz

<a id="ur-sp-tl"></a>
### Időlimit

* **UR-SP-TL-1**: A panel tartalmazzon egy inputot egy "Időlimit" címkével  
* **UR-SP-TL-2**: Az input tartalmazzon három alinputot: "Óra", "Perc", "Másodperc" címkékkel  
* **UR-SP-TL-3**: Az inputokba csak számokat lehessen beírni  
* **UR-SP-TL-4**: Az input alapértelmezett értéke 0 óra, 15 perc, 0 másodperc kell legyen  
* **UR-SP-TL-5**: Ha mindhárom inputba 0 íródik akkor a perc input értéke automatikusan 1-re kell átíródjon amint az inputról lekerül a fókusz  
* **UR-SP-TL-6**: Ha bármelyik inputba 59-nél nagyobb érték íródik akkor az input értéke automatikusan 59-re kell átíródjon amint az inputról lekerül a fókusz

<a id="ur-sp-sb"></a>
### Játék indítása gomb

* **UR-SP-SB-1**: A panel tartalmazzon egy gombot egy "Játék indítása" felirattal  
* **UR-SP-SB-2**: Ha a [versenyzők száma adat](#ur-sp-pc) értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-SP-SB-3**: Ha a [versenyzők száma adat](#ur-sp-pc) értéke egy páratlan szám akkor a gomb inaktív kell legyen  
* **UR-SP-SB-4**: Ha a [versenyzők száma adat](#ur-sp-pc) értéke kisebb vagy egyenlő mint 0 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-5**: Ha a [versenyzők száma adat](#ur-sp-pc) értéke nagyobb mint 200 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-6**: Ha a [figura gyűjtő fázis hossza adat](#ur-sp-bpl) értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-SP-SB-7**: Ha a [figura gyűjtő fázis hossza adat](#ur-sp-bpl) értéke kisebb vagy egyenlő mint 0 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-8**: Ha a [figura gyűjtő fázis hossza adat](#ur-sp-bpl) értéke nagyobb mint 40 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-9**: Ha az [időlimit](#ur-sp-tl) óra adat értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-SP-SB-10**: Ha az [időlimit](#ur-sp-tl) óra adat értéke kisebb mint 0 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-11**: Ha az [időlimit](#ur-sp-tl) óra adat értéke nagyobb mint 60 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-12**: Ha az [időlimit](#ur-sp-tl) perc adat értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-SP-SB-13**: Ha az [időlimit](#ur-sp-tl) perc adat értéke kisebb mint 0 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-14**: Ha az [időlimit](#ur-sp-tl) perc adat értéke nagyobb mint 60 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-15**: Ha az [időlimit](#ur-sp-tl) másodperc adat értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-SP-SB-16**: Ha az [időlimit](#ur-sp-tl) másodperc adat értéke kisebb mint 0 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-17**: Ha az [időlimit](#ur-sp-tl) másodperc adat értéke nagyobb mint 60 akkor a gomb inaktív kell legyen  
* **UR-SP-SB-18**: A gomb megnyomásával a rendszer indítsa el a figura gyűjtő fázist

## Több játékos játék beállítások UR

**UR-MP-1**: Ha valamelyik játékossal bármikor megszakadna a kapcsolat a helyét egy gép által irányított versenyző veszi át

<a id="ur-mp-gn"></a>
### Játék neve

* **UR-MP-GN-1**: A panel tartalmazzon egy text inputot egy "Játék neve" címkével  
* **UR-MP-GN-2**: Ha az input értéke egy hosszabb string mint 50 karakter akkor az 50-edik karakter utáni rész automatikusan vágódjon le a stringről

<a id="ur-mp-pc"></a>
### Versenyzők száma

* **UR-MP-PC-1**: A panel tartalmazzon egy text inputot egy "Versenyzők száma" címkével  
* **UR-MP-PC-2**: Az inputba csak számokat lehessen beírni  
* **UR-MP-PC-3**: Az inputnak legyen 20 az alapértelmezett értéke  
* **UR-MP-PC-4**: Ha az inputba páratlan szám íródik akkor a beírt értékhez automatikusan hozzá kell adódjon 1 amint az inputról lekerül a fókusz  
* **UR-MP-PC-5**: Ha az inputba 0 íródik akkor az input értéke automatikusan 2-re kell átíródjon amint az inputról lekerül a fókusz  
* **UR-MP-PC-6**: Ha az inputba 200-nál nagyobb érték íródik akkor az input értéke automatikusan 200-ra kell átíródjon amint az inputról lekerül a fókusz  
* **UR-MP-PC-7**: A módosításával minden játékos számára módosúlnia kell az [elérhető játékok listán](#ur-mpl-gl) a játéknak megfelelő lista elem játékos limitje

<a id="ur-mp-bpl"></a>
### Figura gyűjtő fázis hossza

* **UR-MP-BPL-1**: A panel tartalmazzon egy text inputot egy "Figura gyűjtő fázis hossza" címkével  
* **UR-MP-BPL-2**: Az inputba csak számokat lehessen beírni  
* **UR-MP-BPL-3**: Az inputnak legyen 20 az alapértelmezett értéke  
* **UR-MP-BPL-4**: Ha az inputba 0 íródik akkor az input értéke automatikusan 1-re kell átíródjon amint az inputról lekerül a fókusz  
* **UR-MP-BPL-5**: Ha az inputba 40-nál nagyobb érték íródik akkor az input értéke automatikusan 40-re kell átíródjon amint az inputról lekerül a fókusz

<a id="ur-mp-tl"></a>
### Időlimit

* **UR-MP-TL-1**: A panel tartalmazzon egy inputot egy "Időlimit" címkével  
* **UR-MP-TL-2**: Az input tartalmazzon három alinputot: "Óra", "Perc", "Másodperc" címkékkel  
* **UR-MP-TL-3**: Az inputokba csak számokat lehessen beírni  
* **UR-MP-TL-4**: Az input alapértelmezett értéke 0 óra, 15 perc, 0 másodperc kell legyen  
* **UR-MP-TL-5**: Ha mindhárom inputba 0 íródik akkor a perc input értéke automatikusan 1-re kell átíródjon amint az inputról lekerül a fókusz  
* **UR-MP-TL-6**: Ha bármelyik inputba 59-nél nagyobb érték íródik akkor az input értéke automatikusan 59-re kell átíródjon amint az inputról lekerül a fókusz

<a id="ur-mp-sb"></a>
### Játék indítása gomb

* **UR-MP-SB-1**: A panel tartalmazzon egy gombot egy "Játék indítása" felirattal  
* **UR-MP-SB-2**: Ha a [versenyzők száma adat](#ur-mp-pc) értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-MP-SB-3**: Ha a [versenyzők száma adat](#ur-mp-pc) értéke egy páratlan szám akkor a gomb inaktív kell legyen  
* **UR-MP-SB-4**: Ha a [versenyzők száma adat](#ur-mp-pc) értéke kisebb vagy egyenlő mint 0 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-5**: Ha a [versenyzők száma adat](#ur-mp-pc) értéke nagyobb mint 200 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-6**: Ha a [figura gyűjtő fázis hossza adat](#ur-mp-bpl) értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-MP-SB-7**: Ha a [figura gyűjtő fázis hossza adat](#ur-mp-bpl) értéke kisebb vagy egyenlő mint 0 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-8**: Ha a [figura gyűjtő fázis hossza adat](#ur-mp-bpl) értéke nagyobb mint 40 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-9**: Ha az [időlimit](#ur-mp-tl) óra adat értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-MP-SB-10**: Ha az [időlimit](#ur-mp-tl) óra adat értéke kisebb mint 0 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-11**: Ha az [időlimit](#ur-mp-tl) óra adat értéke nagyobb vagy egyenlő mint 60 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-12**: Ha az [időlimit](#ur-mp-tl) perc adat értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-MP-SB-13**: Ha az [időlimit](#ur-mp-tl) perc adat értéke kisebb mint 0 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-14**: Ha az [időlimit](#ur-mp-tl) perc adat értéke nagyobb vagy egyenlő mint 60 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-15**: Ha az [időlimit](#ur-mp-tl) másodperc adat értéke nem egy szám akkor a gomb inaktív kell legyen  
* **UR-MP-SB-16**: Ha az [időlimit](#ur-mp-tl) másodperc adat értéke kisebb mint 0 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-17**: Ha az [időlimit](#ur-mp-tl) másodperc adat értéke nagyobb vagy egyenlő mint 60 akkor a gomb inaktív kell legyen  
* **UR-MP-SB-18**: Ha a [játék neve adat](#ur-mp-gn) értéke üres string akkor a gomb inaktív kell legyen  
* **UR-MP-SB-19**: Ha a [játék neve adat](#ur-mp-gn) értéke egy olyan string mely 255 karakternél hosszabb akkor a gomb inaktív kell legyen  
* **UR-MP-SB-20**: A gomb megnyomásával a játék létrehozója és az összes csatlakozott játékos átlép a [figura gyűjtő fázisba](Általános_leírás.md#collection-phase)  
* **UR-MP-SB-21**: A gomb megnyomásával minden játékos számára az [elérhető játékok listán](#ur-mpl-gl), a játéknak megfelelő lista elem el kell tűnjön

<a id="ur-mp-pl"></a>
### Játékos lista

* **UR-MP-PL-1**: A panel tartalmazzon egy listát egy "Játékosok" felirattal  
* **UR-MP-PL-2**: A listán fel kell legyen sorolva minden játékosnak a neve aki csatlakozott

### Vissza a menübe gomb

* **UR-MP-BTM-1**: A gomb megnyomásával a minden csatlakozott játékosnál a rendszer átnavigál a [Több játékos játék lobby](Általános_leírás.md#multiplayer-lobby) panelre  
* **UR-MP-BTM-2**: A gomb megnyomásával minden játékos számára, az [elérhető játékok listáról](#ur-mpl-gl) a játéknak megfelelő lista elem el kell tűnjön  
* **UR-MP-BTM-3**: A gomb megnyomásával az összes csatlakozott játékos lecsatlakozik a játék létrehozójáról

## Több játékos játék lobby UR

<a id="ur-mpl-gl"></a>
### Elérhető játékok lista

* **UR-MPL-GL-1**: A panel tartalmazzon egy listát egy "Több játékos játékok" felirattal  
* **UR-MPL-GL-2**: A listának tartalmaznia kell minden létrehozott többjátékos játékot aminek [játék névnek](#ur-mp-gn) nem üres string van beállítva  
* **UR-MPL-GL-3**: Minden lista elemben fel kell legyen tüntetve az elérhető [játékok nevei](#ur-mp-gn), [játékos limitjei](#ur-mp-pc) és hogy hányan csatlakoztak az egyes játékokba  
* **UR-MPL-GL-4**: A listában feltüntetett név ugyanaz kell legyen mint amit a létrehozója beírt a [játék neve inputba](#ur-mp-gn)  
* **UR-MPL-GL-5**: A listában feltüntetett játékos limit ugyanaz kell legyen mint amit a létrehozója beírt a [versenyzők száma inputba](#ur-mp-pc)  
* **UR-MPL-GL-6**: A listában feltüntetett csatlakozott versenyzők száma meg kell egyezzen a létrehozó játékosnál szereplő [játékos lista](#ur-mp-pl) hosszával

### Új játék gomb

* **UR-MPL-NGB-1**: A panel tartalmazzon egy gombot egy "Játék indítása" felirattal  
* **UR-MPL-NGB-2**: A gomb megnyomásával a rendszer át kell navigáljon a [több játékos játék beállítások](Általános_leírás.md#multiplayer-settings) panelre

## Több játékos játék előszoba UR

<a id="ur-mpwr-pl"></a>
### Játékos lista

* **UR-MPWR-PL-1**: A panel tartalmazzon egy listát egy "Játékosok" felirattal  
* **UR-MPWR-PL-2**: A listának tartalmaznia kell az összes csatlakozott játékos nevét és a létrehozó játékos nevét  
* **UR-MPWR-PL-3**: A lista tartalma meg kell egyezzen a létrehozó játékosnál lévő [játékos lista](#ur-mp-pl) tartalmával  
* **UR-MPWR-PL-4**: Minden játékos számára a csatlakozott versenyzők száma ([Több játékos játék lobby](Általános_leírás.md#multiplayer-lobby) \-\> [elérhető játékok lista](#ur-mpl-gl) \-\> a létrehozott játéknak megfelelő listaelem \-\> csatlakozott versenyzők száma) meg kell egyezzen a lista hosszával

### Vissza a menübe gomb

* **UR-MPWR-BTM-1**: A gomb megnyomásával létrehozó játékosnál látható [játékos listáról](#ur-mp-pl) le kell kerüljön a visszalépett játékos neve

## Figura gyűjtő fázis UR

* **UR-BP-1**: A fázis során egyel kevesebbszer nyíljon meg a parti panel mint amennyit a játékos megadott a figura gyűjtő fázis hossza inputon ([több játékos játék beállítások](Általános_leírás.md#multiplayer-settings) \-\> [figura gyűjtő fázis hossza](#ur-mp-bpl) vagy [egy játékos játék beállítások](Általános_leírás.md#single-player-settings) \-\> [figura gyűjtő fázis hossza](#ur-sp-bpl))  
* **UR-BP-2**: A fázis során annyiszor nyíljon meg a vásárlás panel amennyit a játékos megadott a figura gyűjtő fázis hossza inputon ([több játékos játék beállítások](Általános_leírás.md#multiplayer-settings) \-\> [figura gyűjtő fázis hossza](#ur-mp-bpl) vagy [egy játékos játék beállítások](Általános_leírás.md#single-player-settings) \-\> [figura gyűjtő fázis hossza](#ur-sp-bpl))  
* **UR-BP-3**: A fázis lejártával induljon el a verseny fázis  
* **UR-BP-4**: A fázis alatt minden versenyző ugyanannyi partit kell lejátszon  
* **UR-BP-5**: A fázis alatt minden versenyző ugyanannyiszor kell vásároljon  
* **UR-BP-6**: A fázis alatt a versenyzők véletlenszerűen állítódnak párba a partikra  
* **UR-BP-7**: Minden parti után a gép által irányított versenyzők automatikusan vesznek maguknak figurákat az aranyukból és választanak nekik kezdő pozíciót  
* **UR-BP-8**: A fázis során ha egy versenyző megnyer egy játékot akkor 3 aranyat kap, ha döntetlenre végez akkor 2 aranyat, ha pedig veszít akkor 1-et

## Verseny fázis UR

* **UR-TP-1**: A fázis során annyiszor kell megnyíljon a parti panel amennyi a [verseny fázis hossza](#tournament-phase-length)  
* **UR-TP-2**: A fázis befejeztével a rendszernek a [ranglista](#leaderboard) panelre kell navigálnia  
* **UR-TP-3**: A fázis alatt minden versenyző ugyanannyi partit kell lejátszon

## Vásárlás UR

<a id="ur-b-apt"></a>
### Aktuális figurák tábla

* **UR-B-APT-1**: A panelnek tartalmaznia kell egy sakktáblát  
* **UR-B-APT-2**: A táblán azoknak a figuráknak kell szerepelnie amiket a játékos korábban megvásárolt plusz a kezdeti figurák  
* **UR-B-APT-3**: A panel megnyílásakor a táblán lévő figurák pozíciói meg kell egyezzenek a korábban beállított pozíciókkal  
* **UR-B-APT-4**: A táblán az egér segítségével meg kell lehessen a figurák pozícióit változtatni  
* **UR-B-APT-5**: Ha egy figurát az egérrel egy másik figurára rakunk rá akkor a két figurának helyet kell cserélniük  
* **UR-B-APT-6**: Ha a figurát a második sornál előrébb rakja a felhasználó akkor a figurának vissza kell ugrania az eredeti pozíciójába

<a id="ur-b-ag"></a>
### Aktuális arany

* **UR-B-AG-1**: A panelnek tartalmaznia kell egy részt ami tartalmaz egy erszény ikont és hogy mennyi aranya van a játékosnak

<a id="ur-b-pl"></a>
### Vásárolható figurák lista

* **UR-B-PL-1**: A panelnek tartalmaznia kell egy listát egy "Piac" címkével  
* **UR-B-PL-2**: A listának tartalmaznia kell a játékban szereplő figurákat kivéve a királyt  
* **UR-B-PL-3**: A listának tartalmaznia kell a vásárolható figurák neveit, képeit és árait  
* **UR-B-PL-4**: Minden listaelemnek tartalmaznia kell egy gombot egy "Vásárlás" felirattal  
* **UR-B-PL-5**: Ha játékosnak kevesebb aranya van mint amennyi az aktuális figura ára akkor a vásárlás gombnak inaktívnak kell lennie  
* **UR-B-PL-6**: Ha az aktuális figurák táblán az első két sorban minden mező foglalt akkor minden vásárlás gombnak inaktívnak kell lennie  
* **UR-B-PL-7**: Ha egy aktív vásárlás gombra a játékos rákattint akkor az [aktuális figurák táblára](#ur-b-apt) felkerül egy példány az aktuális figurából a legelső üres helyre (belról jobbra és lenntről felfele)  
* **UR-B-PL-8**: Ha egy aktív vásárlás gombra a játékos rákattint akkor a játékos aranyából le kell vonódjon az aktuális figura ára

<a id="ur-b-rb"></a>
### Ready gomb

* **UR-B-RB-1**: Ha a befejezett vásárlások száma kissebb mint amit a játékos a Figura gyűjtő fázis hossza inputba ([több játékos játék beállítások](Általános_leírás.md#multiplayer-settings) \-\> [figura gyűjtő fázis hossza](#ur-mp-bpl) vagy [egy játékos játék beállítások](Általános_leírás.md#single-player-settings) \-\> [figura gyűjtő fázis hossza](#ur-sp-bpl)) beírt akkor a gomb megnyomásával a befejezett vásárlások számának nőnie kell egyel  
* **UR-B-RB-2**: Ha a a befejezett vásárlások száma kissebb mint amit a játékos a Figura gyűjtő fázis hossza inputba ([több játékos játék beállítások](Általános_leírás.md#multiplayer-settings) \-\> [figura gyűjtő fázis hossza](#ur-mp-bpl) vagy [egy játékos játék beállítások](Általános_leírás.md#single-player-settings) \-\> [figura gyűjtő fázis hossza](#ur-sp-bpl)) beírt akkor  
  * egy játékos játék esetén a gomb megnyomásával a rendszer át kell navigáljon a [parti](Általános_leírás.md#game) panelre  
  * több játékos játék esetén egy "Várakozás a többi versenyzőre" felirat kell megjelenjen. Amint a játék összes élő játékos partija befejeződik a rendszer át kell navigáljon a [parti](Általános_leírás.md#game) panelre  
* **UR-B-RB-3**: Ha a befejezett vásárlások száma ugyanakkora mint amit a játékos a Figura gyűjtő fázis hossza inputba ([több játékos játék beállítások](Általános_leírás.md#multiplayer-settings) \-\> [figura gyűjtő fázis hossza](#ur-mp-bpl) vagy [egy játékos játék beállítások](Általános_leírás.md#single-player-settings) \-\> [figura gyűjtő fázis hossza](#ur-sp-bpl)) beírt akkor a gomb megnyomásával a [figura gyűjtő fázis](Általános_leírás.md#collection-phase) véget ér és el kell induljon a [verseny fázis](Általános_leírás.md#tournament-phase)

## Parti UR

<a id="ur-g-t"></a>
### Tábla

* **UR-G-T-1**: A panelnek tartalmaznia kell egy sakktáblát  
* **UR-G-T-2**: A táblán azoknak a figuráknak kell lenniük amikkel a párba állított versenyzők rendelkeznek  
* **UR-G-T-3**: A táblán a figurák abban a pozícióban kell álljanak amit a versenyzők beállítottak csak az egyik verfsenyző figurái a tábla felső felében lesznek vertikálisan tükrözve  
* **UR-G-T-4**: A táblán a játékos léphet a figuráival. Ezt úgy teheti meg, hogy az egérel drag and drop-al átrakja a figurát egyik mezőből a másikba.   
* **UR-G-T-5**: Ha a játékos a táblán kivűlre vagy olyan mezőre huzza rá a figurát ahová a figura nem léphet akkor az érvénytelen lépés és a figura visszakerül a helyére  
* **UR-G-T-6**: Ha a játékos olyan lépést tesz aminek következtében sakkba kerül akkor az érvénytelen lépés és az elmozdított figura vissza kerül a helyére  
* **UR-G-T-7**: Ha a játékos az ellenfél figuráját mozdítja el a helyéről akkor az érvénytelen lépés és a figura vissza kell kerüljön a helyére  
* **UR-G-T-8**: Egy versenyző nem léphet egymás után kétszer. Az egyik versenyző érvényes lépése után csak a másik versenyző léphet  
* **UR-G-T-9**: Egy versenyző mattot kap ha a másik versenyző olyant lép amivel megtámadja a versenyző királyát és a versenyző nem tudja megakadályozni a király elvesztését  
* **UR-G-T-10**: Egy partiban patt keletkezik ha az egyik versenyzőnek lépnie kell és nincs érvényes lépési lehetősége  
* **UR-G-T-11**: Ha valamelyik versenyző mattot kap vagy lejár az ideje akkor elvesztette a partit.   
* **UR-G-T-12**: Egy parti döntetlenre végződik ha ugyanaz az állás háromszor megismétlődik (ugyanazok a figurák háromszor kerülnek ugyanarra a helyre)  
* **UR-G-T-13**: Egy parti döntetlenre végződik ha egyik versenyző sem kapott mattot és valamelyik versenyző pattot kap  
* **UR-G-T-14**: A parti befejeződik ha valamelyik versenyző elveszíti a partit vagy döntetlen alakul ki  
* **UR-G-T-15**: Ha a parti befejeződik és a figura gyűjtő fázis zajlik akkor a rendszer átnavigál a [vásárlás](Általános_leírás.md#purchase) panelre.   
* **UR-G-T-16**: Ha a parti befejeződik és a verseny fázis zajlik és a lejátszott verseny partik száma egyenlő a verseny fázis hosszával akkor:  
  * több játékos játék esetén egy "Várakozás a többi versenyzőre" felirat jelenik meg. Amint az összes élő játékos partija befejeződik a rendszer átnavigál a [ranglista](#leaderboard) panelre  
  * egy játékos játék esetén elindul a rendszer átnavigál a [ranglista](#leaderboard) panelre  
* **UR-G-T-17**: Ha a parti befejeződik és a verseny fázis zajlik és a lejátszott verseny partik száma kisebb mint a verseny fázis hossza akkor:  
  * több játékos játék esetén egy "Várakozás a többi versenyzőre" felirat jelenik meg. Amint az összes élő játékos partija befejeződik elindul a következő parti  
  * egy játékos játék esetén elindul a következő parti

## Ranglista UR

<a id="ur-rl-l"></a>
### Helyezések lista

* **UR-RL-L-1**: A panelnek tartalmaznia kell egy listát egy "Helyezések" címkével  
* **UR-RL-L-2**: A listának tartalmaznia kell a versenyzők neveit és hogy hány pontot szereztek a verseny fázisban. Az versenyzőkbe beleszámítanak az élő játékosok és az AI által vezérelt versenyzők is  
* **UR-RL-L-3**: A lista hossza meg kell egyezzen azzal az értékel amit a játékos a versenyzők száma inputba beírt ([több játékos játék beállítások](Általános_leírás.md#multiplayer-settings) \-\> [versenyzők száma](#ur-mp-pc) vagy [egy játékos játék beállítások](Általános_leírás.md#single-player-settings) \-\> [versenyzők száma](#ur-sp-pc))  
* **UR-RL-L-4**: A lista a pontok alapján csökkenő sorrendbe kell legyen rendezve
