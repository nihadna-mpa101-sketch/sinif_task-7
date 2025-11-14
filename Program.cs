//Task1--------------------------------------------
/*CashPayment cashPayment = new CashPayment();
CardPayment cardPayment = new CardPayment();
List<IPayment> paymentList = new List<IPayment> { cashPayment, cardPayment };
paymentList.ForEach(p =>
{
    p.Pay(100);
    p.GetPaymentInfo();
});

interface IPayment
{
    public void Pay(int amount);
    public void GetPaymentInfo();

}
class CardPayment : IPayment
{
    public int pay;
    public void Pay(int amount)
    {
        pay += amount;
    }
    public void GetPaymentInfo()
    {
        Console.WriteLine($"Card Balance: {pay}");
    }
}
class CashPayment : IPayment
{
    public int pay;
    public void Pay(int amount)
    {
        pay += amount;
    }
    public void GetPaymentInfo()
    {
        Console.WriteLine($"Cash Balance: {pay} ");
    }
}
*/
//Task2--------------------------------------------
/*InMemoryRepository<Student> studentRepository = new InMemoryRepository<Student>();
Student student = new Student(1, "Akif", 19);
studentRepository.Add(student);
Student student1 = new Student(2, "Nihad", 19);
studentRepository.Add(student1);
studentRepository.GetAll();
Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
studentRepository.Remove(student1);
studentRepository.GetAll();
interface IRepository<T>
{
    void Add(T item);
    void Remove(T item);
    void GetAll();
}
class InMemoryRepository<T> : IRepository<T>
{
    private List<T> items = new List<T>();
    public void Add(T item)
    {
        items.Add(item);
    }
    public void Remove(T item)
    {
        items.Remove(item);
    }
    public void GetAll()
    {
        foreach (T item in items)
        {
            Console.WriteLine(item);
        }
    }
}
class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public Student(int id, string name, int age )
    {
        Id = id;
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Id} - {Name} ({Age})";
    }
}*/
//Task3--------------------------------------------
/*List<Product> products = new List<Product>
{
    new Product("Komputer", 1500, "Elektronika"),
    new Product("Skaf", 120, "Mebel")
};
var expensive = ProductUtils.FilterProducts(products, p => p.Price > 500);
var electronics = ProductUtils.FilterProducts(products, p => p.Category == "Elektronika");
var cheapFurniture = ProductUtils.FilterProducts(products, p => p.Category == "Mebel" && p.Price < 200);
foreach (var p in expensive)
    Console.WriteLine($"Bahali: {p.Name} - {p.Price}");
foreach (var p in electronics)
    Console.WriteLine($"Elektronika: {p.Name} - {p.Price}");
foreach (var p in cheapFurniture)
    Console.WriteLine($"Ucuz mebel: {p.Name} - {p.Price}");
public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public Product(string name, double price, string category)
        {
            Name = name;
            Price = price;
            Category = category;
        }
    }
    public delegate bool ProductFilter(Product product);
    public static class ProductUtils
    {
     public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
    {
      List<Product> result = new List<Product>();
      foreach (var product in products)
      if (filter(product))
          result.Add(product);
      return result;
    }
}*/


