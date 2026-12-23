// Шаг 1
// string subject = "Программирование";
// foreach (char letter in subject)
// {
//     Console.WriteLine(letter);
// }
// Console.WriteLine($"Количество букв: {subject.Length}");

// Шаг 2
// int[] grades = { 4, 5, 3, 5, 4 };
// int sum = 0;
// foreach (int grade in grades)
// {
//     Console.WriteLine(grade);
//     sum += grade;
// }
// double average = (double)sum / grades.Length;
// Console.WriteLine($"Средний балл: {average}");

// Шаг 3
string[] students = { "Аня", "Ярослав", "Вика" };
int studentCount = 0;
foreach (string student in students)
{
    Console.WriteLine(student);
    studentCount++;
}
Console.WriteLine($"Всего учеников: {studentCount}");

// Шаг 4
int[] points = { 10, 20, 15 };

// Через foreach изменить элемент нельзя:
// foreach (int point in points)
// {
//     point += 5;
// }

// Исправление через for
for (int i = 0; i < points.Length; i++)
{
    points[i] += 5;
}
foreach (int point in points)
{
    Console.WriteLine(point);
}