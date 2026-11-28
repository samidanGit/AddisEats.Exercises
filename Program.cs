// See https://aka.ms/new-console-template for more information

using System;
using System.Globalization;

Console.WriteLine("Name: Samuel Getu");

string today = DateTime.Now.ToString(
    "dd MMMM yyyy",
    CultureInfo.InvariantCulture
);

Console.WriteLine($"Date: {today}");

Console.WriteLine("CodeOps Module 4 — .NET track");

