# Instalacja

Unity 6.7 z URP i dostępem do Package Manager. Z poziomu projektu odbiorcy dodaj pakiet z URL Git z przypiętym commitem:

```text
https://github.com/MatPomGit/lib-cinematic.git?path=/Packages/com.matpom.cinematic#<pełny SHA>
```

Recorder 5.1.8 jest zależnością pakietu. Zachowaj pliki manifest.json i packages-lock.json projektu odbiorcy. W czystym projekcie sprawdź konsolę po imporcie i otwórz Tools > Cinematic > Studio. Nie używaj ruchomej gałęzi w reprodukowalnym projekcie; nie ma jeszcze wydania. Szczegóły: [obsługa](runbook.md).
