using System;
using System.IO;
string filePath = "GameLibrary.txt";
Console.Write("\nСколько игр хотите добавить? ");
int numberofGames = int.Parse(Console.ReadLine());
for (int i = 1; i <= numberofGames; i++)
{
    Console.Write("\nВедите жанр игры: ");
    string genre = Console.ReadLine();
    Console.Write("\nВедите название игры: ");
    string? gameName = Console.ReadLine().Trim();

    Console.Write("\nВедите имя разрабочика: ");
    string? gameDevelo = Console.ReadLine().Trim();

    string game = $"Игра {genre}: {{Название: {gameName}, Разработчик: {gameDevelo}}}";
    File.AppendAllText(filePath, game + "\n");
}
Console.WriteLine("\nИгры добавлены в библиотеку!");

Console.WriteLine("Ваши игры:");
if (File.Exists(filePath))
{
    string content = File.ReadAllText(filePath);
    Console.WriteLine(content);
}
else
{
    Console.WriteLine("Файл не найден.");
}