namespace ZahlenRaten
{
    internal class Program
    {
        static void Main()
        {
            //standart grösse
            int k = 1;
            int g = 100;

        NeuesSpiel:
            //Zahlen wählen
            Console.WriteLine("Möchtest du den Zahlen bereich selber einstellen? (j/n)");
            string j = Console.ReadLine();

            if (j == "j")
            {
                goto ZahlenWählen;
            }
            else if (j == "n")
            {
                goto SpielStart;
            }
            else
            {
                //falsche Antwort Ja und Nein
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Falsche Eingabe! Bitte antworte mit j oder n.");
                Console.ResetColor();
                goto NeuesSpiel;
            }

        ZahlenWählen:
            //kleinste Zahl
            Console.WriteLine("Wähle die kleinste Zahl!");
            if (!int.TryParse(Console.ReadLine(), out k))
            {
                //falsche Antwort kleinste Zahl
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Falsche Eingabe! Bitte gib eine gültige Zahl ein.");
                Console.ResetColor();
                goto ZahlenWählen;
            }

        GrössteZahlEingeben:
            //grösste Zahl
            Console.WriteLine("Wähle die grösste Zahl!");
            if (!int.TryParse(Console.ReadLine(), out g))
            {
                //falsche Antwort Grösste Zahl
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Falsche Eingabe! Bitte gib eine gültige Zahl ein.");
                Console.ResetColor();
                goto GrössteZahlEingeben;
            }

            //G Zahl darf nicht grösser als Kleine und nicht gleich wie kleine Sein
            if (g <= k)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Sinnlos! Die Grösste Zahl muss grösser als {k} sein!");
                Console.ResetColor();
                goto GrössteZahlEingeben;
            }

        SpielStart:
            //zahlen einfügen
            int BoxVomSpieler = 0;
            Random rnd = new();
            int random = rnd.Next(k, g + 1);
            int RandomZahl = random;
            int Versuche = 0;

            //spiel an sich
            while (BoxVomSpieler != RandomZahl)
            {
                Console.WriteLine("Bitte eine Zahl eingeben!");

                string GerateneZahl = Console.ReadLine();
                if (!int.TryParse(GerateneZahl, out BoxVomSpieler))
                {
                    //falsche eingabe
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Falsche Eingabe! Bitte gib eine gültige Zahl ein.");
                    Console.ResetColor();
                    continue;
                }

                //Abfragen ob grösser oder kleiner
                if (BoxVomSpieler > RandomZahl)
                {
                    //Zahl ist Kleiner
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Die gesuchte Zahl ist kleiner!");
                    Console.ResetColor();
                    Versuche++;
                }
                else if (BoxVomSpieler < RandomZahl)
                {
                    //Zahl ist grösser
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Die gesuchte Zahl ist grösser!");
                    Console.ResetColor();
                    Versuche++;
                }
                else
                //Zahl erraten
                {
                    Versuche++;
                    Console.WriteLine($"Du hast die Zahl erraten! Die Zahl war {RandomZahl}.");
                    Console.WriteLine($"Du hast {Versuche} Versuche gebraucht...");
                }
            }
        //Weiterspielen
        AnfrageWeiterSpielen:
            Console.WriteLine("Möchtest du weiter spielen? 0=JA  1=NEIN");
            string antwort = Console.ReadLine();

            if (antwort == "0")
            {
                goto NeuesSpiel;
            }
            else if (antwort == "1")
            {
                Console.WriteLine("Vielen Dank für's Spielen!");
                Console.ForegroundColor= ConsoleColor.Green;
                Console.WriteLine("Zum Beenden 2x Enter drücken.");
                Console.ResetColor();
                Console.ReadLine();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Falsche Eingabe! Bitte gib nur 0 oder 1 ein!");
                Console.ResetColor();
                goto AnfrageWeiterSpielen;
            }

        }
    }
}
