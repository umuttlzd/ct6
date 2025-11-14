/*1
 * using ConsoleApp46;

IPayment payment1 = new CashPayment();
IPayment payment2 = new CardPayment();
payment1.Pay(245);
payment2.Pay(120);
List<IPayment> payments = new List<IPayment>();
payments.Add(payment1);
payments.Add(payment2);
foreach (IPayment payment in payments)
{
    payment.Pay(220);
    payment.GetPaymentInfo();
}
*/

/*2
 * using System.Xml;
using ConsoleApp46;

IRepository<Student> studentRepo=new InMemoryRepository<Student>();
Student student1 = new Student {Name="Donqili"};
Student student2 = new Student {Name="Umut"};
Student student3 = new Student {Name="Esref"};

studentRepo.Add(student1);
studentRepo.Add(student2);
studentRepo.Add(student3);
Console.WriteLine(" ");

studentRepo.Removee(student1);
Console.WriteLine(" ");

Console.WriteLine("Qalan butun telebeler:");
foreach (var item in studentRepo.GetAll())
{
    Console.WriteLine(item);
}*/

/*3
 * using ConsoleApp46;

List<Product> products = new List<Product>()
        {
            new Product { Name = "Laptop", Price = 1500, Category = "Electronics" },
            new Product { Name = "Mouse", Price = 25, Category = "Electronics" },
            new Product { Name = "Chair", Price = 80, Category = "Furniture" },
            new Product { Name = "Table", Price = 200, Category = "Furniture" },
            new Product { Name = "Headphones", Price = 60, Category = "Electronics" }
        };


ProductFilter expensiveFilter = p => p.Price > 100;
ProductFilter electronicsFilter = p => p.Category == "Electronics";
ProductFilter cheapFilter = p => p.Price < 50;


var expensiveProducts = FilterHelper.FilterProducts(products, expensiveFilter);
var electronicProducts = FilterHelper.FilterProducts(products, electronicsFilter);
var cheapProducts = FilterHelper.FilterProducts(products, cheapFilter);

Console.WriteLine("Electronics:");
electronicProducts.ForEach(p => Console.WriteLine(p));
Console.WriteLine("\n");

Console.WriteLine("Expensive Products:");
expensiveProducts.ForEach(p => Console.WriteLine(p));
Console.WriteLine("\n");


Console.WriteLine("Cheap Products:");
cheapProducts.ForEach(p => Console.WriteLine(p));*/

