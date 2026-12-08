Build dostępny w repozytorium jako archiwum .zip ([link](https://github.com/SiogunsWorkshop/Kodland.PracticeTask.Unity/blob/main/Build.zip))
 
 # Poważne Błędy

### PlayerController.cs:
- Nierozpoznana przestrzeń nazw UnityEngine.UI (błąd kompilacji); brak odpowiedniego pakietu w projekcie (com.unity.ugui)
- Nieprzypisany komponent HpText w inspektorze (NullReferenceException)
- Wywołanie Destory(this) w Start
- Nieodpowiednie startowe zdrowie (0)
- Nieprzypisany prefab Bullet w inspektorze (UnassignedReferenceException)
- Brak implementacji logiki poruszania się gracza

### PlayerLook.cs:
- Czułość myszki ustawiona na 0 w inspektorze (brak możliwości obracania się)
- Niepoprawna implementacja logiki ograniczania kąta patrzenia w osi góra-dół (pitch)
- Niepoprawne ułożenie obiektów w scenie (Kamera powinna być dzieckiem obiektu playerArms, aby zapewnić poprawne obracanie się gracza w osi góra-dół)

### Bullet.cs:
- Brak implementacji logiki trafiania wrogów (brak wywołania Destroy w przypadku trafienia wroga)

### Wrogowie:
- Brak komponentu Collider (zbędne komponenty Rigidbody i CharacterController)
- Brak konsekwentego przypisania tagów Enemy do wszystkich obiektów wrogów

### Ogólne:
- Brak implementacji logiki wygranej (brak wywołania metody Win po pokonaniu wszystkich wrogów)
- Niepoprawne ułożenie obiektów w scenie (punkt startowy dla pocisków jest niezależny od obrotu kamery w osi góra-dół)

# Pomniejsze Błędy
- Brak zmiennej definiującej maksymalne zdrowie gracza (tylko aktualne zdrowie)
- Obiekty wrogów nie dziedziczą po wspólnym prefabie
- Brak implementacji logiki niszczenia pocisków po czasie (możliwość pozostawienia pocisku w scenie na zawsze)
- Wejście we wroga natychmiast wywołuje przegraną, bez znaczenia na zdrowie gracza (brak celu dla istnienia zdrowia gracza)
- Niepoprawnie dopasowane i mijescami brakujące Collidery dla obiektów w otoczeniu
- Używanie Physics.OverlapSphere do wykrywania wrogów w zasięgu, zamiast użycia komponentów Collider i OnTriggerEnter/OnCollisionEnter
- Brak obiektów z tagiem Heal w scenie
- Błędna implementacja logiki leczenia gracza (ustawienie zdrowia na 50, zamiast dodania 50 do aktualnego zdrowia)
- Pociski synchronizują kierunek poruszania się względem gracza, a nie względem kamery (brak możliwości strzelania w osi góra-dół)
- Niepoprawna konwencja nazewnictwa metod (setDirection zamiast SetDirection)
- Nikonsekwencja w nazewnictwie zmiennych (camelCase vs PascalCase)
- Instancjonownie pocisków jako typ GameObject, zamiast użycia typu Bullet (koniecznośc wywołania expensive GetComponent w celu ustawienia kierunku poruszania się pocisku)
