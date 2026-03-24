# apbd-cw3-git-s33140

Wypożyczalnia sprzętu

Wywołanie programu uruchamia interaktywny wiersz poleceń, za pomocą którego możliwe jest dodanie użytkownika, sprzętu, wyświetlenie utworzonych obiektów oraz wypożyczenie i zwrot sprzętu do wypożyczalni.

Klasy Projector, Camera i Laptop dziedziczą po klasie Equipment, która implementuje interfejs Borrowed, który pozwala określić właściwości i stan wypożyczenia. Pozwala to na przypisanie wspólnych cech do głównej klasy i tych unikalnych do podrzędnych.

Klasy Student i Employee dziedziczą po abstrakcyjnej klasie Person, która umożliwia przypisanie stworzonych użytkowników do listy, za pomocą której możliwy jest wybór osoby wypożyczającej sprzęt. Dzięki temu obiekt klasy Student posiada przypisany limit wypożyczeń wynoszący 2 urządzenia, a obiekt klasy Employee 5. Całością działania zarządza klasa Serwis, która odpowiada za logikę działania. Weryfikuje dostępność sprzętu, sprawdza limity użytkowników, operuje na datach wypożyczenia i oddania oraz nalicza kary za zbyt późny zwrot sprzętu
