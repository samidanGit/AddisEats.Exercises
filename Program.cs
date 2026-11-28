
using System;

// Exercise 2

Console.WriteLine("Name: Samuel Getu");

DateTime date = DateTime.Now;
Console.WriteLine(date);

Console.WriteLine("CodeOps Module 4 — .NET track");

// Exercise 3: Primitive Data Types

int orderNumber = 105;
long customerPhone = 251911234567;
decimal foodPrice = 450.50m;
bool isAvailable = true;
string foodName = "Doro Wot";
double foodRating = 4.8;
char foodCategory = 'A';
DateTime orderDate = DateTime.Now;

Console.WriteLine($"int: {orderNumber}");
Console.WriteLine($"long: {customerPhone}");
Console.WriteLine($"decimal: {foodPrice}");
Console.WriteLine($"bool: {isAvailable}");
Console.WriteLine($"string: {foodName}");
Console.WriteLine($"double: {foodRating}");
Console.WriteLine($"char: {foodCategory}");
Console.WriteLine($"DateTime: {orderDate}");
// Exercise 4: Receipt Formatting

decimal subtotal = 1480.5m;
decimal deliveryFee = 60m;
decimal total = subtotal + deliveryFee;

Console.WriteLine("----- RECEIPT -----");
Console.WriteLine($"Subtotal:     {subtotal,10:N2}");
Console.WriteLine($"Delivery Fee: {deliveryFee,10:N2}");
Console.WriteLine($"Total:        {total,10:N2}");
// Exercise 5: Integer Division

int firstResult = 7 / 2;
Console.WriteLine($"Integer division: {firstResult}");

decimal secondResult = (decimal)7 / 2;
Console.WriteLine($"Decimal division: {secondResult}");

// I would use decimal because delivery fee splitting needs accurate fractional amounts.
// Exercise 6: Value Types vs Reference Types

// Value types: assigning an int creates an independent copy.
int originalNumber = 10;
int copiedNumber = originalNumber;

copiedNumber = 20;

Console.WriteLine($"Original number: {originalNumber}");
Console.WriteLine($"Copied number: {copiedNumber}");

// Reference types: assigning a List copies the reference, not the list.
List<string> originalFoods = new List<string> { "Pizza", "Burger" };
List<string> copiedFoods = originalFoods;

copiedFoods.Add("Doro Wot");

Console.WriteLine($"Original foods: {string.Join(", ", originalFoods)}");
Console.WriteLine($"Copied foods: {string.Join(", ", copiedFoods)}");
// Exercise 7: Null Safety

string? customerNote = null;

// 1. Explicit null check
if (customerNote != null)
{
    Console.WriteLine($"Length (if): {customerNote.Length}");
}
else
{
    Console.WriteLine("Length (if): 0");
}

// 2. Null-coalescing operator (??)
string safeNote = customerNote ?? "";
Console.WriteLine($"Length (??): {safeNote.Length}");

// 3. Null-conditional operator (?.)
int? noteLength = customerNote?.Length;
Console.WriteLine($"Length (?.): {noteLength}");
// Exercise 8: Safe Parsing with TryParse

Console.Write("Enter ETB amount: ");

string? input = Console.ReadLine();

if (!decimal.TryParse(input, out decimal amount))
{
    Console.WriteLine("Invalid amount. Please enter a number.");
}
else if (amount <= 0)
{
    Console.WriteLine("Amount must be greater than zero.");
}
else
{
    Console.WriteLine($"Amount: {amount:N2} ETB");
}