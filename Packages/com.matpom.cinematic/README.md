# MatPom Cinematic

Pakiet Unity Editor do pracy nad scenami filmowymi. `Tools > Cinematic > Studio`: podgląd Draft/LookDev/Film/Photo, utworzenie sceny z Scene Template, kolejka PNG z Unity Recorder. Profile i kolejkę tworzy się przez Create > Cinematic. Tryb Photo to jedna klatka. Użyj aktywnej kamery MainCamera i najwyżej jednego PlayableDirector z wyłączonym Play On Awake. Własne niskopoligonowe warianty przypisz do ProxySet (draft/detail); biblioteka nie tworzy ich i nie zmienia transformacji.

Po przerwaniu ponów kolejkę: ukończone, niezmienione ujęcia są pomijane po sprawdzeniu hashy i wymiarów PNG. Niekompletne ujęcia nagrywane są od początku, w nowym katalogu. Nie gwarantuje to bitowej powtarzalności między GPU. Pliki trafiają do renders poza Assets. Bazowy test konsumenta: 5/5 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. Recorder 5.1.8 — brak deklaracji path tracingu lub akumulacji HDRP w URP.

Studio > Camera optics: Clean/Wide/Film, wybrana kamera i globalny Volume, kopia profilu. Studio > Finish recorded PNGs: lokalna korekta nasycenia i kontrastu, nowe wyjście z receipt. Nowe moduły 0.2.0: Unity NOT_RUN do odbioru konsumenta; bez AI, zależność URP 17.7.0.
