List<string> Produkt = new List<string>();
Produkt.Add("Ziemniak");
Produkt.Add("Japuszko");
Produkt.Add("Ogór");
Produkt.Add("Kiszonka");
Produkt.Add("Serfeta");
foreach (string item  in Produkt)
{
    Console.WriteLine(item);
}
Produkt.Remove("Kiszonka");
Produkt.Remove("Serfeta");
Produkt.Remove("Ogór");
Produkt.Sort();
foreach (string item in Produkt)
{
    Console.WriteLine(item);
}

Console.WriteLine("Podaj numer miesiąca:");
if (int.TryParse(Console.ReadLine(), out int monthNumber) && monthNumber >= 1 && monthNumber <= 12)
{
    MIESIĄCE month = (MIESIĄCE)monthNumber;
    Console.WriteLine($"Wybrany miesiąc to: {PolskieMiesiące(month)} : {MiesiąceAngielskie(month)}");
}
else
{
    Console.WriteLine("Nieprawidłowy numer miesiąca.");
}

string PolskieMiesiące(MIESIĄCE m) => m switch
{
    MIESIĄCE.STYCZEN => "Styczeń",
    MIESIĄCE.LUTY => "Luty",
    MIESIĄCE.MARZEC => "Marzec",
    MIESIĄCE.KWIECIEN => "Kwiecień",
    MIESIĄCE.MAJ => "Maj",
    MIESIĄCE.CZERWIEC => "Czerwiec",
    MIESIĄCE.LIPIEC => "Lipiec",
    MIESIĄCE.SIERPIEN => "Sierpień",
    MIESIĄCE.WRZESIEN => "Wrzesień",
    MIESIĄCE.PAZDZIERNIK => "Październik",
    MIESIĄCE.LISTOPAD => "Listopad",
    MIESIĄCE.GRUDZIEN => "Grudzień",
    _ => m.ToString()
 };

string MiesiąceAngielskie (MIESIĄCE m) => m switch
{
    MIESIĄCE.STYCZEN => "January",
    MIESIĄCE.LUTY => "February",
    MIESIĄCE.MARZEC => "March",
    MIESIĄCE.KWIECIEN => "April",
    MIESIĄCE.MAJ => "May",
    MIESIĄCE.CZERWIEC => "June",
    MIESIĄCE.LIPIEC => "July",
    MIESIĄCE.SIERPIEN => "August",
    MIESIĄCE.WRZESIEN => "September",
    MIESIĄCE.PAZDZIERNIK => "October",
    MIESIĄCE.LISTOPAD => "November",
    MIESIĄCE.GRUDZIEN => "December",
    _ => m.ToString()
 };




enum MIESIĄCE
{
    STYCZEN = 1,
    LUTY,
    MARZEC,
    KWIECIEN,
    MAJ,
    CZERWIEC,
    LIPIEC,
    SIERPIEN,
    WRZESIEN,
    PAZDZIERNIK,
    LISTOPAD,
    GRUDZIEN,
}


