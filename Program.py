def zadanie_1():
    print("\n--- Zadanie 1: Kalkulator ---")
    try:
        a = float(input("Podaj pierwszą liczbę: "))
        b = float(input("Podaj drugą liczbę: "))
        op = input("Wybierz operację (+, -, *, /): ")

        if op == '+':
            print(f"Wynik: {a + b}")
        elif op == '-':
            print(f"Wynik: {a - b}")
        elif op == '*':
            print(f"Wynik: {a * b}")
        elif op == '/':
            if b != 0:
                print(f"Wynik: {a / b}")
            else:
                print("Błąd: Nie można dzielić przez zero!")
        else:
            print("Nieznana operacja.")
    except ValueError:
        print("Błąd: Podaj poprawne liczby.")

def zadanie_2():
    print("\n--- Zadanie 2: Konwerter temperatur ---")
    skala = input("Wybierz jednostkę wejściową (C - Celsjusz, F - Fahrenheit): ").upper()
    try:
        temp = float(input("Podaj wartość temperatury: "))
        if skala == 'C':
            wynik = temp * 1.8 + 32
            print(f"{temp}°C = {wynik:.1f}°F")
        elif skala == 'F':
            wynik = (temp - 32) / 1.8
            print(f"{temp}°F = {wynik:.1f}°C")
        else:
            print("Nieprawidłowy wybór jednostki.")
    except ValueError:
        print("Błąd: Podaj poprawną wartość liczbową.")

def zadanie_3():
    print("\n--- Zadanie 3: Średnia ocen ---")
    try:
        liczba_ocen = int(input("Ile ocen chcesz wprowadzić? "))
        if liczba_ocen <= 0:
            print("Liczba ocen musi być większa od 0.")
            return

        suma = 0
        for i in range(liczba_ocen):
            ocena = float(input(f"Podaj ocenę nr {i+1}: "))
            suma += ocena
        
        srednia = suma / liczba_ocen
        print(f"Średnia: {srednia:.2f}")
        
        if srednia >= 3.0:
            print("Uczeń zdał.")
        else:
            print("Uczeń nie zdał.")
    except ValueError:
        print("Błąd: Wprowadzono niepoprawne dane.")

# Menu główne
while True:
    print("\n=== MENU ZADAŃ (PYTHON) ===")
    print("1. Kalkulator")
    print("2. Konwerter temperatur")
    print("3. Średnia ocen")
    print("0. Wyjście")
    
    wybor = input("Wybierz zadanie (0-3): ")
    
    if wybor == '1': zadanie_1()
    elif wybor == '2': zadanie_2()
    elif wybor == '3': zadanie_3()
    elif wybor == '0': break
    else: print("Nieprawidłowy wybór.")