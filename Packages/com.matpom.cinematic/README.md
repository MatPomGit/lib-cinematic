# MatPom Cinematic

Pakiet Unity Editor do pracy nad scenami filmowymi. `Tools > Cinematic > Studio`: podgląd Draft/LookDev/Film/Photo, utworzenie sceny z Scene Template, kolejka PNG z Unity Recorder. Profile i kolejkę tworzy się przez Create > Cinematic. Tryb Photo to jedna klatka. Użyj aktywnej kamery MainCamera i najwyżej jednego PlayableDirector z wyłączonym Play On Awake. Własne niskopoligonowe warianty przypisz do ProxySet (draft/detail); biblioteka nie tworzy ich i nie zmienia transformacji.

Po przerwaniu ponów kolejkę: ukończone, niezmienione ujęcia są pomijane po sprawdzeniu hashy i wymiarów PNG. Niekompletne ujęcia nagrywane są od początku, w nowym katalogu. Nie gwarantuje to bitowej powtarzalności między GPU. Pliki trafiają do renders poza Assets. Import w Unity 6.7 i GPU: jeszcze nie zweryfikowano. Recorder 5.1.8 — brak deklaracji path tracingu lub akumulacji HDRP w URP.

Tools > Cinematic > Models > Prepare Selection/Inbox analizuje modele importowane przez ModelImporter, tworzy zagnieżdżone prefaby i intake.json; nie modyfikuje źródeł ani nie próbuje automatycznie budować rigów.
