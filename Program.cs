// // PrintHeader();
// // PrintHeader();
// // Console.WriteLine("Основная часть программы");
// // PrintFooter();

// // void PrintHeader() {
// //     Console.WriteLine("^_^");
// //     Console.WriteLine("Лабораторная работа №13");
// //     Console.WriteLine("6_6");
// // }

// // void PrintFooter() {
// //     Console.WriteLine(">_<");
// //     Console.WriteLine("Дата отчёта: 04.04");
// //     Console.WriteLine("Конец программы");
// //     Console.WriteLine("x_x");
// // }

// // /* Step 2 */
// // Console.WriteLine();
// // void PrintStudentCard(string name, int age, string group) {
// //     Console.WriteLine($"Студент: {name}, возраст: {age}, группа: {group}");
// // }

// // PrintStudentCard("Егор", 17, "ЭСП-254");
// // PrintStudentCard("Мария", 19, "ИСП-255");

/* Step 3 */
double result = 0;

double CalculateScholarship(double baseAmount, double bonusPercent) {
    return baseAmount + baseAmount * bonusPercent / 100;
}

bool IsEligibleForBonus(double averageGrade) {
    if (averageGrade >= 4.5) {
        return true;
    }
    return false;
}

if (IsEligibleForBonus(3)) {
    result = CalculateScholarship(2000, 15);
} else {
    result = CalculateScholarship(2000, 0);
}

Console.WriteLine(result);

/* Step 4 */
// Console.WriteLine();
// double CalculateAverageGrade(int[] grades) {
//     int sum = 0;
//     foreach (int grade in grades) {
//         sum += grade;
//     }
//     return (double)sum / grades.Length;
// }

// int CountFives(int[] grades) {
//     int count = 0;
//     foreach (int grade in grades) {
//         if (grade == 5) {
//             count++;
//         }
//     }
//     return count;
// }

// int[] grades = { 3, 5, 4, 3, 4, 5 };
// double average = CalculateAverageGrade(grades);
// int count = CountFives(grades);

// Console.WriteLine(average);
// Console.WriteLine(count);

/* Step 5
class Program {
    static void Main() {
        Console.WriteLine(Add(2, 3));
        Console.WriteLine(Add(2.5, 3.2));
        Console.WriteLine(Add(2, 3, 6));
    }

    static int Add(int a, int b) {
        return a + b;
    }

    static double Add(double a, double b) {
        return a + b;
    }
    
    static int Add(int a, int b, int c) {
        return a + b + c;
    }
}
*/

/* Task B */
Console.WriteLine();
bool isEven(int number) {
    if (number % 2 == 0) {
        return true;       
    }
    return false;
}

int number = 5;
bool even = isEven(number);

if (even) {
    Console.WriteLine("Число четное");
} else {
    Console.WriteLine("Число нечетное");
}

/* Task Г */
Console.WriteLine();
int FindMax(int[] numbers) {
    int max = numbers[0];
    for (int i = 0; i < numbers.Length; i++) {
        if (max < numbers[i]) {
            max = numbers[i];        
        }
    }
    return max;
}

int[] numbers = { 3, 4, 3, 5, 7, 3 };
Console.WriteLine(FindMax(numbers));

/* 
Console.Write("Введите свою фамилию: ");
string surname = Console.ReadLine()!.Trim();

if (string.IsNullOrEmpty(surname)) {
    Console.WriteLine("Фамилия не введена. Завершение работы.");
    return;
}

Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);

var assigned = Enumerable.Range(1, 10)
    .OrderBy(_ => rnd.Next())
    .Take(2)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
*/

/* Variant 3 */
Console.WriteLine();
bool IsPositive(int number){
    if (number > 0) {
        return true;
    }
    return false;
}

Console.WriteLine(IsPositive(-6));
Console.WriteLine(IsPositive(4));
Console.WriteLine(IsPositive(0));

/* Variant 5 */
Console.WriteLine();
double CalculateBmi(double weight, double heightMeters) {
    return weight / (heightMeters * heightMeters);
}

Console.WriteLine(CalculateBmi(44.5, 1.58));
Console.WriteLine(CalculateBmi(67.8, 2.1)); 

