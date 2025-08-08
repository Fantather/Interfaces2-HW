// Створіть клас MyClass, в якому створіть автовластивість типу int
// Створіть клас MyCollection<T>, який реалізує основний функціонал колекції елементів
// При створенні MyCollection <T> використовуйте успадкування та реалізацію IEnumerable<T>, IEnumerator<T>
// У методі Main наповніть екземпляр колекції елементами MyClass, виконувати двічі обхід цієї колекції з виведенням на екран значень автовластивості елементів колекції

//1.IClonable
//2 IComparable
//3 IComparer
//4 GetEnumerator via yield
//Class Product (назву, дату, ціну)
//Створюєте вашу колекцію продуктів: стестуєте foreach, клонування, різні сортировки за назвою, датою, ціною


using Interfaces2;
using Interfaces2.Task_2;

MyCollection<MyClass> collection1 = new MyCollection<MyClass> { new MyClass(1), new MyClass(2), new MyClass(3) };
MyCollection<Product> ProductCollection = new MyCollection<Product>
{
    new Product("Apple", new DateTime(2025, 8, 5), 5.30m),
    new Product("Bread", new DateTime(2025, 8, 6), 25.50m),
    new Product("Conservation", new DateTime(2024, 5, 25), 60.00m)
};


Console.WriteLine("Task 1");
Console.WriteLine("MyClass Collection:");
foreach (var item in collection1)
{
    Console.Write($"{item} ");
}
Console.WriteLine();
foreach (var item in collection1)
{
    Console.Write($"{item} ");
}


Console.WriteLine("\nTask 2");
Console.WriteLine("Product Collection:");
foreach (var item in ProductCollection)
{
    Console.WriteLine(item);
}

Console.WriteLine("\nCompare Apple and Bread by Price:");
Console.WriteLine(ProductCollection[0].CompareTo(ProductCollection[1]) == 1 ? "An apple is more expensive" : "Bread is more expensive");

Console.WriteLine("\nSorted by Price:");
ProductCollection.Sort(new ProductPriceComparer());
foreach (var item in ProductCollection)
{
    Console.WriteLine(item);
}

Console.WriteLine("\nSorted by Date:");
ProductCollection.Sort(new ProductDateComparer());
foreach (var item in ProductCollection)
{
    Console.WriteLine(item);
}

Console.WriteLine("\nSorted by Name:");
ProductCollection.Sort(new ProductNameComparer());
foreach (var item in ProductCollection)
{
    Console.WriteLine(item);
}