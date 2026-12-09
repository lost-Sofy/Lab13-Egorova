// PrintHeader();
// PrintHeader();
// Console.WriteLine("Основная часть программы");
// PrintFooter();

// void PrintHeader() {
//     Console.WriteLine("^_^");
//     Console.WriteLine("Лабораторная работа №13");
//     Console.WriteLine("6_6");
// }

// void PrintFooter() {
//     Console.WriteLine(">_<");
//     Console.WriteLine("Дата отчёта: 04.04");
//     Console.WriteLine("Конец программы");
//     Console.WriteLine("x_x");
// }

// /* Step 2 */
// Console.WriteLine();
// void PrintStudentCard(string name, int age, string group) {
//     Console.WriteLine($"Студент: {name}, возраст: {age}, группа: {group}");
// }

// PrintStudentCard("Егор", 17, "ЭСП-254");
// PrintStudentCard("Мария", 19, "ИСП-255");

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
Console.WriteLine();
double CalculateAverageGrade(int[] grades) {
    int sum = 0;
    foreach (int grade in grades) {
        sum += grade;
    }
    return (double)sum / grades.Length;
}

int CountFives(int[] grades) {
    int count = 0;
    foreach (int grade in grades) {
        if (grade == 5) {
            count++;
        }
    }
    return count;
}

int[] grades = { 3, 5, 4, 3, 4, 5 };
double average = CalculateAverageGrade(grades);
int count = CountFives(grades);

Console.WriteLine(average);
Console.WriteLine(count);

