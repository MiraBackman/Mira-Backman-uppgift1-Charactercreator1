//For assignment 1 character creator. Ursäkta att den är lite sen.

//Namn
Console.WriteLine("Välkommen. Vi börjar med din karaktär. Vad heter du?");
string Myname= Console.ReadLine();

//Klass
Console.WriteLine("Vilken klass vill du börja med?");
string Myclass= Console.ReadLine();

//Startvapen
Console.WriteLine("Vilken typ av startvapen vill du börja med?");
string Myweapon= Console.ReadLine();

//Hälsodrycker
//Har du råd? (Dessa {} är så svåra)
int Antalpotions=0;
int myguld=50;
int Potionspris=10;

bool Köpgodkänt=false;
while (Köpgodkänt==false)
{
Console.WriteLine("Låt oss starta ditt äventyr med några hälsodrycker. Du har 50 guld.\nEn hälsodryck kostar 10 guld.\nHur många vill du ha?");
Antalpotions=int.Parse(Console.ReadLine());
int Totalkostnad=Antalpotions*Potionspris;
if(Antalpotions>=0&&Antalpotions<=5&&Totalkostnad<=myguld)
{
Köpgodkänt=true;
myguld=myguld-Totalkostnad;
Console.WriteLine("Köpet är klart.");
Console.WriteLine("Du har "+myguld+" guld kvar. Välkommen åter.");
}
else
{
Console.WriteLine("ERROR!");
}
}
//Slutlig karaktär
Console.WriteLine("Du är nu redo att starta äventyret.");
Console.WriteLine("Namn:" + Myname);
Console.WriteLine("Klass:" + Myclass);
Console.WriteLine("Vapen:" + Myweapon);
Console.WriteLine("Antal Hälsodrycker:" + Antalpotions);
Console.WriteLine("To be continued  ...");
