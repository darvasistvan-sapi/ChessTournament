
# Plan

A játék unreal engine-ben íródik AI assistant segítségével. A játék szegmensekre van felosztva, a szegmensek egymás után, külön-külön fejlesztődnek le. Mindegyik szegmens test driven developement módszerrel fejlesztődik. A szegmensek:

1. Menü panelek:  
   1. [Menü](#menu)  
   2. [Egy játékos játék beállítások](#single-player-settings)  
   3. [Több játékos játék beállítások](#multiplayer-settings)  
   4. [Több játékos játék lobby](#multiplayer-lobby)  
   5. [Több játékos játék előszoba](#multiplayer-waiting-room)  
2. [Vásárlás panel](#purchase)  
3. [Parti panel](#game)  
4. Gép által vezérelt ellenfelek  
5. [Figura gyűjtő fázis](#collection-phase)  
6. [Verseny fázis](#tournament-phase)  
7. Egy játékos játék  
8. Több játékos játék

# Architectural design

A játék a következő komponensekből áll össze:

* [Menü panel](#menu)  
* [Egy játékos játék beállítások panel](#single-player-settings)  
* [Több játékos játék beállítások panel](#multiplayer-settings)  
* [Több játékos játék lobby panel](#multiplayer-lobby)  
* [Több játékos játék előszoba panel](#multiplayer-waiting-room)  
* [Vásárlás panel](#purchase)  
* [Parti panel](#game)  
* Gép által vezérelt ellenfél  
* [Figura gyűjtő fázis](#collection-phase)  
* [Verseny fázis](#tournament-phase)

# Component design

<a id="cd-menu"></a>
**Menü panel**

Adattagok:

* onePlayerButton  
* multiPlayerButton  
* exitButton

Függvények:

* Init()  
* OnOnePlayerClicked()  
* OnMultiPlayerClicked()  
* OnExitClicked()  
* Dispose()

<a id="cd-single-player"></a>
**Egy játékos játék beállítások panel**

Adattagok:

* playerCount  
* collectionPhaseLength  
* timeLimitHours  
* timeLimitMinutes  
* timeLimitSeconds  
* startGameButton  
* isInputValid

Függvények:

* Init()  
* ValidatePlayerCount()  
* ValidateCollectionPhaseLength()  
* ValidateTimeLimit()  
* UpdateStartButtonState()  
* OnStartGameClicked()  
* OnBackToMenu()

<a id="cd-multiplayer-settings"></a>
**Több játékos játék beállítások panel**

Adattagok:

* gameName  
* playerLimit  
* collectionPhaseLength  
* timeLimitHours  
* timeLimitMinutes  
* timeLimitSeconds  
* connectedPlayers  
* startGameButton

Függvények:

* Init()  
* ValidateGameName()  
* ValidatePlayerLimit()  
* ValidateCollectionPhaseLength()  
* ValidateTimeLimit()  
* SyncLobbyData()  
* OnStartGameClicked()  
* OnBackToMenu()

<a id="cd-multiplayer-lobby"></a>
**Több játékos játék lobby panel**

Adattagok:

* availableGames  
* createGameButton  
* joinGameButton

Függvények:

* Init()  
* RefreshGameList()  
* OnCreateGameClicked()  
* OnJoinGameClicked()

<a id="cd-multiplayer-waiting"></a>
**Több játékos játék előszoba panel**

Adattagok:

* players

Függvények:

* Init()  
* UpdatePlayerList()  
* OnPlayerDisconnected()  
* OnBackToMenu()

<a id="cd-purchase"></a>
**Vásárlás panel**

Adattagok:

* board  
* availablePieces  
* goldAmount  
* completedPurchases  
* readyButton

Függvények:

* Init()  
* CanBuyPiece()  
* BuyPiece()  
* PlacePieceOnBoard()  
* SwapPieces()  
* ValidatePiecePosition()  
* OnReadyClicked()

<a id="cd-game"></a>
**Parti panel**

Adattagok:

* board  
* currentPlayer  
* playerTime  
* opponentTime  
* moveHistory  
* gameState

Függvények:

* Init()  
* IsValidMove()  
* ExecuteMove()  
* CheckCheckmate()  
* CheckStalemate()  
* CheckDrawByRepetition()  
* EndGame()  
* SwitchTurn()

<a id="cd-ai"></a>
**Gép által vezérelt ellenfél**

Adattagok:

* ownedPieces  
* goldAmount  
* difficultyLevel

Függvények:

* DecideMove()  
* MakeMove()  
* BuyPiecesAutomatically()  
* ChooseStartingPositions()

<a id="cd-collection-phase"></a>
**Figura gyűjtő fázis**

Adattagok:

* currentRound  
* maxRounds  
* players  
* matchups

Függvények:

* Init()  
* GenerateRandomPairings()  
* StartPurchasePhase()  
* StartMatch()  
* RewardPlayers()  
* EndPhase()

<a id="cd-tournament-phase"></a>
**Verseny fázis**

Adattagok:

* currentRound  
* maxRounds  
* players  
* scores

Függvények:

* Init()  
* GenerateTournamentPairings()  
* StartMatch()  
* UpdateScores()  
* IsTournamentFinished()  
* ShowLeaderboard()
