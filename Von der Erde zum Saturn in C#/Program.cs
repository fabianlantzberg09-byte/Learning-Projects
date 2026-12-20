using System;

namespace Von_der_Erde_zum_Saturn_in_CSharp
{
    class Program
    {
        static void Main()
        {
            // Initialisirung der Benötigten Variablen
            double geschwindigkeit = 0;
            int answer;
            bool geschwindigkeitValidation = false; // Für das Sicherstellen einer Gültigen Eingabe.

            Console.WriteLine("Von der Erde zum Saturn in C#\n");
            Console.WriteLine("Dieses Programm berechnet die Reisezeit von der Erde zum Saturn, ");
            Console.WriteLine("basierend auf der Geschwindigkeit des Raumschiffs und der Entfernung \nzwischen den beiden Planeten.");

            while (!(geschwindigkeitValidation)) /* Für das Sicherstellen eineer Gültigen Eingabe 
                                                  * und das ermöglichen eine neue Geschwindigkeit einzugeben
                                                  */
            {
                Console.WriteLine("\nBitte geben sie ihre Geschwindigkeit in km/h ein: ");

                string input = Console.ReadLine();                      // Einlesen einer Benutzereingabe
                if (double.TryParse(input, out geschwindigkeit))        // Konvertieren dieser Eingabe in ein double
                {
                    if (geschwindigkeit <= 0)                           // Verhindern einer geschwindigkeit <= 0
                    {
                        Console.WriteLine("Die Geschwindigkeit muss höher als 0 sein.");
                    }
                    else
                    {
                        Console.WriteLine($"\n{geschwindigkeit} km/h ist eine gültige Eingabe.");
                        geschwindigkeitValidation = true;
                    }
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe");
                    Console.WriteLine("Bitte nur zahlen höher als 0 eingeben");     // Dem Benutzer helfen das Problem zu lösen
                }
            }
            bool entscheidungsValidator = false;
            while (!(entscheidungsValidator))                   // Validieren der Benutzereingabe
            {
                Console.WriteLine("Welche Berechnung möchten sie durchführen?\n\n");  /* Dem Nutzer die Möglichkeit bieten eine 
                                                                                       *oder beide berechnungsmöglichkeiten zu wählen
                                                                                       *(Spart auch ein wenig performence) */
                Console.WriteLine("1. Normale Reisezeit");                             
                Console.WriteLine("2. Zusammengerechnete Reisezeit");                   
                Console.WriteLine("3. Beide");
                string input = Console.ReadLine();             // Einlesen der Benutzereingabe

                if (int.TryParse(input, out answer))
                {

                    switch (answer)                     // Die Jeweiligen Ergebnise nach wahl mit Methoden berechnen und ausgeben
                    {
                        case 1:
                            entscheidungsValidator = true;
                            var reiseZeit = reiseZeitBerechnung(geschwindigkeit);

                            ausgabeReiseZeitBerechnung(reiseZeit.reiseZeitY, reiseZeit.reiseZeitD, reiseZeit.reiseZeitH);
                            break;

                        case 2:
                            entscheidungsValidator = true;
                            var gesamtReiseZeit = gesamtZeitBerechnung(geschwindigkeit);

                            ausgabeGesamtReiseZeitBerechnung(gesamtReiseZeit.sekunden, gesamtReiseZeit.minuten, gesamtReiseZeit.stunden, gesamtReiseZeit.tage, gesamtReiseZeit.monate, gesamtReiseZeit.jahre);
                            break;

                        case 3:
                            entscheidungsValidator = true;
                            var ergebnisseN = reiseZeitBerechnung(geschwindigkeit);
                            var ergebnisseG = gesamtZeitBerechnung(geschwindigkeit);

                            ausgabeReiseZeitBerechnung(ergebnisseN.reiseZeitY, ergebnisseN.reiseZeitD, ergebnisseN.reiseZeitH);
                            ausgabeGesamtReiseZeitBerechnung(ergebnisseG.sekunden, ergebnisseG.minuten, ergebnisseG.stunden, ergebnisseG.tage, ergebnisseG.monate, ergebnisseG.jahre);
                            break;

                        default:                                                // Im falle einer Ungültigen Eingabe (Zahl)
                            Console.WriteLine("Ungültige Eingabe !");
                            Console.WriteLine("Nur 1, 2, 3 sind erlaubt !");
                            continue;
                    }
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe !");                    // Im falle einer Ungültigen Eingabe (keine zahl)
                    Console.WriteLine("Bitte nur die zahlen 1-3 eingeben !");
                }
            }
            Console.ReadKey(); /* Ende des Programmes nichts darunter Schreiben sondern nur darüber !!!
                                  Sonst Schließt sich das Programm bevor man etwas lesen konnte !!! */
        }
        static (double reiseZeitY, double reiseZeitD, double reiseZeitH) reiseZeitBerechnung(double geschwindigkeit) // Methode zm berechnen der Reisezeit
        {
            double reiseZeitH = 1_400_000_000 / geschwindigkeit;
            double reiseZeitD = reiseZeitH / 24;
            double reiseZeitY = reiseZeitD / 365.25;
            return (reiseZeitY, reiseZeitD, reiseZeitH);
        } // Methode zum berechnen der Gesamtreisezeit
        static (double sekunden, double minuten, double stunden, double tage, double monate, double jahre) gesamtZeitBerechnung(double geschwindigkeit)
        {                                                                               
            double sekunden = 1_400_000_000 / geschwindigkeit * 3600;

            double jahre = Math.Floor(sekunden / (365.25 * 24 * 60 * 60));
            sekunden = sekunden % (365.25 * 24 * 60 * 60);

            double monate = Math.Floor(sekunden / (30 * 24 * 60 * 60));
            sekunden = sekunden % (30 * 24 * 60 * 60);

            double tage = Math.Floor(sekunden / (24 * 60 * 60));
            sekunden = sekunden % (24 * 60 * 60);

            double stunden = Math.Floor(sekunden / (60 * 60));
            sekunden = sekunden % (60 * 60);

            double minuten = Math.Floor(sekunden / 60);
            sekunden = sekunden % 60;

            return (sekunden, minuten, stunden, tage, monate, jahre);
        }
        static void ausgabeReiseZeitBerechnung(double reiseZeitY, double reiseZeitD, double reiseZeitH)
        {
            Console.WriteLine("\nIhre Reisezeiten betragen:");
            Console.WriteLine($"\nIhre Reisezeit in Jahren : {Math.Round(reiseZeitY, 2)}");
            Console.WriteLine($"Ihre Reisezeit in Tagen  : {Math.Round(reiseZeitD, 2)}");
            Console.WriteLine($"Ihre Reisezeit in Stunden: {Math.Round(reiseZeitH, 2)}");
        }
        static void ausgabeGesamtReiseZeitBerechnung(double sekunden, double minuten, double stunden, double tage, double monate, double jahre)
        {
            Console.WriteLine("\nIhre Gesamtreisezeit beträgt:");
            Console.WriteLine($"\n{jahre}\tJahre");
            Console.WriteLine($"{monate}\tMonate");
            Console.WriteLine($"{tage}\tTage");
            Console.WriteLine($"{stunden}\tStunden");
            Console.WriteLine($"{minuten}\tMinuten");
            Console.WriteLine($"{sekunden}\tSekunden");
        }
    }
}