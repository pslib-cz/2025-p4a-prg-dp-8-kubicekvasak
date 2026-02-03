Reseni - Spousteni hernich misi

Pouzity navrhovy vzor: Facade (Fasada)

Proc jsme zvolili tento pristup:
Zadani popisuje situaci, kde mame mnoho subsystemu (mapa, postavy, inventar, zvuk, HUD), ktere maji ruzne rozhrani a ruzne konvence. Programatori, kteri misi spousteji, musi psat dlouhe sekvence volani a snadno udelaji chybu. Resenim je vytvorit "fasadu" - jednoduchou tridu, ktera skryje slozitost vsech subsystemu za jedno jednoduche rozhrani.

Facade pattern je pro toto idealni:
- Poskytuje zjednodusene rozhrani ke komplexni skupine trid (subsystemu).
- Klient (programator spoustejici misi) nemusi znat detaily jednotlivych subsystemu.
- Snizuje vazbu mezi klientem a subsystemy - kdyz se subsystem zmeni, staci upravit fasadu.
- Zaroven zachovava moznost priameho pristupu k subsystemum pro pokrocile uzivatele (metody GetMapLoader(), GetAudioManager() atd.).

Struktura:
- MissionFacade = hlavni fasada, ktera obsahuje vsechny subsystemy a poskytuje metodu StartMission().
- MapLoader = subsystem pro nacitani map.
- CharacterManager = subsystem pro spravu postav.
- InventorySystem = subsystem pro inventar.
- AudioManager = subsystem pro zvukove efekty.
- HUDController = subsystem pro herni HUD.

Alternativni navrhy:
- Bez vzoru: Kazdy programator by musel volat 15+ metod ruznych subsystemu v presnem poradi.
- S fasadou: Staci jedno volani StartMission() a vsechno se vykona spravne.
