# Dane

Wejście: lokalne sceny i jawne assety profili/kolejki. Nazwa ujęcia walidowana przed budową ścieżki. Weryfikacja plików: obraz PNG, wymiary, kolejność i SHA-256. Po pełnym ujęciu powstaje receipt.json; pliki nie są nadpisywane między próbami. Odcisk uwzględnia zależności scen i profili, ustawienia projektu, manifest/lock, API/GPU/sterownik, system operacyjny i parametry ujęcia.

Wyjście jest lokalne w renders obok Assets, poza paczką. Nie ma wysyłania nagrań, mechanizmu ingestu danych z internetu ani automatycznego publikowania. Licencje własnych scen i assetów są odpowiedzialnością konsumenta.

Optics: jawnie wybrane Camera + Volume → nowy asset VolumeProfile → zapis sceny → zwykły Recorder. Zmiana profilu jest zmianą wejścia do kolejki. Finishing: zweryfikowany master PNG/receipt → lokalna korekta SDR → katalog `finish-*` obok próby, `finish.json` z SHA-256 receipt źródła i parametrami → osobny receipt PNG. Przerwanie nie tworzy receipt. Master i jego metadane pozostają bez zmian. Kod nie uruchamia inference ani ruchu sieciowego.
