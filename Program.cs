/*using PaymentSystem;

List<IPayment> payments = new List<IPayment>
{
    new CardPayment(),
    new CashPayment()
};

foreach (var payment in payments) {
    payment.Pay(20);
    Console.WriteLine(payment.GetPaymentInfo());
    Console.WriteLine("---------------");
}*/

/*using PaymentSystem;

InMemoryRepository<Student> repository = new InMemoryRepository<Student>();
Student s1 = new Student(1,"Shirxan","Goyushov");
Student s2 = new Student(2, "Elchin", "Aliyev");
Student s3 = new Student(3,"Ali","Ismayilov");

repository.Add(s1);
repository.Add(s2);
repository.Add(s3);

repository.Remove(s1);

var allStudents= repository.GetAll();

foreach (var student in allStudents) {
    Console.WriteLine(student);
}*/


using PaymentSystem;

List<Product> products = new List<Product>()
            {
                new Product() { Name = "IPhone 15", Price = 2500, Category = "Electronics" },
                new Product() { Name = "Samsung TV", Price = 1800, Category = "Electronics" },
                new Product() { Name = "Bread", Price = 1.20, Category = "Food" },
                new Product() { Name = "Milk", Price = 2.50, Category = "Food" },
                new Product() { Name = "Nike Shoes", Price = 300, Category = "Clothing" }
            };

Product.ProductFilter expensiveFilter = p => p.Price > 500;
Product.ProductFilter foodFilter = p => p.Category == "Food";


List<Product> expensiveProducts = Product.FilterProducts(products, expensiveFilter);
List<Product> foodProducts = Product.FilterProducts(products, foodFilter);


Console.WriteLine("Expensive Products (>500 AZN):");
foreach (var p in expensiveProducts)
{
    Console.WriteLine(p);
}

Console.WriteLine("\nFood Products:");
foreach (var p in foodProducts)
{
    Console.WriteLine(p);
}









