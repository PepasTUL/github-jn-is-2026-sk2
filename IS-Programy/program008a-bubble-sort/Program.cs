using System.Diagnostics;


Console.Clear();
 string again = "a";
 //ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávaní "a" tak i "A"
while (again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("**********************************************************");
    Console.WriteLine("************generátor pseudonáhodných čísel***************");
    Console.WriteLine("**********************************************************");
    Console.WriteLine("***********************Josef Novák**********************");
    Console.WriteLine("**********************************************************");
    Console.WriteLine("**********************************************************");
    
    
    //vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných čísel (kladné celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste kladné celé číslo! Zadejte počet generovaných čísel znovu (kladné celé číslo): ");
    }


    //vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu (celé číslo): ");
    }

    //vstup pro horní mez
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě hodnotě pro dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu (celé číslo): ");
    }



    // rekapitulace zadaných hodnot 
    Console.WriteLine();
    Console.WriteLine("================================");

    
    //vypis zadaných hodnot do jednoho řádku
    Console.WriteLine($"počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}; ");
    Console.WriteLine("================================");
    Console.WriteLine();
    
    //jádro konkrétního algoritmu

    //deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];
    
    //inicializace generátoru náhodných čísel
    Random myRandNumb = new Random(); 
    // Random myRandNumb = new Random(50); // pevný seed pro testovací účely pro stejná čísla. 
    

    Console.WriteLine("Generovaná čísla: ");
    for(int i = 0; i < myRandNumbs.Length ; i++)
    {
        //generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    //Řazení pole pomocí bublinkového řazení

    //Proměnné pro analýzu
    long numberCompare = 0; //Počet porovnání dvou prvků
    long numberChange = 0; //Počet provedených výměn

    //Stopky 
    Stopwatch myStopwatch = new Stopwatch();
    myStopwatch.Start();

    Console.WriteLine();
    Console.WriteLine("================================");
    Console.WriteLine("Začátek řazení");
    Console.WriteLine("================================");
    Console.WriteLine();


    //Vnější cyklus, který určuje počet průchodů polem (pro n prvků je potřeba n-1 průchodů)
    for(int i = 0; i < n - 1; i++)
    {
        //Vnitřní cyklus: porovnává sousední prvky a nejvěrší/nejmenší prvek "probublal" na konec
        //Neporovnáváme již seřazené prvky ("- i")
        for(int j = 0; j < n - 1 - i; j++)
        {
            numberCompare++; //Zvýšení počtu porovnání
            if(myRandNumbs[j] > myRandNumbs[j + 1])
            {
                //Prohození hodnot pomocí pomocné proměnné (tzv. trojuhelníková výměna)
                int tmp = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
                numberChange++; //Zvýšení počtu výměn
            }
        }
    }

    myStopwatch.Stop();

    Console.WriteLine();
    Console.WriteLine("================================");
    Console.WriteLine("Konec řazení");
    Console.WriteLine("================================");
    Console.WriteLine();

    //Výpis seřazeného pole
    Console.WriteLine();
    Console.WriteLine("================================");
    Console.WriteLine("Seřazená čísla: ");
    for(int i = 0; i <  n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }

    Console.WriteLine();cd
    Console.WriteLine("================================");
    Console.WriteLine();


    //Výpis výsledků analýzy
    Console.WriteLine();
    Console.WriteLine("================================");
    Console.WriteLine("Analýza algoritmu Bubble sort: ");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");
    Console.WriteLine($"Doba řazení: {myStopwatch.Elapsed}");
    Console.WriteLine("================================");
    Console.WriteLine();
    
    
    //konec jádra konkrétního algortimu

    //Dotaz směrem k uživateli na opakování
    Console.WriteLine();
   

    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter");
    Console.WriteLine("Jakoukoliv jinou klávesu programu ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete spustit program znovu? ");
    again = Console.ReadLine() ?? "";
}