//Лабораторная работа №10
//Словари и множества
//Вариант 2
//Задача №1
int[] list1 = { 1, 2, 3, 4 , 9, 14 };
int[] list2 = { 3, 4, 5, 6, 7, 10};
int count = list1.Intersect(list2).Count();
Console.WriteLine($"Числа содержащиеся одновременно в первом и во втором списках: {count}");
//Задача №2
Console.Write("Введите количество пар синонимов: ");
int n = int.Parse(Console.ReadLine()!);
var synonyms = new Dictionary<string, string>();
for (int i = 0; i < n; i++)
{
    var para = Console.ReadLine()!.Split();
    synonyms[para[0]] = para[1];
    synonyms[para[1]] = para[0]; 
}
Console.Write("Введите слово, для которого нужен синоним: ");
string word = Console.ReadLine()!;
if (synonyms.ContainsKey(word))
    Console.WriteLine($"Синоним: {synonyms[word]}");
else
    Console.WriteLine("Слово не найдено.");