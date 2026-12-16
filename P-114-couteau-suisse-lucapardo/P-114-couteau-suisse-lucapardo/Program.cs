using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace P_114_couteau_suisse_lucapardo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool continuer = true;
            while (continuer)
            {
                Console.Clear();
                Console.WriteLine("Veuillez choisir votre partie du couteau");
                Console.WriteLine("[1]: Conversion morse");
                Console.WriteLine("[2]: Conversion bases");
                Console.WriteLine("[3]: Stéganographie");
                Console.WriteLine("[0]: Quitter");
                Console.Write("Votre choix: ");

                string choix = Console.ReadLine();
                switch (choix)
                {
                    case "1": Console.Clear(); CaracterBeep(ConvertionMorse()); break;
                    case "2": Console.Clear(); ConvertionBases(); break;
                    case "3": Console.Clear();
                        Console.Write("[1]: Encoder" + "\n[2]: Decoder" + "\nVotre choix: ");
                        string choixStegano = Console.ReadLine();
                        switch (choixStegano) 
                        {
                            case "1": Console.Clear();EncodeMessage();break;
                            case "2": Console.Clear();DecodageMessage();break;
                        }
                        break;

                    case "0": Environment.Exit(0); break;
                    default: Console.WriteLine("Veuillez réessayer"); Thread.Sleep(500); Console.Clear(); break;

                }
                if (continuer)
                {
                    Console.WriteLine("\nAppuyez sur une touche pour revenir au menu...");
                    Console.ReadKey();
                }
            }
        }
        static string ConvertionMorse() 
        {
            Console.Write("Veuillez entrer la phrase que vous voulez convertir en morse (sans accents):");
            string phraseCaracter = Console.ReadLine();
            phraseCaracter = phraseCaracter.ToUpper();
            string phraseMorse = " ";
            foreach (char caracter in phraseCaracter) 
            {
                switch (caracter)
                {
                    case 'A': phraseMorse += ".- "; break;
                    case 'B': phraseMorse += "-... "; break;
                    case 'C': phraseMorse += "-.-. "; break;
                    case 'D': phraseMorse += "-.. "; break;
                    case 'E': phraseMorse += ". "; break;
                    case 'F': phraseMorse += "..-. "; break;
                    case 'G': phraseMorse += "--. "; break;
                    case 'H': phraseMorse += ".... "; break;
                    case 'I': phraseMorse += ".. "; break;
                    case 'J': phraseMorse += ".--- "; break;
                    case 'K': phraseMorse += "-.- "; break;
                    case 'L': phraseMorse += ".-.. "; break;
                    case 'M': phraseMorse += "-- "; break;
                    case 'N': phraseMorse += "-."; break;
                    case 'O': phraseMorse += "--- "; break;
                    case 'P': phraseMorse += ".--. "; break;
                    case 'Q': phraseMorse += "--.- "; break;
                    case 'R': phraseMorse += ".-. "; break;
                    case 'S': phraseMorse += "... "; break;
                    case 'T': phraseMorse += "- "; break;
                    case 'U': phraseMorse += "..- "; break;
                    case 'V': phraseMorse += "...- "; break;
                    case 'W': phraseMorse += ".-- "; break;
                    case 'X': phraseMorse += "-..- "; break;
                    case 'Y': phraseMorse += "-.-- "; break;
                    case 'Z': phraseMorse += "--.. "; break;
                    case '0': phraseMorse += "----- "; break;
                    case '1': phraseMorse += ".---- "; break;
                    case '2': phraseMorse += "..--- "; break;
                    case '3': phraseMorse += "...-- "; break;
                    case '4': phraseMorse += "....- "; break;
                    case '5': phraseMorse += "..... "; break;
                    case '6': phraseMorse += "-.... "; break;
                    case '7': phraseMorse += "--... "; break;
                    case '8': phraseMorse += "---.. "; break;
                    case '9': phraseMorse += "----. "; break;
                    case ' ': phraseMorse += " / "; break;
                    default:Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"Votre phrase contient une erreur -> '{caracter}'. Ce caractere a été ignoré"); Console.ResetColor(); break;
                }
            }
            return phraseMorse;
            
        }
        static void CaracterBeep(string phraseMorse) 
        {
            foreach (char morse in phraseMorse) 
            {
                Console.Write(morse);
                if (morse == '.')
                {
                    Console.Beep(700, 100);
                }
                else if (morse == '-')
                {
                    Console.Beep(700, 300);
                }
            }
        }

        static void ConvertionBases()
        {
            Console.WriteLine("Veuillez choisir la base de la valeur que vous voulez convertir:");
            Console.WriteLine("[1]: Base 2 à base 10");
            Console.WriteLine("[2]: Base 10 à base 2");
            Console.WriteLine("[3]: Base 16 à base 10");
            Console.WriteLine("[4]: Base 10 à base 16");
            Console.WriteLine("[5]: Base 8 à base 2");
            Console.WriteLine("[6]: Base 2 à base 8");

            Console.Write("Votre choix: ");
            string choixBaseValeur = Console.ReadLine();

            switch (choixBaseValeur)
                {
                    case "1":
                        {
                            Console.Write("Veuillez saisir une valeur en base 2 : ");
                            string valeur = Console.ReadLine();
                            int resultat = 0;
                            int puissance = 0;
                            bool erreur = false;
                            foreach (char c in valeur)
                            {
                                if (c != '0' && c != '1') 
                                {
                                        Console.Write($"Le nombre ne doit contenir que des 0 et des 1 (ERREUR -> {c}).\n");
                                        erreur = true;
                                        
                                }
                            }
                            if (erreur == false) 
                            {
                                for (int i = valeur.Length - 1; i >= 0; i--)
                                {
                                    int bit = valeur[i] - '0';
                                    resultat += bit * (int)Math.Pow(2, puissance);
                                    puissance++;
                                }
                                Console.WriteLine("Résultat en base 10 : " + resultat);
                            }
                            break;
                        }
                case "2":
                    {
                        int valeur;
                        Console.Write("Veuillez saisir une valeur en base 10 : ");
                        while (!int.TryParse(Console.ReadLine(), out valeur) || valeur < 0)
                        {
                            Console.Write("ERREUR -> Veuillez entrer un nombre entier positif : ");
                        }
                        string resultat = "";
                        while (valeur > 0)
                        {
                            int reste = valeur % 2;
                            resultat = reste + resultat;
                            valeur = valeur / 2;
                        }
                        Console.WriteLine("Résultat en base 2 : " + resultat);
                        break;
                    }
                case "3":
                        {
                            Console.Write("Veuillez saisir une valeur en base 16 : ");
                            string valeur = Console.ReadLine().ToUpper();
                            int resultat = 0;
                            for (int i = 0; i < valeur.Length; i++)
                            {
                                    char chiffre = valeur[i];
                                    int nombre = 0;
                                
                                if (chiffre >= '0' && chiffre <= '9')
                                {
                                        nombre = chiffre - '0';
                                }
                                else if(chiffre >= 'A' && chiffre <= 'F') 
                                { 
                                    nombre = chiffre - 'A' + 10;
                                }
                                    resultat = resultat * 16 + nombre;
                            }

                        Console.WriteLine("Résultat en base 10 : " + resultat);
                        break;
                        }
                    case "4":
                        {

                            Console.Write("Veuillez saisir une valeur en base 10 : ");
                            int valeur = int.Parse(Console.ReadLine());
                            string resultat = "";
                            while (valeur > 0)
                            {
                                int reste = valeur % 16;
                                if (reste < 10)
                                {
                                    resultat = reste + resultat;
                                }
                                else
                                {
                                    resultat = (char)('A' + reste - 10) + resultat;
                                }
                                valeur = valeur / 16;
                            }
                            Console.WriteLine("Résultat en base 16 : " + resultat);
                            break;
                        }
                    case "5":
                    {
                        Console.Write("Veuillez saisir une valeur en base 8 : ");
                        string valeur = Console.ReadLine();
                        string resultat = "";
                        string resultatTrim = "";
                        for (int i = 0; i < valeur.Length; i++)
                        {
                            bool erreur = false;
                            foreach (char c in valeur)
                            {
                                if (c < '0' || c > '7')
                                {
                                    Console.Write($"Le nombre ne doit contenir que des valeur entre 0 et 7 (ERREUR -> {c}).\n");
                                    erreur = true;
                                }
                            }
                            if (erreur == false)
                            {
                                int chiffre = valeur[i] - '0';
                                string binaire = "";
                                while (chiffre > 0)
                                {
                                    int reste = chiffre % 2;
                                    binaire = reste + binaire;
                                    chiffre = chiffre / 2;
                                }
                                binaire = binaire.PadLeft(3, '0');
                                resultat += binaire;
                                resultatTrim = resultat.TrimStart('0');
                                Console.WriteLine("Résultat en base 2 : " + resultatTrim);  
                            }
                        }
                        break;
                        
                    }
                    case "6":
                        {
                            Console.Write("Veuillez saisir une valeur en base 2 : ");
                            string valeur = Console.ReadLine();
                            foreach (char c in valeur)
                            {
                                if (c != '0' && c != '1')
                                    throw new ArgumentException("Le nombre ne doit contenir que des 0 et des 1.");
                            }
                            valeur = valeur.TrimStart('0');

                            int bitsrestant = valeur.Length % 3;
                            if (bitsrestant != 0)
                            {
                                valeur = valeur.PadLeft(valeur.Length + (3 - bitsrestant), '0');
                            }
                            string octal = "";
                            for (int i = 0; i < valeur.Length; i += 3)
                            {
                                string group = valeur.Substring(i, 3);
                                int value = (group[0] - '0') * 4 + (group[1] - '0') * 2 + (group[2] - '0') * 1;
                                octal += value.ToString();
                            }
                            Console.WriteLine("Résultat en base 8 : " + octal);
                                break;
                            }
                    default:
                        Console.WriteLine("Choix invalide, veuillez réessayer."); Thread.Sleep(500); Console.Clear(); ConvertionBases(); break;
                }
        }


        static void EncodeMessage()
        {
            string POINT = "\u200B";
            string TIRET = "\u200C";
            string SEPARATEUR = "\u2060";
            string ESPACE = "\u200E";

            Console.Write("Veuillez entrer le texte porteur : ");
            string textePorteur = Console.ReadLine().ToUpper();

            Console.Write("Veuillez saisir votre message secret : ");
            string messageSecret = Console.ReadLine().ToUpper();

            if (textePorteur == "")
            {
                Console.WriteLine("Le texte doit être rempli.");
                return;
            }

            string messageEncode = "";

            foreach (char lettre in messageSecret)
            {
                string code = "";

                switch (lettre)
                {
                    case 'A': code = POINT + TIRET; break;
                    case 'B': code = TIRET + POINT + POINT + POINT; break;
                    case 'C': code = TIRET + POINT + TIRET + POINT; break;
                    case 'D': code = TIRET + POINT + POINT; break;
                    case 'E': code = POINT; break;
                    case 'F': code = POINT + POINT + TIRET + POINT; break;
                    case 'G': code = TIRET + TIRET + POINT; break;
                    case 'H': code = POINT + POINT + POINT + POINT; break;
                    case 'I': code = POINT + POINT; break;
                    case 'J': code = POINT + TIRET + TIRET + TIRET; break;
                    case 'K': code = TIRET + POINT + TIRET; break;
                    case 'L': code = POINT + TIRET + POINT + POINT; break;
                    case 'M': code = TIRET + TIRET; break;
                    case 'N': code = TIRET + POINT; break;
                    case 'O': code = TIRET + TIRET + TIRET; break;
                    case 'P': code = POINT + TIRET + TIRET + POINT; break;
                    case 'Q': code = TIRET + TIRET + POINT + TIRET; break;
                    case 'R': code = POINT + TIRET + POINT; break;
                    case 'S': code = POINT + POINT + POINT; break;
                    case 'T': code = TIRET; break;
                    case 'U': code = POINT + POINT + TIRET; break;
                    case 'V': code = POINT + POINT + POINT + TIRET; break;
                    case 'W': code = POINT + TIRET + TIRET; break;
                    case 'X': code = TIRET + POINT + POINT + TIRET; break;
                    case 'Y': code = TIRET + POINT + TIRET + TIRET; break;
                    case 'Z': code = TIRET + TIRET + POINT + POINT; break;
                    case '0': code = TIRET + TIRET + TIRET + TIRET + TIRET; break;
                    case '1': code = POINT + TIRET + TIRET + TIRET + TIRET; break;
                    case '2': code = POINT + POINT + TIRET + TIRET + TIRET; break;
                    case '3': code = POINT + POINT + POINT + TIRET + TIRET; break;
                    case '4': code = POINT + POINT + POINT + POINT + TIRET; break;
                    case '5': code = POINT + POINT + POINT + POINT + POINT; break;
                    case '6': code = TIRET + POINT + POINT + POINT + POINT; break;
                    case '7': code = TIRET + TIRET + POINT + POINT + POINT; break;
                    case '8': code = TIRET + TIRET + TIRET + POINT + POINT; break;
                    case '9': code = TIRET + TIRET + TIRET + TIRET + POINT; break;
                    case ' ':messageEncode += ESPACE; continue;
                    default:Console.WriteLine("Caractère non reconnu: " + lettre); continue;
                }

                messageEncode += code + SEPARATEUR;
            }

            string messageFinal = "";
            int position = 0;

            for (int i = 0; i < textePorteur.Length; i++)
            {
                messageFinal += textePorteur[i];

                int nombre = messageEncode.Length / textePorteur.Length;

                for (int j = 0; j < nombre && position < messageEncode.Length; j++)
                {
                    messageFinal += messageEncode[position];
                    position++;
                }
            }

            while (position < messageEncode.Length)
            {
                messageFinal += messageEncode[position];
                position++;
            }
            string chemin = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            if (!Directory.Exists(chemin))
            {
                Console.WriteLine("Fichier introuvable.");
                return;
            }

            Console.WriteLine("\nMessage final:");
            Console.WriteLine(messageFinal);
            File.WriteAllText(Path.Combine(chemin, "stégano.txt"), messageFinal);


            Console.WriteLine("Le fichier stégano.txt a été créé.");
        }


        static void DecodageMessage()
        {
            char POINT = '\u200B';
            char TIRET = '\u200C';
            char SEPARATEUR = '\u2060';
            char ESPACE = '\u200E';

            string chemin = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\stégano.txt";

            if (!File.Exists(chemin))
            {
                Console.WriteLine("Fichier introuvable.");
                return;
            }

            string texte = File.ReadAllText(chemin);

            string messageSecret = "";
            string lettreMorse = "";

            foreach (char caractere in texte)
            {
                if (caractere == POINT)
                {
                    lettreMorse += ".";
                }
                else if (caractere == TIRET)
                {
                    lettreMorse += "-";
                }
                else if (caractere == SEPARATEUR)
                {
                    switch (lettreMorse)
                    {
                        case ".-": messageSecret += "A"; break;
                        case "-...": messageSecret += "B"; break;
                        case "-.-.": messageSecret += "C"; break;
                        case "-..": messageSecret += "D"; break;
                        case ".": messageSecret += "E"; break;
                        case "..-.": messageSecret += "F"; break;
                        case "--.": messageSecret += "G"; break;
                        case "....": messageSecret += "H"; break;
                        case "..": messageSecret += "I"; break;
                        case ".---": messageSecret += "J"; break;
                        case "-.-": messageSecret += "K"; break;
                        case ".-..": messageSecret += "L"; break;
                        case "--": messageSecret += "M"; break;
                        case "-.": messageSecret += "N"; break;
                        case "---": messageSecret += "O"; break;
                        case ".--.": messageSecret += "P"; break;
                        case "--.-": messageSecret += "Q"; break;
                        case ".-.": messageSecret += "R"; break;
                        case "...": messageSecret += "S"; break;
                        case "-": messageSecret += "T"; break;
                        case "..-": messageSecret += "U"; break;
                        case "...-": messageSecret += "V"; break;
                        case ".--": messageSecret += "W"; break;
                        case "-..-": messageSecret += "X"; break;
                        case "-.--": messageSecret += "Y"; break;
                        case "--..": messageSecret += "Z"; break;
                        case "-----": messageSecret += "0"; break;
                        case ".----": messageSecret += "1"; break;
                        case "..---": messageSecret += "2"; break;
                        case "...--": messageSecret += "3"; break;
                        case "....-": messageSecret += "4"; break;
                        case ".....": messageSecret += "5"; break;
                        case "-....": messageSecret += "6"; break;
                        case "--...": messageSecret += "7"; break;
                        case "---..": messageSecret += "8"; break;
                        case "----.": messageSecret += "9"; break;
                    }
                    lettreMorse = "";
                }
                else if (caractere == ESPACE)
                {
                    messageSecret += " ";
                }
            }
            Console.WriteLine("\nMessage secret décodé:");
            Console.WriteLine(messageSecret);
        }



    }
}
