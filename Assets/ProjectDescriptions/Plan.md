A játék unityben íródik.

A gép által vezérelt ellenfelek move orderinget, Zobrist-hashinget, Principal Variation Searchöt, Null move pruningot és Late Move Reductions használnak a változatok kiszámítására. Az állások értékelésénél kizárólag az anyagot számolják össze, a figurák pozícióját nem adják hozzá az állás értékéhez. A lépések kiszámítása egy külön szálon fut.

Javasolt implementációs sorrend a meglévő kódhoz
Ahelyett, hogy egyszerre vezetnéd be mind az ötöt (ami nehezen debuggolható), érdemes így haladni:
1. lépés — Zobrist + transzpozíciós tábla alapok. Ez csere: a GetBoardKey() string helyére kerül egy ulong hash, és jön mellé egy Dictionary<ulong, TTEntry>. Az TTEntry tartalmaz egy pontszámot, mélységet, és egy flag-et (exact / lower / upper bound). Ez önmagában is gyorsítja a keresést, és minden további technika erre épül.
2. lépés — Move ordering. Az MVV-LVA táblázat néhány soros; a killer slots egy (int fc, int fr, int tc, int tr)[maxDepth, 2] tömb. Ebben a lépésben az alfa-béta már érezhetően jobb lesz.
3. lépés — PVS. Az alfa-béta keresőciklust lecseréled PVS-re. Ha ebben a lépésben hibát ejtenél, az leggyakrabban abban mutatkozik meg, hogy az AI furán passzív lépéseket tesz — ez a re-search hiányának tipikus tünete.
4. lépés — Null move + LMR. Ezek együtt kerülnek be, mindkettőnél ügyelve a fenti biztonsági feltételekre (zugzwang-guard a null move-hoz, check-guard az LMR-hez).
Ez a sorrend azért jó, mert minden lépés után le tudod futtatni a meglévő teszteket (Test_cases.md), és egy-egy technika hibája elszigetelten látszik.