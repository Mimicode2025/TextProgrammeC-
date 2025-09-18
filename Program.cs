/*metode clear*/
/*string[] pallets = [ "B14", "A11", "B12", "A13" ];
Console.WriteLine("");

Console.WriteLine($"Before: {pallets[0]}");
Array.Clear(pallets, 0, 2);
Console.WriteLine($"After: {pallets[0]}");

Console.WriteLine($"Clearing 2 ... count: {pallets.Length}");
foreach (var pallet in pallets)
{
    Console.WriteLine($"-- {pallet}");
}*/

/*Mtethode ToCharArray, join et split*/
/*string value = "abc123";
char[] valueArray = value.ToCharArray();
Array.Reverse(valueArray);
// string result = new string(valueArray);
string result = String.Join(",", valueArray);
Console.WriteLine(result);

string[] items = result.Split(',');
foreach (string item in items)
{
    Console.WriteLine(item);
}*/

/*Formatage de code*/
/*//forme composite
string first = "Hello";
string second = "World";
string result = string.Format("{0} {1}!", first, second);
Console.WriteLine(result);

//interpolation
string first2 = "Hello";
string second2 = "World";
Console.WriteLine($"{first2} {second2}!");
Console.WriteLine($"{second2} {first2}!");
Console.WriteLine($"{first2} {first2} {first2}!");

decimal price = 123.45m;
int discount = 50;
Console.WriteLine($"Price: {price:C} (Save {discount:C})"); 
//:C afficher les valeur sous format monetaire que ce soit int ou String
//elle prend en comptes le pays et le lieu et attribue le bon symbole monetaire

decimal measurement = 123456.78912m;
Console.WriteLine($"Measurement: {measurement:N} units");
//:N pour les nombre avec des virgules pour les milliers et 2 chiffres apres la virgule

decimal measurement2 = 123456.78912m;
Console.WriteLine($"Measurement: {measurement2:N4} units");
//:N4 ici le 4 represente le nombre chiffres apres la virgule

decimal tax = .36785m;
Console.WriteLine($"Tax rate: {tax:P2}");
//:P2 pourcentage avec 2 chiffres apres la virgule

//exercice interpolation
int invoiceNumber = 1201;
decimal productShares = 25.4568m;
decimal subtotal = 2750.00m;
decimal taxPercentage = .15825m;
decimal total = 3185.19m;

Console.WriteLine($"Invoice Number: {invoiceNumber}");
Console.WriteLine($"   Shares: {productShares:N3} Product");
Console.WriteLine($"     Sub Total: {subtotal:C}");
Console.WriteLine($"           Tax: {taxPercentage:P2}");
Console.WriteLine($"               Total Billed: {total:C}");
*/

/*Mise en forme de texte avec des methodes*/
/*//PadLeft et PadRight pour aligner du texte et ajouter des caracteres d'espace
string paymentId = "769C";
 string payeeName = "Mr. Stephen Ortega";
 string paymentAmount = "$5,000.00";

 var formattedLine = paymentId.PadRight(6);
 formattedLine += payeeName.PadRight(24);
 formattedLine += paymentAmount.PadLeft(10);

 Console.WriteLine(formattedLine);
 */

 /*Methode Indexof et Substring*/
 string message = "Find what is (inside the parentheses)";

int openingPosition = message.IndexOf('(');//Inddexof retourne la position du premier caractere trouve
int closingPosition = message.IndexOf(')');

Console.WriteLine(openingPosition);
Console.WriteLine(closingPosition);



