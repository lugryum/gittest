Console.WriteLine("Enter membership type: \nGold, \nSilver or \nGuest");
string membertype = Console.ReadLine();
    
if (membertype == "Gold")
{
    Console.WriteLine("Welcome Gold Member!");
}
else if (membertype == "Silver")
{
    Console.WriteLine("Welcome Silver Member!");
}
else
{
    Console.WriteLine("Welcome Guest!");
}
//jh
//ff
Console.WriteLine("\nEnter membership type: \n1.Gold, \n2.Silver or \n3.Guest"); 
int membernumber = Convert.ToInt16(Console.ReadLine());
double pre_discount_price = 100;
double pricetotal;
double discount;

if (membernumber == 1)
{
    discount = 0.20;
    Console.WriteLine("Welcome Gold Member!");
    pricetotal = pre_discount_price * (1 - discount);
    Console.WriteLine("Your Price is:" + pricetotal);
}
else if (membernumber == 2)
{
    discount = 0.10;
    Console.WriteLine("Welcome Silver Member!");
    pricetotal = pre_discount_price * (1 - discount);
    Console.WriteLine("Your Price is:" + pricetotal);
}
else
{
    discount = 0;
    Console.WriteLine("Welcome Guest!");
    pricetotal = pre_discount_price * (1 - discount);
    Console.WriteLine("Your Price is: " + pricetotal);
}
//try