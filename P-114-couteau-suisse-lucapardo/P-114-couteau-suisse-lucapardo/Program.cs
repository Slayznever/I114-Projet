// Projet : Couteau suisse
// Description : Programme qui permet de convertir du texte en morse, de convertir des nombres entre différentes bases et de cacher un message dans un texte.
// Auteur : Luca Pardo
// Ce fichier contient le menu principal ainsi que les fonctions utilisées par le programme.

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

            // Permet d'afficher correctement les accents et les caractères spéciaux dans la console.
            Console.OutputEncoding = Encoding.UTF8;
            //boucle de fonctionnement
            // Cette variable permet de garder le menu ouvert tant que le programme n'est pas quitté.
            bool continuer = true;
            while (continuer)
            {
                // J'efface la console pour que le menu soit plus propre à chaque affichage.
                Console.Clear();
                Console.WriteLine("Veuillez choisir votre partie du couteau");
                Console.WriteLine("[1]: Conversion morse");
                Console.WriteLine("[2]: Conversion bases");
                Console.WriteLine("[3]: Stéganographie");
                Console.WriteLine("[0]: Quitter");
                Console.Write("Votre choix: ");
                //choix de fonctionalité
                // Je récupère le choix écrit par l'utilisateur pour savoir quelle fonction lancer.
                string choix = Console.ReadLine();
                switch (choix)
                {
                    // Selon le choix, je lance la conversion correspondante.
                    case "1": Console.Clear(); CaracterBeep(ConvertionMorse()); break;
                    case "2": Console.Clear(); ConvertionBases(); break;
                    case "3":
                        Console.Clear();
                        // En stéganographie, l'utilisateur doit choisir s'il veut cacher ou lire un message.
                        Console.Write("[1]: Encoder" + "\n[2]: Decoder" + "\nVotre choix: ");
                        // Je récupère le choix entre l'encodage et le décodage.
                        string choixStegano = Console.ReadLine();
                        switch (choixStegano)
                        {
                            case "1": Console.Clear(); EncodeMessage(); break;
                            case "2": Console.Clear(); DecodageMessage(); break;
                        }
                        break;

                    // Ferme directement le programme si l'utilisateur choisit 0.
                    case "0": Environment.Exit(0); break;
                    // Si le choix ne correspond à aucune option, j'affiche un message d'erreur.
                    default: Console.WriteLine("Veuillez réessayer"); Thread.Sleep(500); Console.Clear(); break;

                }
                if (continuer)
                {
                    // Attend une touche avant de revenir au menu, pour laisser le temps de lire le résultat.
                    Console.WriteLine("\nAppuyez sur une touche pour revenir au menu...");
                    Console.ReadKey();
                }
            }
        }
        // Cette fonction transforme chaque caractère du texte en son équivalent en code morse.
        //Conversion de texte en morse
        static string ConvertionMorse()
        {
            // Je demande le texte à convertir. Les accents ne sont pas pris en charge dans cette version.
            Console.Write("Veuillez entrer la phrase que vous voulez convertir en morse (sans accents):");
            string phraseCaracter = Console.ReadLine();
            // Je passe tout en majuscules pour pouvoir comparer les lettres avec les cases du switch.
            phraseCaracter = phraseCaracter.ToUpper();
            // Cette variable va contenir le résultat en morse au fur et à mesure de la conversion.
            string phraseMorse = " ";
            // Je parcours le texte caractère par caractère.
            //check chaque caractère de la phrase dans le switch
            foreach (char caracter in phraseCaracter)
            {
                // Le switch permet de retrouver le code morse qui correspond à chaque caractère.
                //Toutes les valeurs en morse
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
                    // Dans le code morse, le slash permet de séparer les mots.
                    case ' ': phraseMorse += " / "; break;
                    // Si le caractère n'est pas reconnu, je préviens l'utilisateur et je ne l'ajoute pas au résultat.
                    default: Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"Votre phrase contient une erreur -> '{caracter}'. Ce caractere a été ignoré"); Console.ResetColor(); break;
                }
            }
            // Je renvoie le texte converti pour qu'il puisse être utilisé par la fonction qui fait les bips.
            return phraseMorse;

        }
        // Cette fonction affiche le morse et joue un bip différent selon qu'il s'agit d'un point ou d'un tiret.
        //fonctionalité de bruit quand le morse s'écrit
        static void CaracterBeep(string phraseMorse)
        {
            // Je parcours le code morse caractère par caractère pour l'afficher et produire le son.
            foreach (char morse in phraseMorse)
            {
                Console.Write(morse);
                // Un point correspond à un bip court.
                if (morse == '.')
                {
                    Console.Beep(700, 100);
                    Thread.Sleep(200);
                }
                // Un tiret correspond à un bip plus long.
                else if (morse == '-')
                {
                    Console.Beep(700, 300);
                    Thread.Sleep(500);

                }
            }
        }

        // Cette fonction regroupe les différentes conversions entre les bases 2, 8, 10 et 16.
        //Conversion des bases
        static void ConvertionBases()
        {
            // J'affiche les conversions disponibles pour que l'utilisateur puisse choisir.
            Console.WriteLine("Veuillez choisir la base de la valeur que vous voulez convertir:");
            Console.WriteLine("[1]: Base 2 à base 10");
            Console.WriteLine("[2]: Base 10 à base 2");
            Console.WriteLine("[3]: Base 16 à base 10");
            Console.WriteLine("[4]: Base 10 à base 16");
            Console.WriteLine("[5]: Base 8 à base 2");
            Console.WriteLine("[6]: Base 2 à base 8");

            Console.Write("Votre choix: ");
            // Je récupère le numéro de la conversion choisie.
            string choixBaseValeur = Console.ReadLine();
            // Le switch exécute le bloc correspondant au choix de l'utilisateur.
            //Le choix de conversion des bases
            switch (choixBaseValeur)
            {
                // Conversion de la base 2 vers la base 10.
                //conversion binaire à décimal
                case "1":
                    {
                        Console.Write("Veuillez saisir une valeur en base 2 : ");
                        string valeur = Console.ReadLine();
                        // resultat contient le nombre final et puissance indique la position du bit.
                        int resultat = 0;
                        int puissance = 0;
                        // Cette variable sert à retenir si j'ai trouvé un caractère qui n'est pas autorisé.
                        bool erreur = false;
                        // Je vérifie que la valeur contient uniquement des 0 et des 1.
                        foreach (char c in valeur)
                        {
                            if (c != '0' && c != '1')
                            {
                                Console.Write($"Le nombre ne doit contenir que des 0 et des 1 (ERREUR -> {c}).\n");
                                erreur = true;

                            }
                        }
                        // Je fais le calcul seulement si tous les caractères sont valides.
                        if (erreur == false)
                        {
                            // Je commence par le bit tout à droite, qui correspond à la puissance 0.
                            for (int i = valeur.Length - 1; i >= 0; i--)
                            {
                                // Je transforme le caractère '0' ou '1' en nombre entier.
                                int bit = valeur[i] - '0';
                                // J'ajoute le bit multiplié par sa puissance de 2 au résultat.
                                resultat += bit * (int)Math.Pow(2, puissance);
                                puissance++;
                            }
                            Console.WriteLine("Résultat en base 10 : " + resultat);
                        }
                        break;
                    }
                // Conversion de la base 10 vers la base 2.
                //conversion décimal à binaire
                case "2":
                    {
                        int valeur;
                        Console.Write("Veuillez saisir une valeur en base 10 : ");
                        // TryParse vérifie que la saisie est un entier et je refuse aussi les nombres négatifs.
                        while (!int.TryParse(Console.ReadLine(), out valeur) || valeur < 0)
                        {
                            Console.Write("ERREUR -> Veuillez entrer un nombre entier positif : ");
                        }
                        // Je construis le résultat binaire petit à petit.
                        string resultat = "";
                        while (valeur > 0)
                        {
                            // Je récupère le reste de la division par 2 : il donne le prochain bit.
                            int reste = valeur % 2;
                            // J'ajoute le reste au début, car les restes sont trouvés dans l'ordre inverse.
                            resultat = reste + resultat;
                            // Je divise le nombre par 2 pour continuer avec la suite du calcul.
                            valeur = valeur / 2;
                        }
                        Console.WriteLine("Résultat en base 2 : " + resultat);
                        break;
                    }
                // Conversion de la base 16 vers la base 10.
                //conversion hexadécimal à décimal
                case "3":
                    {
                        Console.Write("Veuillez saisir une valeur en base 16 : ");
                        // Je passe en majuscules pour gérer aussi les lettres a à f.
                        string valeur = Console.ReadLine().ToUpper();
                        int resultat = 0;
                        for (int i = 0; i < valeur.Length; i++)
                        {
                            // Je prends le caractère actuel pour le convertir en valeur numérique.
                            char chiffre = valeur[i];
                            int nombre = 0;

                            // Les caractères de 0 à 9 gardent leur valeur habituelle.
                            if (chiffre >= '0' && chiffre <= '9')
                            {
                                nombre = chiffre - '0';
                            }
                            // Les lettres A à F représentent les valeurs de 10 à 15.
                            else if (chiffre >= 'A' && chiffre <= 'F')
                            {
                                nombre = chiffre - 'A' + 10;
                            }
                            // Je décale le résultat d'une position en base 16 puis j'ajoute le chiffre.
                            resultat = resultat * 16 + nombre;
                        }

                        Console.WriteLine("Résultat en base 10 : " + resultat);
                        break;
                    }
                // Conversion de la base 10 vers la base 16.
                //conversion décimal à hexadécimal
                case "4":
                    {

                        Console.Write("Veuillez saisir une valeur en base 10 : ");
                        // Je récupère le nombre décimal saisi par l'utilisateur.
                        int valeur = int.Parse(Console.ReadLine());
                        string resultat = "";
                        while (valeur > 0)
                        {
                            // Le reste de la division par 16 donne le prochain chiffre hexadécimal.
                            int reste = valeur % 16;
                            // Si le reste est inférieur à 10, je peux l'ajouter comme chiffre.
                            if (reste < 10)
                            {
                                resultat = reste + resultat;
                            }
                            else
                            {
                                // Pour les valeurs de 10 à 15, je convertis le reste en lettre de A à F.
                                resultat = (char)('A' + reste - 10) + resultat;
                            }
                            // Je divise par 16 pour calculer le chiffre suivant.
                            valeur = valeur / 16;
                        }
                        Console.WriteLine("Résultat en base 16 : " + resultat);
                        break;
                    }
                // Conversion de la base 8 vers la base 2.
                //conversion octal à binaire
                case "5":
                    {
                        Console.Write("Veuillez saisir une valeur en base 8 : ");
                        string valeur = Console.ReadLine();
                        // resultat garde les groupes binaires et resultatTrim enlève les zéros au début pour l'affichage.
                        string resultat = "";
                        string resultatTrim = "";
                        for (int i = 0; i < valeur.Length; i++)
                        {
                            // Je vérifie que chaque caractère est compris entre 0 et 7, comme demandé en base 8.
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
                                // Je transforme le caractère octal en entier.
                                int chiffre = valeur[i] - '0';
                                // Cette variable va contenir l'équivalent binaire du chiffre octal.
                                string binaire = "";
                                // Je convertis le chiffre en binaire en utilisant les divisions par 2.
                                while (chiffre > 0)
                                {
                                    int reste = chiffre % 2;
                                    binaire = reste + binaire;
                                    chiffre = chiffre / 2;
                                }
                                // Chaque chiffre en base 8 correspond à exactement 3 bits, donc je complète avec des zéros si besoin.
                                binaire = binaire.PadLeft(3, '0');
                                resultat += binaire;
                                // J'enlève les zéros au début du résultat pour obtenir un affichage plus lisible.
                                resultatTrim = resultat.TrimStart('0');
                                Console.WriteLine("Résultat en base 2 : " + resultatTrim);
                            }
                        }
                        break;

                    }
                // Conversion de la base 2 vers la base 8.
                //conversion binaire à octal
                case "6":
                    {
                        Console.Write("Veuillez saisir une valeur en base 2 : ");
                        string valeur = Console.ReadLine();
                        // Je vérifie que la valeur contient uniquement des bits.
                        foreach (char c in valeur)
                        {
                            if (c != '0' && c != '1')
                                throw new ArgumentException("Le nombre ne doit contenir que des 0 et des 1.");
                        }
                        // Les zéros au début ne changent pas la valeur du nombre, je peux donc les retirer.
                        valeur = valeur.TrimStart('0');

                        // Je regarde combien de bits il manque pour avoir des groupes de 3.
                        int bitsrestant = valeur.Length % 3;
                        if (bitsrestant != 0)
                        {
                            // J'ajoute des zéros à gauche pour compléter le dernier groupe de 3 bits.
                            valeur = valeur.PadLeft(valeur.Length + (3 - bitsrestant), '0');
                        }
                        // Cette variable va contenir le résultat final en base 8.
                        string octal = "";
                        // Je lis le binaire par groupes de 3 bits, car 3 bits correspondent à un chiffre octal.
                        for (int i = 0; i < valeur.Length; i += 3)
                        {
                            // Je récupère les 3 bits du groupe actuel.
                            string group = valeur.Substring(i, 3);
                            // Je calcule la valeur du groupe avec les poids 4, 2 et 1.
                            int value = (group[0] - '0') * 4 + (group[1] - '0') * 2 + (group[2] - '0') * 1;
                            // J'ajoute le chiffre obtenu au résultat octal.
                            octal += value.ToString();
                        }
                        Console.WriteLine("Résultat en base 8 : " + octal);
                        break;
                    }
                default:
                    Console.WriteLine("Choix invalide, veuillez réessayer."); Thread.Sleep(500); Console.Clear(); ConvertionBases(); break;
            }
        }

        // Cette fonction cache un message secret dans un texte normal grâce à des caractères invisibles.
        static void EncodeMessage()
        {
            // Je définis des caractères Unicode invisibles pour représenter les points, les tirets, les séparateurs et les espaces.
            //variables de caractères invisibles
            string POINT = "\u200B";
            string TIRET = "\u200C";
            string SEPARATEUR = "\u2060";
            string ESPACE = "\u200E";

            // Le texte porteur est le texte visible dans lequel je vais cacher le message.
            Console.Write("Veuillez entrer le texte porteur : ");
            string textePorteur = Console.ReadLine().ToUpper();

            // Je demande ensuite le message qui doit rester caché.
            Console.Write("Veuillez saisir votre message secret : ");
            string messageSecret = Console.ReadLine().ToUpper();
            // Je vérifie que le texte porteur n'est pas vide, sinon je ne peux pas y cacher le message.
            //texte vide
            if (textePorteur == "")
            {
                Console.WriteLine("Le texte doit être rempli.");
                return;
            }

            // Cette variable va recevoir le message secret transformé en caractères invisibles.
            string messageEncode = "";

            // Je parcours chaque lettre du message secret pour la convertir en morse invisible.
            foreach (char lettre in messageSecret)
            {
                // Le code de la lettre est construit avec les caractères invisibles POINT et TIRET.
                string code = "";
                // Le switch associe chaque lettre ou chiffre à son code morse.
                //check valeur des variables combinées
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
                    // Un espace dans le message secret est représenté par un caractère invisible spécial.
                    case ' ': messageEncode += ESPACE; continue;
                    // Si le caractère n'est pas pris en charge, je le signale et je passe au suivant.
                    default: Console.WriteLine("Caractère non reconnu: " + lettre); continue;
                }

                // J'ajoute le code de la lettre puis un séparateur pour pouvoir retrouver chaque lettre au décodage.
                messageEncode += code + SEPARATEUR;
            }

            // Je prépare le texte final qui contiendra le texte visible et le message invisible.
            string messageFinal = "";
            // position permet de savoir quel caractère invisible doit être ajouté ensuite.
            int position = 0;
            // Je répartis les caractères invisibles dans le texte porteur pour mélanger le message secret au texte visible.
            //crée le message final et rend invisible le texte secret
            for (int i = 0; i < textePorteur.Length; i++)
            {
                messageFinal += textePorteur[i];

                // Je calcule combien de caractères invisibles ajouter après chaque caractère du texte porteur.
                int nombre = messageEncode.Length / textePorteur.Length;

                for (int j = 0; j < nombre && position < messageEncode.Length; j++)
                {
                    messageFinal += messageEncode[position];
                    position++;
                }
            }
            // S'il reste des caractères invisibles, je les ajoute à la fin du texte.
            //mélange le message affiché et les caractères invisibles
            while (position < messageEncode.Length)
            {
                messageFinal += messageEncode[position];
                position++;
            }
            // Je récupère le chemin du dossier Documents de l'utilisateur pour enregistrer le fichier à cet endroit.
            //chemin variable d'environnement qui crée le fichier dans documents
            string chemin = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            // Je vérifie que le dossier existe avant d'essayer d'y enregistrer le fichier.
            if (!Directory.Exists(chemin))
            {
                Console.WriteLine("Fichier introuvable.");
                return;
            }

            // J'affiche le résultat et je l'enregistre dans un fichier texte pour pouvoir le décoder plus tard.
            Console.WriteLine("\nMessage final:");
            Console.WriteLine(messageFinal);
            File.WriteAllText(Path.Combine(chemin, "stégano.txt"), messageFinal);


            Console.WriteLine("Le fichier stégano.txt a été créé.");
        }


        // Cette fonction lit le fichier créé par l'encodage et retrouve le message secret.
        static void DecodageMessage()
        {
            // Je redéclare les mêmes caractères invisibles que dans l'encodage pour pouvoir les reconnaître.
            char POINT = '\u200B';
            char TIRET = '\u200C';
            char SEPARATEUR = '\u2060';
            char ESPACE = '\u200E';
            // Je construis le chemin complet vers le fichier stégano.txt qui se trouve dans Documents.
            //chemin variable d'environnement qui check le fichier dans documents
            string chemin = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\stégano.txt";
            // Si le fichier n'existe pas, je préviens l'utilisateur et j'arrête la fonction.
            //si le fichier n'existe pas indique que le fichier est introuvable
            if (!File.Exists(chemin))
            {
                Console.WriteLine("Fichier introuvable.");
                return;
            }

            // Je lis tout le contenu du fichier pour pouvoir parcourir ses caractères.
            string texte = File.ReadAllText(chemin);

            // Cette variable va contenir le message retrouvé.
            string messageSecret = "";
            // lettreMorse stocke les points et tirets jusqu'à ce que je rencontre un séparateur.
            string lettreMorse = "";

            // Je parcours tous les caractères du fichier, y compris les caractères invisibles.
            foreach (char caractere in texte)
            {
                // Je transforme les caractères invisibles en points et tirets pour reconstruire le code morse.
                //converti la valeur invisible en caractère morse
                if (caractere == POINT)
                {
                    lettreMorse += ".";
                }
                else if (caractere == TIRET)
                {
                    lettreMorse += "-";
                }
                // Quand je trouve un séparateur, le code morse de la lettre est complet.
                else if (caractere == SEPARATEUR)
                {
                    // Je compare le code morse avec le switch pour retrouver la lettre correspondante.
                    //check ce texte morse pour réecrire en lettres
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
                    // Après avoir décodé une lettre, je vide la variable pour préparer la suivante.
                    lettreMorse = "";
                }
                // Ce caractère invisible indique un espace entre deux mots du message secret.
                else if (caractere == ESPACE)
                {
                    messageSecret += " ";
                }
            }
            // J'affiche le message secret une fois que tous les caractères ont été traités.
            Console.WriteLine("\nMessage secret décodé:");
            Console.WriteLine(messageSecret);
        }



    }
}

