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
// string[] students = { "Аня", "Ярослав", "Вика" };
// int studentCount = 0;
// foreach (string student in students)
// {
//     Console.WriteLine(student);
//     studentCount++;
// }
// Console.WriteLine($"Всего учеников: {studentCount}");

// Шаг 4
// int[] points = { 10, 20, 15 };

// Через foreach изменить элемент нельзя:
// foreach (int point in points)
// {
//     point += 5;
// }

// Исправление через for
// for (int i = 0; i < points.Length; i++)
// {
//     points[i] += 5;
// }
// foreach (int point in points)
// {
//     Console.WriteLine(point);
// }

// Шаг 5
// string[] names = { "Аня", "Борис", "Вика" };
// int position = 1;
// foreach (string name in names)
// {
//     Console.WriteLine($"{position}. {name}");
//     position++;
// }

// Самостоятельная задача А
// int[] numbers = { 1, 2, 3, 4, 5 };
// int total = 0;
// foreach (int number in numbers)
// {
//     Console.WriteLine(number);
//     total += number;
// }
// Console.WriteLine($"Сумма: {total}");

// Самостоятельная задача Б
// string[] days = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };
// foreach (string day in days)
// {
//     Console.WriteLine(day + "!");
// }

// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname))
// {
//     Console.WriteLine("Фамилия не введена. Завершение работы.");
//     return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
//     .OrderBy(_ => rnd.Next())
//     .Take(2)
//     .OrderBy(x => x)
//     .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

// Вариант 1
// int[] temperatures = { 10, 12, 14, 16, 18, 20, 22 };
// int temperatureSum = 0;
// foreach (int temperature in temperatures)
// {
//     temperatureSum += temperature;
// }
// double averageTemperature = (double)temperatureSum / temperatures.Length;
// Console.WriteLine($"Средняя температура: {averageTemperature}");

// Вариант 4
// int[] prices = { 200, 550, 750, 500, 1000 };
// int totalPrice = 0;
// int expensiveCount = 0;
// foreach (int price in prices)
// {
//     totalPrice += price;
//     if (price > 500)
//     {
//         expensiveCount++;
//     }
// }
// Console.WriteLine($"Общая стоимость: {totalPrice} руб.");
// Console.WriteLine($"Товаров дороже 500 рублей: {expensiveCount}");