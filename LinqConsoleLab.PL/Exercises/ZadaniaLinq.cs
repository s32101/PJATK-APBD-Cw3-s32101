using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Zadanie:
    /// Wyszukaj wszystkich studentów mieszkających w Warsaw.
    /// Zwróć numer indeksu, pełne imię i nazwisko oraz miasto.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko, Miasto
    /// FROM Studenci
    /// WHERE Miasto = 'Warsaw';
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci.Where(s => s.Miasto == "Warsaw")
            .Select(s => string.Join(", ", s.NumerIndeksu.ToString(), s.Imie, s.Nazwisko, s.Miasto));
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj listę adresów e-mail wszystkich studentów.
    /// Użyj projekcji, tak aby w wyniku nie zwracać całych obiektów.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Studenci;
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci.Select(s => s.Email);
    }

    /// <summary>
    /// Zadanie:
    /// Posortuj studentów alfabetycznie po nazwisku, a następnie po imieniu.
    /// Zwróć numer indeksu i pełne imię i nazwisko.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko
    /// FROM Studenci
    /// ORDER BY Nazwisko, Imie;
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci.OrderBy(s => s.Nazwisko)
            .ThenBy(s => s.Imie)
            .Select(s => string.Join(", ", s.NumerIndeksu, s.Imie, s.Nazwisko));
    }

    /// <summary>
    /// Zadanie:
    /// Znajdź pierwszy przedmiot z kategorii Analytics.
    /// Jeżeli taki przedmiot nie istnieje, zwróć komunikat tekstowy.
    ///
    /// SQL:
    /// SELECT TOP 1 Nazwa, DataStartu
    /// FROM Przedmioty
    /// WHERE Kategoria = 'Analytics';
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        return
        [
            DaneUczelni.Przedmioty
                .FirstOrDefault(p => p.Kategoria == "Analytics")?.Nazwa ?? "Przedmiot nie istnieje"
        ];
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy w danych istnieje przynajmniej jeden nieaktywny zapis.
    /// Zwróć jedno zdanie z odpowiedzią True/False albo Tak/Nie.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Zapisy
    ///     WHERE CzyAktywny = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        return [DaneUczelni.Zapisy.Count(z => !z.CzyAktywny) > 0 ? "1" : "0"];
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy każdy prowadzący ma uzupełnioną nazwę katedry.
    /// Warto użyć metody, która weryfikuje warunek dla całej kolekcji.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Katedra)
    /// THEN 1 ELSE 0 END
    /// FROM Prowadzacy;
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        return [DaneUczelni.Prowadzacy.All(p => !string.IsNullOrEmpty(p.Katedra)) ?  "1" : "0"];
    }

    /// <summary>
    /// Zadanie:
    /// Policz, ile aktywnych zapisów znajduje się w systemie.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Zapisy
    /// WHERE CzyAktywny = 1;
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        return [DaneUczelni.Zapisy.Count(z => z.CzyAktywny).ToString()];
    }

    /// <summary>
    /// Zadanie:
    /// Pobierz listę unikalnych miast studentów i posortuj ją rosnąco.
    ///
    /// SQL:
    /// SELECT DISTINCT Miasto
    /// FROM Studenci
    /// ORDER BY Miasto;
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci.Select(s => s.Miasto)
            .Distinct()
            .OrderBy(s => s);
    }

    /// <summary>
    /// Zadanie:
    /// Zwróć trzy najnowsze zapisy na przedmioty.
    /// W wyniku pokaż datę zapisu, identyfikator studenta i identyfikator przedmiotu.
    ///
    /// SQL:
    /// SELECT TOP 3 DataZapisu, StudentId, PrzedmiotId
    /// FROM Zapisy
    /// ORDER BY DataZapisu DESC;
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy.OrderByDescending(s => s.DataZapisu)
            .Take(3)
            .Select(z => string.Join(", ", z.DataZapisu, z.StudentId, z.PrzedmiotId));
    }

    /// <summary>
    /// Zadanie:
    /// Zaimplementuj prostą paginację dla listy przedmiotów.
    /// Załóż stronę o rozmiarze 2 i zwróć drugą stronę danych.
    ///
    /// SQL:
    /// SELECT Nazwa, Kategoria
    /// FROM Przedmioty
    /// ORDER BY Nazwa
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        const int pageSize = 2;
        const int pageNum = 2;
        return DaneUczelni.Przedmioty.Skip(pageNum * pageSize)
            .Take(pageSize)
            .Select(p => string.Join(", ", p.Nazwa, p.Kategoria));
    }

    /// <summary>
    /// Zadanie:
    /// Połącz studentów z zapisami po StudentId.
    /// Zwróć pełne imię i nazwisko studenta oraz datę zapisu.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, z.DataZapisu
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId;
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(DaneUczelni.Zapisy, x => x.Id, y => y.StudentId, (student, zapis) => new { student, zapis })
            .Select(x => string.Join(", ", x.student.Imie, x.student.Nazwisko, x.zapis.DataZapisu));
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj wszystkie pary student-przedmiot na podstawie zapisów.
    /// Użyj podejścia, które pozwoli spłaszczyć dane do jednej sekwencji wyników.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, p.Nazwa
    /// FROM Zapisy z
    /// JOIN Studenci s ON s.Id = z.StudentId
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId;
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Studenci.Join(DaneUczelni.Zapisy, x => x.Id, x => x.StudentId,
                (student, zapis) => new { student, zapis })
            .Join(DaneUczelni.Przedmioty, x => x.zapis.PrzedmiotId, x => x.Id,
                (anon, przedmiot) => new { anon.student, anon.zapis, przedmiot })
            .Select(x => string.Join(", ", x.student.Imie, x.student.Nazwisko, x.przedmiot.Nazwa));
    }

    /// <summary>
    /// Zadanie:
    /// Pogrupuj zapisy według przedmiotu i zwróć nazwę przedmiotu oraz liczbę zapisów.
    ///
    /// SQL:
    /// SELECT p.Nazwa, COUNT(*)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy.Join(DaneUczelni.Przedmioty, x => x.PrzedmiotId, x => x.Id,
                (zapis, przedmiot) => new { zapis, przedmiot })
            .GroupBy(x => x.przedmiot.Nazwa)
            .Select(gr => string.Join(" = ", gr.Key, gr.Count()));
    }

    /// <summary>
    /// Zadanie:
    /// Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// Pomiń rekordy, w których ocena końcowa ma wartość null.
    ///
    /// SQL:
    /// SELECT p.Nazwa, AVG(z.OcenaKoncowa)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy.Join(DaneUczelni.Przedmioty, x => x.PrzedmiotId, x => x.Id,
                (zapis, przedmiot) => new { zapis, przedmiot })
            .Where(x => x.zapis.OcenaKoncowa != null)
            .GroupBy(x => x.przedmiot.Nazwa)
            .ToDictionary(x => x.Key,
                x => x.Average(y => y.zapis.OcenaKoncowa))
            .Select(kvp => string.Join(": ", kvp.Key, kvp.Value)); 
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego prowadzącego policz liczbę przypisanych przedmiotów.
    /// W wyniku zwróć pełne imię i nazwisko oraz liczbę przedmiotów.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, COUNT(p.Id)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        // opcja A
        // return 
        //     from pr in DaneUczelni.Prowadzacy
        //     join p in DaneUczelni.Przedmioty on pr.Id equals p.ProwadzacyId into prowadzacyPrzedmioty
        //     from p in prowadzacyPrzedmioty.DefaultIfEmpty() // <-- tu realizowany LEFT JOIN
        //     select string.Join(", ", pr.Imie, pr.Nazwisko, prowadzacyPrzedmioty.Count());
        
        // opcja B
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                pr => pr.Id,
                p => p.ProwadzacyId,
                (pr, przedmioty) => new { pr, przedmioty }
            )
            .SelectMany(
                x => x.przedmioty.DefaultIfEmpty(),
                (x, p) => new { x.pr, prowadzacyPrzedmioty = x.przedmioty, p }
            )
            .Select(x => string.Join(", ", x.pr.Imie, x.pr.Nazwisko, x.prowadzacyPrzedmioty.Count()));
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego studenta znajdź jego najwyższą ocenę końcową.
    /// Pomiń studentów, którzy nie mają jeszcze żadnej oceny.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, MAX(z.OcenaKoncowa)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY s.Imie, s.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Studenci.Join(DaneUczelni.Zapisy.Where(x => x.OcenaKoncowa != null), x => x.Id,
                x => x.StudentId,
                (student, zapis) => new { student, zapis })
            .GroupBy(x => x.student, x => x.zapis)
            .Select(gr => new { student = gr.Key, maxZapis = gr.MaxBy(x => x.OcenaKoncowa) })
            .Select(gr => string.Join(", ", gr.student.Imie, gr.student.Nazwisko, gr.maxZapis!.OcenaKoncowa));
    }

    /// <summary>
    /// Wyzwanie:
    /// Znajdź studentów, którzy mają więcej niż jeden aktywny zapis.
    /// Zwróć pełne imię i nazwisko oraz liczbę aktywnych przedmiotów.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Imie, s.Nazwisko
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem() 
    {
        return DaneUczelni.Studenci.Join(DaneUczelni.Zapisy, x => x.Id, x => x.StudentId,
                (student, zapis) => new { student, zapis })
            .Where(x => x.zapis.CzyAktywny)
            .GroupBy(x => x.student, x => x.zapis)
            .Where(gr => gr.Any())
            .Select(gr => string.Join(", ", gr.Key.Imie, gr.Key.Nazwisko, gr.Count()));
    }

    /// <summary>
    /// Wyzwanie:
    /// Wypisz przedmioty startujące w kwietniu 2026, dla których żaden zapis nie ma jeszcze oceny końcowej.
    ///
    /// SQL:
    /// SELECT p.Nazwa
    /// FROM Przedmioty p
    /// JOIN Zapisy z ON p.Id = z.PrzedmiotId
    /// WHERE MONTH(p.DataStartu) = 4 AND YEAR(p.DataStartu) = 2026
    /// GROUP BY p.Nazwa
    /// HAVING SUM(CASE WHEN z.OcenaKoncowa IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty.Join(DaneUczelni.Zapisy, x => x.Id, x => x.PrzedmiotId, (przedmiot, zapis) => new
            {
                przedmiot, zapis
            }).Where(x => x.przedmiot.DataStartu is { Month: 4, Year: 2026 })
            .GroupBy(x => x.przedmiot.Nazwa)
            .Where(x => x.Count(x => x.zapis.OcenaKoncowa != null) == 0)
            .Select(x => x.Key);
    }

    /// <summary>
    /// Wyzwanie:
    /// Oblicz średnią ocen końcowych dla każdego prowadzącego na podstawie wszystkich jego przedmiotów.
    /// Pomiń brakujące oceny, ale pozostaw samych prowadzących w wyniku.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, AVG(z.OcenaKoncowa)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// LEFT JOIN Zapisy z ON z.PrzedmiotId = p.Id
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy.GroupJoin(DaneUczelni.Przedmioty, x => x.Id, x => x.ProwadzacyId,
                (prowadzacy, przedmioty) => new
                {
                    prowadzacy, przedmioty
                }).GroupJoin(DaneUczelni.Zapisy
                .Where(z => z.OcenaKoncowa != null), x => x.prowadzacy.Id, x => x.PrzedmiotId, (anon, zapisy) =>
                new
                {
                    anon.prowadzacy,
                    anon.przedmioty,
                    zapisy
                }).GroupBy(x => $"{x.prowadzacy.Imie}, {x.prowadzacy.Nazwisko}")
            .Select(x => $"{x.Key} {x.SelectMany(y => y.zapisy).Average(z => z.OcenaKoncowa)}");
        //throw Niezaimplementowano(nameof(Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach));
    }

    /// <summary>
    /// Wyzwanie:
    /// Pokaż miasta studentów oraz liczbę aktywnych zapisów wykonanych przez studentów z danego miasta.
    /// Posortuj wynik malejąco po liczbie aktywnych zapisów.
    ///
    /// SQL:
    /// SELECT s.Miasto, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Miasto
    /// ORDER BY COUNT(*) DESC;
    /// </summary>
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Studenci.Join(DaneUczelni.Zapisy, x => x.Id, x => x.StudentId, (student, zapis) => new
            {
                student, zapis
            }).Where(anon => anon.zapis.CzyAktywny)
            .GroupBy(anon => anon.student.Miasto)
            .OrderByDescending(gr => gr.Count())
            .Select(gr => string.Join(" = ", gr.Key, gr.Count()));
    }

    private static NotImplementedException Niezaimplementowano(string nazwaMetody)
    {
        return new NotImplementedException(
            $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
    }
}
