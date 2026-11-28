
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