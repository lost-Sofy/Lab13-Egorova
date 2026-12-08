PrintHeader();
PrintHeader();
Console.WriteLine("Основная часть программы");
PrintFooter();

void PrintHeader() {
    Console.WriteLine("^_^");
    Console.WriteLine("Лабораторная работа №13");
    Console.WriteLine("6_6");
}

void PrintFooter() {
    Console.WriteLine(">_<");
    Console.WriteLine("Дата отчёта: 04.04");
    Console.WriteLine("Конец программы");
    Console.WriteLine("x_x");
}

/* Step 2 */
Console.WriteLine();
void PrintStudentCard(string name, int age, string group) {
    Console.WriteLine($"Студент: {name}, возраст: {age}, группа: {group}");
}

PrintStudentCard("Егор", 17, "ЭСП-254");
PrintStudentCard("Мария", 19, "ИСП-255");

