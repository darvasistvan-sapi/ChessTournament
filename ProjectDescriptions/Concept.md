# Általános leírás

A játék egyfajta sakk torna ahol elindul k darab versenyző (a játék indításánál dől el, hogy hány játékos által irányított versenyző lessz és hány gép által irányított) és sakkjátszmákat játszanak le egymás ellen. Az első n kör a figura gyűjtő fázis, itt minden parti előtt a versenyzők a teljesítményük függvényében aranyat kapnak, amiből új figurákat vásárolhatnak. A következő m körben zajlik a verseny fázis. Ezalatt a versenyzők a hagyományos sakkverseny szerinti módszer alapján állítódnak párba és szereznek pontokat (itt már nincs arany). Az m kör lejártával a ranglista a pontok alapján áll össze. 

A játékban lévő figurák:

* Gyalog  
* Gyarály, olyan gyalog ami úgy lépik mint a király, tehát bármilyen irányba tud lépni és ütni is és vezér is lehet belőle  
* Futó   
* Furály, olyan futó ami rendelkezik a király lépéseivel is, tehát bármely irányba tud lépni egyet és átlósan tud lépni bármennyit  
* Huszár  
* Fuszár, olyan huszár ami rendelkezik a futó lépéseivel is, tehát tud lépni L alakban és átlósan bármennyit  
* Bástya  
* Hustya, olyan bástya ami rendelkezik a huszár lépéseivel is, tehát tud lépni L alakban és horizontálisan és vertikálisan bármennyit  
* Vezér, vagy királynő  
* Huzér, olyan vezér ami rendelkezik a huszár lépéseivel is, tehát tud lépni L alakban, horizontálisan és vertikálisan bármennyit és átlósan bármennyit

Vissza a menübe: A játék minden panelje tartalmaz egy vissza a menübe gombot.

<a id="menu"></a>
**Menü**

A menü panel a következő elemekből áll:

* Egy játékos gomb: átirányít az [Egy játékos játék beállítások](#single-player-settings) panelre
<a id="több-játékos-gomb"></a>
* Több játékos gomb: átirányít a [Több játékos játék lobby](#multiplayer-lobby) panelre  
* Kilépés gomb: bezárja a játékot.

<a id="single-player-settings"></a>
**Egy játékos játék beállítások**

A panel elemei:

* Versenyzők száma  
* Figura gyűjtő fázis hossza  
* Időlimit (A versenyzőknek korlátozott mennyiségű idő áll rendelkezésükre, hogy a lépéseiket megtegyék. Ez az idő mindig akkor fogy amikor a versenyző gondolkozik. Amikor egy versenyző megtette a lépését akkor az időmérője megáll és a másik versenyző időmérője indul el. Ha valamelyik versenyző ideje elfogy akkor elvesztette a játékot)  
* játék indítása gomb

<a id="multiplayer-settings"></a>
**Több játékos játék beállítások**

A panel elemei:

* A panel tartalmazza ugyanazokat az elemeket mint az [egy játékos játék beállítások](#single-player-settings) panel  
* játék neve input  
* játékos lista: a csatlakozott játékosok neveit tartalmazza

<a id="multiplayer-lobby"></a>
**Több játékos játék lobby**

A panel elemei:

* Elérhető játékok lista: A panel tartalmaz egy listát amin az elérhető játékok vannak felsorolva. A lista tartalma:  
  * Elérhető játékok nevei  
  * Játékos limit  
  * Hányan csatlakoztak a játékba  
* Új játék gomb, A gomb megnyomásával a [több játékos játék beállítása](#multiplayer-settings) panelre kerülnek  
* Csatlakozás gomb, a gomb megnyomásával a rendszer a [több játékos játék előszoba](#multiplayer-waiting-room) panelre navigál

<a id="multiplayer-waiting-room"></a>
**Több játékos játék előszoba**

A panel egy játékos listát tartalmaz

<a id="collection-phase"></a>
**Figura gyűjtő fázis**

Az új játék beállítások panelen beállítható, hogy a fázis hány körig tartson. A játék elindításával a figura gyűjtő fázisba lép a játék. Minden kör egy Vásárlási fázisból és egy partiból áll. A vásárlási fázisban a versenyzők az aranyukból figurákat vehetnek. A versenyzők a partiban nyújtott teljesítményük alapján kapnak aranyat.

<a id="purchase"></a>
**Vásárlás**

A [figura gyűjtő fázisban](#collection-phase) minden parti előtt van egy vásárlási szakasz ahol a versenyzők új figurákra tehetnek szert. A játékosok ezt a vásárlás panelen keresztül tehetik meg. A panel elemei:

* Aktuális figurák tábla: Egy tábla amin a mostanig megvásárolt figurák vannak elhejezve, ennek segítségével a játékos beállíthatja a figurái kezdő pozícióját.  
* Vásárolható figurák lista: Itt fel vannak tüntetve a figurák képeik, áraik és neveik  
* Aktuális arany: Itt fel van tüntetve, hogy a játékosnak mennyi aranya van  
* Ready gomb: Amivel a játékos továbblép a következő [partiba](#game)

A figurák árai:
* Gyalog: 1 arany 
* Gyarály: 2 arany 
* Futó: 3 arany  
* Furály: 4 arany  
* Huszár: 3 arany
* Fuszár: 6 arany
* Bástya: 5 arany
* Hustya: 8 arany 
* Vezér: 9 arany 
* Huzér: 14 arany

<a id="game"></a>
**Parti**

Ezen a panelen zajlik le egy sakkjátszma. Fel van benne tüntetve a játékos rendelkezésére álló idő, az ellenfele rendelkezésére álló idő és egy tábla amin maga a parti zajlik. A játék véget ér ha valamelyik versenyző mattot kap vagy lejár az ideje.

<a id="tournament-phase"></a>
**Verseny fázis**

A verseny fázis már csak [partikból](#game) áll. Nem lehet új figurákat venni vagy a kezdő pozíciót megváltoztatni. A versenyzők pontokat szereznek az alapján, hogy a partit megnyerték, elvesztették vagy döntetlenre fejezték be.
