/*
// Задание 1 В вашем main классе должны присутствовать 2 int числа(a, b). Необходимо вывести True, если a>b. False, если a < b//

int a = 5;
int b = 6;

Console.WriteLine(a < b); // 5 < 6

//Задание 2 Программа при запуске должна генерировать целое число, после этого на вход необходимо принять значения двух переменных (a и b)Если a или b меньше сгенерированного числа, вывести False. Если оба значения больше, то вывести true.//
Random random = new Random();

int randomNumber = random.Next(1, 101);
Console.WriteLine($"generated number : {randomNumber}");

Console.WriteLine("enter the number");
int random1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter the new number");
int random2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("result");

Console.WriteLine((random1 > randomNumber) & (random2 > randomNumber));

// Задание 3 Введите числа x и y. Если сумма x и y равна 98, выведите сообщение, что все true. Если сумма x и y не равна 98, выведите сообщение false//

Console.WriteLine("Enter x");
int x = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter y");
int y = Convert.ToInt32(Console.ReadLine());

if (x + y == 98)
{
    Console.WriteLine("true");
}
else
{
    Console.WriteLine("false");
}

//Задание 4 Введите числа x и y и z. Если x + y равняется z, выведите об этом сообщение//

Console.WriteLine("Enter x");
x = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter y");
y = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter z");
int z = Convert.ToInt32(Console.ReadLine());

if (x + y == z)
{
    Console.WriteLine("True, x+y=z");
}
else
{
    Console.WriteLine("False, x+y != z");
}

// Задание 5 Введите строку. Если длина строки больше 13 символов, выведите об этом сообщение.//

Console.WriteLine("Enter any line");
string line = Console.ReadLine();

if (line.Length > 13)
{
    Console.WriteLine("your line has more than 13 characters");
}

else
{
    Console.WriteLine("your line has less than 13 characters");
}

//ДОДЕЛАЛА ЗАМЕНУ! Заменить в строке все вхождения 'child' на 'children'. Удалить из текста все символы, являющиеся цифрами.//

Console.WriteLine("Enter the text");
string text = Console.ReadLine();

text = text.Replace("child", "children");

string text1 = "";

for (int i = 0; i < text.Length; i++)
{
    char delet = text[i];
    if (delet < '0' || delet > '9')
    {
        text1 += delet;
    }
}
Console.WriteLine(text1);

/*
// Используя метод вывода значения в консоль, выполните конкатенацию слов и выведите на экран следующую фразу:Welcome to the godel team.
//Каждое слово должно бытьзаписано отдельно и взято в кавычки, например "Welcome". Не забывайте о пробелах после каждого слова

string s1 = ("Welcome");
string s2 = ("to");
string s3 = ("the");
string s4 = ("godel");
string s5 = ("time");

string s6 = s1 + " " + s2 + " " + s3 + " " + s4 + " " + s5;

Console.WriteLine(s6);


//Godelteamwithsomeofexcersicesabcwanttomakeitbetter.
//Необходимо найти в данной строке "abc", записав всё что до этих символов в первую переменную, а также всё, что после них во вторую. 
//Результат вывести в консоль. 

string text1 = "Godelteamwithsomeofexcersicesabcwanttomakeitbetter";

string[] search = text1.Split(new string[] {"abc"}, StringSplitOptions.None);

string firstPart = search[0];

string secondPart = search[1]; 

Console.WriteLine("first part: " + firstPart);
Console.WriteLine("second part: " + secondPart);


// Плохой день.
//Необходимо с помощью метода substring удалить слово "плохой".
//После чего необходимо используя команду insert создать строку со значением:
//Хороший день!!!!!!!!!.
//Заменить последний "!" на "?"



string day = "Плохой день";

Console.WriteLine(day);

day = day.Substring(6);

Console.WriteLine(day);

string insert1 = "Хороший";
string insert2 = "!!!!!!!!!";

day = day.Insert(0, insert1);
day = day.Insert(12, insert2);

Console.WriteLine(day);

day = day.Remove(20);
day = day.Insert(20, "?");

Console.WriteLine(day);


// Задание 1.1 Напишите консольную программу, пользователь вводит с клавиатуры число. Программа проверяет и выводит на консоль результат ""Число четное"" либо ""Число нечетное"", либо ""Введено некорректное значение"".

Console.WriteLine("enter the number x");
int x = Convert.ToInt32(Console.ReadLine());

if (x % 2 == 0)
{
    Console.WriteLine("even number");
}
else if (x % 2 == 1)
{
    Console.WriteLine("odd number");
}
else
{
    Console.WriteLine("incorrect value");
}


// Задание 1.2 Пользователь вводит номер месяца (от 1 до 12). Вывести на консоль время года.// Сократить с 12 до 4

Console.WriteLine("Enter the month number from 1 to 12");
int numberMonth = Convert.ToInt32(Console.ReadLine());

if ((numberMonth == 12) & (numberMonth <= 2))
{
    Console.WriteLine("winter");
}
else if ((numberMonth >= 3) & (numberMonth <= 5))
{
    Console.WriteLine("spring ");
}
else if ((numberMonth >= 6) & (numberMonth <= 8))
{
    Console.WriteLine("summer");
}
else if ((numberMonth >= 9) & (numberMonth <= 11))
{
    Console.WriteLine("autumn ");
}
else 
{
    Console.WriteLine("not found");
}


// Задание 1.3 Напишите консольную программу, пользователь вводит с клавиатуры поочередно три числа a, b, c. Проверить: выполняется ли неравенство a < b < c; выполняется ли неравенство b > a > c.//

Console.WriteLine("enter the number а1");
int a1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter the number b1");
int b1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter the number c1");
int c1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine(a1 < b1 && b1 < c1);
Console.WriteLine(b1 > a1 && a1 > c1);


//Задание 1.4  Пользователь вводит с клавиатуры любую строку (предложение). Проверить и вывести на консоль результат, содержит ли строка подстроку ""тест"".//

Console.WriteLine("Enter any string consisting of a sentence");
string name = Console.ReadLine();

if (name.Contains("test"))
{
    Console.WriteLine("the string contains the substring 'test'"); 
}
else
    {
    Console.WriteLine("the string does not contain the substring 'test'");
}
   
*/

// ДОДЕЛАЛА Задание 1.5 Пользователь вводит с консоли строку, которая может принимать 2 значения: 'ru' либо 'en'. Если она имеет значение 'ru', то вывести на консоль слово ""Брест"", а если имеет значение 'en' – то ""Brest"".  Решите задачу через if, через switch-case (должно быть 2 решения). Обработайте ситуацию, когда введенное значение не равно 'ru' либо 'en'. //
/*
Console.WriteLine("Enter the language in which you want to see the city name (en or ru)");
string language = Console.ReadLine();


if (language == "en")
{
    Console.WriteLine("Brest");
}
else if (language == "ru")
{
    Console.WriteLine("Брест");
}
else
{
    Console.WriteLine("there is no such language in the selection");
}


switch (language)
{
    case "en":
        Console.WriteLine("Brest");
        break;

    case "ru":
        Console.WriteLine("Брест");
        break;
}

// Задание 1.6 Используя тернарную операцию проверить, делится ли введенное с клавиатуры число на 8 без остатка.//

Console.WriteLine("Enter any number and I'll check if it's a multiple of 8.");
int number = Convert.ToInt32(Console.ReadLine());

string result = (number % 8 == 0) ? "shares" : "no shares";
    Console.WriteLine($"{result}");

 
//Задание 2

//ПЕРЕДЕЛАЛА Определить число, полученное выписыванием в обратном порядке цифр четырехзначного натурального числа n.

Console.WriteLine("enter a four-digit number");
int number = Convert.ToInt32(Console.ReadLine());

int reserv = 0;
int temp = number;

while (temp > 0)
{
    int digit = temp % 10;
    reserv = reserv * 10 + digit;
    temp = temp / 10;
}
Console.WriteLine(reserv);


//Дано четырехзначное натуральное n. Верно ли, что это число содержит
//ровно две цифры 7?

Console.WriteLine("enter a four-digit number");
int number = Convert.ToInt32(Console.ReadLine());

int  seven = 0;

for (int i = 0; i < 4; i++)
{
    if (number % 10 == 7)
    seven++;

    number /= 10;
}
    Console.WriteLine(seven == 2 ? "Yes, two sevens" : "No, there are no two sevens");

//ПЕРЕДЕЛАЛА Дано четырехзначное натуральное n. Верно ли, что сумма первых двух
//цифр равна сумме двух оставшихся цифр числа?



Console.WriteLine("enter a four-digit number");
 int number = Convert.ToInt32(Console.ReadLine());

    int n1 = (number / 1000) % 10;
    int n2 = (number / 100) % 10;
    int n3 = (number / 10) % 10;
    int n4 = number % 10;

        if (n1 + n2 == n3 + n4)
    { 
            Console.WriteLine("Yes, the sum of the first two and the last two is equal to");
    }

        else
    {
        Console.WriteLine("No, the sum is not equal");
    }


//!!!!!!!!!!!!!!!!!!!!1 Определить, есть ли среди первых пяти цифр дробной части заданного положительного вещественного числа, цифра 0.

Console.WriteLine("Enter a positive real number");
double number = Convert.ToDouble(Console.ReadLine());

double drobn = number - (int)number;

bool zero = false;

for (int i = 0; i <= 4; i++)
{
    drobn = drobn * 10;

    int digit = (int)drobn;

    if (digit == 0)

    {
        zero = true;
        break;
    }

    drobn = drobn - digit;
}

Console.WriteLine(zero ? "In number 0" : "In number no 0");


// Определить, есть ли среди первых четырех цифр дробной части заданного положительного вещественного числа, цифра 9.
drobn = number - (int)number;
bool nine = false;

for (int j = 0; j < 4; j++)
{
    drobn = drobn * 10;

    int digit = (int)drobn;

    if (digit == 9)
    {
        nine = true;
        break;
    }
    drobn = drobn - digit;
}
Console.WriteLine(zero ? "In number 9" : "In number no 9");


// Определить, равна ли первая цифра дробной части заданного положительного вещественного числа четвертой цифре. 
drobn = number - (int)number;
int number1 = (int) (drobn * 10);
drobn = drobn - number1;

drobn = number - (int)number;
int number4 = (int)(drobn * 10000)%10;
drobn = drobn - number4;

if (number1 == number4)
{
    Console.WriteLine($"Yes, number 1 {number1} = number 4 {number4} after ,");
}
else
{
    Console.WriteLine($"No, number 1 {number1} != number 4 {number4} after ,");
}

// Задание год с порядковым номером y является високосным

Console.WriteLine("Enter the year:");
int year = Convert.ToInt32(Console.ReadLine());
bool visYEar = (year % 4 == 0);
if (visYEar)
{
   Console.WriteLine("Yes, the introduced year is a leap year!");
}
else
{
   Console.WriteLine("Sorry, but no...");
}



// целые числа x, y, z равны между собо
Console.WriteLine("Enter the integer numbers x, y i z");
Console.Write("x = ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("y = ");
int y = Convert.ToInt32(Console.ReadLine());
Console.Write("z = ");
int z = Convert.ToInt32(Console.ReadLine());

if (x == y && y == z)
{
    Console.WriteLine("The condition is met, the numbers are equal");
}
else
{
    Console.WriteLine("Everything is crap, redo it");
}


//И ИЛИ РАВНО ПЕРЕСМОТРЕТЬ только одно из целых чисел x, y, z положительно


Console.WriteLine("Enter the integer numbers x, y i z");
Console.Write("x = ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("y = ");
int y = Convert.ToInt32(Console.ReadLine());
Console.Write("z = ");
int z = Convert.ToInt32(Console.ReadLine());

if ((x > 0 && y <= 0 && z <= 0) || (x <= 0 && y <= 0 && z > 0) || (x <= 0 && y > 0 && z <= 0))
{
    Console.WriteLine("Yes, only one number is positive.");
}

else
{ 
    Console.WriteLine("No, the condition is not met."); 
}




//!!!!!

// 1.Даны действительные числа x, y, z. Поменять значения переменных так, чтобы x < y < z;


// IF ELSE 
Console.WriteLine("Enter x: ");
double x = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter y: ");
double y = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter z: ");
double z = Convert.ToDouble(Console.ReadLine());

double t;

if (x > y)
{
    t = x;
    x = y;
    y = t;
}
else if (x > z)
{
    t = x;
    x = z;
    z = t;
}
else if (y > z)
{
    t = y;
    y = z;
    z = t;
}
else
{
}

    Console.WriteLine($"{x} < {y} < {z}");



// Ternarne

Console.WriteLine("Enter x: ");
double x = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter y: ");
double y = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter z: ");
double z = Convert.ToDouble(Console.ReadLine());

(x, y) = (x > y) ? (y, x) : (x, y);
(x, z) = (x > z) ? (z, x) : (x, z);
(y, z) = (y > z) ? (z, y) : (y, z);

Console.WriteLine($"{x} < {y} < {z}");

//Даны вещественные x1, x2, x3, x4. Поменять значения переменных так, чтобы x1 < x3 < x2 < x4 .

// IF ELSE 


Console.WriteLine("Enter x1: ");
double x1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x2: ");
double x2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x3: ");
double x3 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x4: ");
double x4 = Convert.ToDouble(Console.ReadLine());

string result = "x1 < x3 < x2 < x4";

double t;

if (x1 > x3)
{
    t = x1;
    x1 = x3;
    x3 = x1;

}
 if (x1 > x2)
{
    t = x1;
    x1 = x2;
    x2 = t;
}
 if (x1 > x4)
{
    t = x1;
    x1 = x4;
    x4 = t;
}
if (x3 > x2)
{
    t = x3;
    x3 = x2;
    x2 = t;
}
if (x3 > x4)
{
    t = x3;
    x3 = x4;
    x4 = t;
}
if (x2 > x4)
{
    t = x2;
    x2 = x4;
    x4 = t;
}
    Console.WriteLine($"{x1} < {x3} < {x2} < {x4}");


// Ternarne
Console.WriteLine("Enter x1: ");
double x1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x2: ");
double x2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x3: ");
double x3 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x4: ");
double x4 = Convert.ToDouble(Console.ReadLine());

(x1, x3) = (x1 > x3) ? (x3, x1) : (x1, x3);
(x1, x2) = (x1 > x2) ? (x2, x1) : (x1, x2);
(x1, x4) = (x1 > x4) ? (x4, x1) : (x1,x4);
(x3, x2) = (x3 > x2) ? (x2, x3) : (x3, x2);
(x3, x4) = (x3 > x4) ? (x4, x3) : (x3,x4);
(x2, x4) = (x2 > x4) ? (x4, x2) : (x2, x4);

Console.WriteLine($"{x1} < {x3} < {x2} < {x4}");





// ЦИКЛЫ

//Выведите столбец чисел от 1 до 50.

int i = 1;
while (i <= 50)
{
    Console.WriteLine(i);
    i++;
}

for (int i = 1; i <= 50; i++)
    Console.WriteLine(i);


// Напишите программу, которая считает сумму первых 10 натуральных чисел.


int sum1 = 0;
int i = 1;
while (i <= 10)
{
    sum1 += i;
    i++;
}
Console.WriteLine(sum1);


int sum2 = 0;
for (int a = 1; a <= 10; a ++)
{ 
sum2 += a; 
}
Console.WriteLine(sum2);


//Дано число n=1000. Делите его на 2 столько раз, пока результат деления не станет меньше 50. 
//Какое число получится? Посчитайте количество итераций, необходимых для этого (итерация - это проход цикла).

int n = 1000;
int delen = 0;
while (n > 50)
{
    n = n / 2;
    delen++;
}
    Console.WriteLine($"After dividing by 2 we get the number {n}");
    Console.WriteLine($"Number of divisions (iterations) {delen}"); 


int delen1 = 0;
for (int n1 = 1000; n1 >= 50; delen1++)
{
    n1 = n1 / 2;
    Console.WriteLine($"After dividing by 2 we get the number {n1}");
}
Console.WriteLine($"Number of divisions (iterations) {delen1}");


//Пользователь вводит число. Выведите n строк, добавляя следующее натуральное число на каждой строке. Пример 

// While

Console.WriteLine("Enter the number of lines: ");
int number = Convert.ToInt32(Console.ReadLine());
string s = "";
int i = 1;
while (i <= number)
{
    s = s + i;
    Console.WriteLine(s);
    i++;
}


// FOR
/*
Console.WriteLine("Enter the number of lines: ");
int number = Convert.ToInt32(Console.ReadLine());
string s = "";
for (int i = 1; i <= number; i++)
{
    s = s + i;
    Console.WriteLine(s);
}



// Написать консольный калькулятоr


while (true)
{
    Console.WriteLine("choose what you need to do with two numbers: ");
    Console.WriteLine(" 1. Add two numbers");
    Console.WriteLine(" 2. Subtract two numbers");
    Console.WriteLine(" 3. Multiply two numbers");
    Console.WriteLine(" 4. Divide two numbers");
    Console.WriteLine(" 5. Exit the program");

    int operation = Convert.ToInt32(Console.ReadLine());

    if (operation == 5)
    {
        Console.WriteLine("you have logged out of the program");
        break;
    }

    Console.WriteLine("enter the first number");
    double x1 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("enter the second number");
    double x2 = Convert.ToInt32(Console.ReadLine());
  
    Console.WriteLine("result:");
    if (operation == 1)
    {
        Console.WriteLine(x1 + x2);
    }

    else if (operation == 2)
    {
        Console.WriteLine(x2 - x1);
    }

    else if (operation == 3)
    {
        Console.WriteLine(x1 * x2);
    }

    else if (operation == 4)
    {
        Console.WriteLine(x1 / x2);
       if (x2 == 0)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
            break;
        }

    }
    else
    {
        Console.WriteLine("Please select a valid operation");
    }
}



// Написать игру "Угадай число".


/*
    Random random = new Random();
    int randomNumber = random.Next(0, 100);
int trying = 0;
while (trying < 2)
{
    Console.WriteLine("Enter any number from 0 to 100 and I'll tell you if you guessed it.");
    int number = Convert.ToInt32(Console.ReadLine());

    if (number < randomNumber)
    {
        Console.WriteLine("your number is less than the guessed one");
    }
    else if (number > randomNumber)
    {
        Console.WriteLine("your number is higher than the guessed one");
    }
    else if (number == randomNumber)
    {
        Console.WriteLine("yes they are equal");
        Console.WriteLine(randomNumber);
        break;
    }
    trying++;
}
Console.WriteLine(trying < 2 ? $"Random numbere {randomNumber}" : "You didn't guess, the attempts are over");


// Массивы

//Дан массив целых чисел.
//1.Вывести все чётные числа массива в одну строку через пробел.

/*
int[] numbers = {1, 3, 5, 7, 9};

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 2 == 0)
        Console.Write(numbers[i] + " ");
}
Console.WriteLine();
// 2. Посчитать среднее арифметическое всех чётных элементов.

int sum = 0;
int quantity = 0;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 2 == 0)
    {
        sum = sum + numbers[i];
        quantity = quantity + 1;
    }
}
// Если чётных нет — вывести сообщение "Нет чётных чисел".
if (quantity > 0)
{
    double quantifyDetla = (double) sum / quantity;
    Console.WriteLine("arithmetic mean: " + quantifyDetla);
}
else
{ 
    Console.WriteLine("there are no even numbers");
}

/*


// Дан массив строк (например, имена, слова и т.п.).

string[] words = { "home", "house", "dog", "funny", "wowwowwow", "mamamamam"};

//1.Найти строку с максимальной длиной.
//2. Если таких несколько — взять первую, которая встретилась.
//3. Вывести:• саму строку • её длину
string longeWords = words[0];

for (int i = 1; i < words.Length; i++)
{ 
    if (words[i].Length > longeWords.Length)
    {
        longeWords = words[i];
    }
}

Console.WriteLine("Max longe string: " + longeWords);

Console.WriteLine(" Lenght max string: " + longeWords.Length);

/*

//Дан массив целых чисел и число N (можно считать, что N >= 0).
//1.Сдвинуть элементы массива вправо на N позиций.
// 2. Элементы, “выталкиваемые” за пределы массива, должны переходить в начало.
// 3. Вывести новый массив


int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

int N = Convert.ToInt32(Console.ReadLine());

int[] result = new int[numbers.Length];

for (int i = 0; i < numbers.Length; i++)
{
    int element = i + N;

    if (element >= numbers.Length)
    {
        element = element - numbers.Length;
    }

    result[element] = numbers[i];
}

Console.Write("Result: ");
for (int i = 0; i < result.Length; i++)
{
    Console.Write(result[i]);
}


//Дан массив строк и одна отдельная строка pattern.
// 1.Найти все элементы массива, которые содержат pattern как подстроку.
// 2. Вывести их индексы и сами строки.
// 3. Если ни одна строка не содержит pattern — вывести "Совпадений не найдено".


string[] word = { "design", "weavy", "piece", "pattern", "kkpatternpp" };
string pattern = "pattern";
bool pat = false;
for (int i = 0; i < word.Length; i++)
{
    if (word[i].Contains(pattern))
    {
        Console.WriteLine($"String number {i}: {word[i]}");
        pat = true;
    }
}
if (pat = false)
    {
        Console.WriteLine("In array no pattern");
    }
/*

//Дан массив целых чисел.
// • остаются только первые вхождения каждого числа,
// • все последующие дубликаты удаляются,
// • порядок сохраняется

int[] numbers = { 9, 2, 2, 3, 3, 4, 5, 5, 8, 9 };
int[] massive2 = { };

var result = numbers.Union(massive2);
foreach (int i in result)
    Console.Write(i + " ");



//Дан массив строк. ["cat", "hello"] → ["tac", "olleh"]
// • каждую строку развернуть 
// • вывести новый массив.

string[] word = { "cat", "hello" };
string[] newWord = new string [word.Length];

for (int i = 0; i < word.Length; i++)
{
    char[] Word = word[i].ToCharArray();
    Array.Reverse(Word);
   newWord[i] = new string (Word);
}
Console.WriteLine("[" + string.Join(", ", newWord) + "]");





//Проверка, является ли массив палиндромом
//Массив считается палиндромом, если читается одинаково слева направо и справа налево.

// АНДРЕЙ КАК МНЕ ВЫВЕСТИ НЕ ТРИ РАЗА ВЕРНОЕ


int[] massiv = { 1, 2, 3, 4, 5, 6, 7, 8 };
int[] massiv1 = { 1, 2, 3, 4, 5, 4, 3, 2, 1 };
bool palind = true;

for (int i = 0; i < massiv.Length/2; i++)
{
    if (massiv[i] != massiv[massiv.Length - i -1])
    {
        palind = false;
        break;
    }
}
Console.WriteLine(palind ? "is a palindrome" : "is not a palindrome");

palind = true;
for (int i = 0; i < massiv1.Length / 2; i++)
{
    if (massiv1[i] != massiv1[massiv1.Length - i - 1])
    {
        palind = false;
        break;
    }
}
Console.WriteLine(palind ? "is a palindrome" : "is not a palindrome");


//Дан массив чисел ДЛЯ ЛЮБЫХ ЧИСЕЛ!!!
//Нужно вывести на экран сколько раз определенное число встречается в этот массиве 
//Пример [1,1,2,3,3,3]
//1 → 2 раза
//2 → 1 раз
//3 → 3 разаДан массив чисел 

int[] numbers = [1, 1, 2, 3, 3, 3];
Array.Sort(numbers);

int current = numbers [0];
int count = 1;


for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] == current)
        {
            count++;
        }

        else 
        {
        Console.WriteLine($"{current} - {count} раз");
        current = numbers [i];
        count = 1;
        }
    }
Console.WriteLine($"{current} - {count} раз");

// Объединение двух массивов без дубликатов

int[] massiv1 = { 1, 2, 3, 3, 4, 4 };
int[] massive2 = {3, 3, 4, 5, 5 };

var result = massiv1.Union(massive2);
foreach (int i in result)
    Console.Write(i + " ");

//Проверить, что в массиве нет двух соседних одинаковых чисел
//Если есть две одинаковые подряд — вывести их индекс.
//[1, 2, 2, 3] → “Повтор на позиции: 2”

int[] massiv = { 1, 1, 2, 3, 3, 4, 4, 5 };
for (int i = 1; i < massiv.Length; i++)
    if (massiv[i] == massiv[i - 1])
    {
        Console.WriteLine($"Повтор на позиции: {massiv[i]}");
    }
*/



// Тема 1: Методы (параметры, return, params, optional)


//Задание 1
//Напиши метод PrintUserInfo, который принимает:
// • имя(string)
// • возраст(int)
// • город(string, необязательный параметр, по умолчанию "Unknown")

//Метод должен выводить строку:
//Name: Alex, Age: 25, City: London
/*
void PrintUserInfo(string name, int age = 1, string city = "Unknown")
{
    Console.WriteLine($"Name: {name},  Age: {age},  City = {city}");
}

PrintUserInfo("Alex", 25, "London");
*/

//Задание 2
//Напиши метод GetRectangleArea, который принимает ширину и высоту (double) и возвращает площадь прямоугольника.
//Используй возвращаемое значение в Main и выведи его в консоль.
/*
class Program
{
    static void Main(string[] args)
    {
        double width = 5.5;
        double height = 6.7;
        double place = GetRectangleArea(width, height);
        Console.WriteLine($"area: {place}");
    }

    static double GetRectangleArea(double width, double height)
    {
        return width * height;
    }
}
*/

//Задание 3 Создай метод IsEven, который принимает int и возвращает bool.
//Метод должен возвращать true, если число чётное.
/*
bool IsEven (int number)
{
    return number % 2 == 0 ? true : false;
}

Console.WriteLine(IsEven(5));
*/

// Задание 4 Напиши метод SumNumbers с использованием params, который принимает любое количество int и возвращает их сумму.
/*
void SumNumbers (params int[] numbers)
{
int result = 0;
    foreach (var n in numbers)
    {
        result += n;
    }
    Console.WriteLine (result);
}
int[] nums = { 1, 2, 5, 6 };
SumNumbers (nums);
*/

// Задание 5 Создай метод PrintIfPositive, который:
// • принимает int
// • если число меньше или равно 0 — выходит из метода через return
// • если больше 0 — выводит "Positive number"

using System.ComponentModel.Design;
/*
void PrintIfPositive (int number)
{
    if (number <= 0)
    {
        return;
    }
    
        Console.WriteLine("Positive number");
}
PrintIfPositive (9);
PrintIfPositive (0);
*/


//Задание 6 Напиши сокращённый метод (expression-bodied):
//• Square(int x) → возвращает квадрат числа
/*
void Squar (int x) => Console.WriteLine(x * x);
Squar (5);
Squar (6);
*/



//Тема 2: Перегрузка методов

//Задание 1
//Создай перегруженные методы Sum:
//• Sum(int a, int b)
// • Sum(int a, int b, int c)
// • Sum(double a, double b)

//Проверь вызов каждого варианта в Main.
/*
class Calculator
{
    public void Sum(int a, int b)
    {
        int result = a + b;
        Console.WriteLine($"Result is {result}");
    }
    public void Sum(int a, int b, int c)
    {
        int result = a + b + c;
        Console.WriteLine($"Result is {result}");
    }
    public void Sum(double a, double b)
    {
        double result = a + b;
        Console.WriteLine($"Result is {result}");
    }
}
class program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        calc.Sum(1, 5);
        calc.Sum(1, 8, 3);
        calc.Sum(1.9, 7.5);
    }
}
*/

//Задание 2
//Создай метод Print, который:
// • принимает string
// • принимает int

//Оба метода должны выводить "Value: ...".
/*
class Printer
{
    public void Print(string value)
    {
        Console.WriteLine($"value : {value}");
    }
    public void Print(int value)
    {
        Console.WriteLine($"value : {value}");
    }
}
class Program
{
    static void Main()
    {
        Printer printer = new Printer();
        printer.Print("Lalala");
        printer.Print("I like sleep");
        printer.Print("520");
        printer.Print("43044");
    }
}
*/

//Задание 3
//Создай перегрузку метода Calculate:
// • Calculate(int a, int b) → возвращает сумму
// • Calculate(int a, ref int b) → увеличивает b на a

//Проверь разницу поведения.
/*
class Calculator
{
    public int Calculate(int a, int b)
    {
        return a + b;
    }
    public int Calculate(int a, ref int b)
    {
        b =b+ a;
        return b;
    }
}
class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        int number1 = 15;
        int number2 = 20;

        int result1 = calc.Calculate(number1, number2);
        Console.WriteLine($"Result: {result1}");
        Console.WriteLine($"number b: {number2}");

        int result2 = calc.Calculate(number1, ref number2);
        Console.WriteLine($"Result: {result2}");
        Console.WriteLine($"number b: {number2}");
    }
}
*/
//Задание 4
//Реализуй перегрузку метода Max:
// • Max(int a, int b)
// • Max(double a, double b)
//Метод должен возвращать большее значение.
/*
class Calculator
{
    public int Max(int a, int b)
    {
        if (a > b)
        {
            return a;
        }
        else
        {
            return b;
        }
    }
    public double Max(double x, double y)
    {
        if (x > y)
        {
            return x;
        }
        else
        {
            return y;
        }
    }

    class Program
    {
        static void Main()
        {
            Calculator calc = new Calculator();
            int a = 15;
            int b = 20;
            int result1 = calc.Max(a, b);
            Console.WriteLine($"Result: {result1}");
            double x = 2.44;
            double y = 12.4;
            double result2 = calc.Max(x, y);
            Console.WriteLine($"Result: {result2}");
        }
    }
}
*/


//Задание 5
//Создай метод Log:
// • Log(string message)
// • Log(string message, int errorCode)

//Второй вариант должен выводить:
//Error[404]: Not found
/*
class Logger
{
    public void Log(string message)
    {
        Console.WriteLine($"Log: {message}");
    }

    public void Log(string message, int errorCode)
    {
        Console.WriteLine($"Error [{errorCode}]: {message}");
    }
}
class Program
{
    static void Main()
    {
        Logger logger = new Logger();
        logger.Log("Hello");
        logger.Log("Not found", 404);
    }
}
*/

//задание 6
//Попробуй создать некорректную перегрузку, которая отличается только возвращаемым типом.
//Убедись, что код не компилируется, и объясни почему (в комментарии).

/*class Calculator
{
    public int Sum(int x, int y)
    {
        return x + y;
    }
    public int Sum(int number1, int number2) //тут ошибка тк два раза идет int, можно добавить третью переменную
    {
        return number1 + number2;
    }
    public void Sum(int x, int y) // ошибка тк дублируется с первым параметром, можно заменить на double
    {
        Console.WriteLine(x + y);
    }
}
*/
/*
class Calculator
{
    public int Sum(int x, int y)
    {
        return x + y;
    }
    public int Sum(int number1, int number2, int number3) //тут ошибка тк два раза идет int, можно добавить третью переменную
    {
        return number1 + number2;
    }
    public void Sum(double x, double y) // ошибка тк дублируется с первым параметром, можно заменить на double
    {
        Console.WriteLine(x + y);
    }
}
*/


//РЕКУРСИЯ
//Задание 1
//Напиши рекурсивный метод Factorial(int n).
//Условие:
// • n == 0 → вернуть 1
/*
int Factorial(int n)
{
    if (n == 0) return 1;

    return n * Factorial(n - 1); // Рекурсивный случай

}
int factorial0 = Factorial(0);  
int factorial8 = Factorial(8);  

Console.WriteLine($"Факториал числа 0 = {factorial0}");
Console.WriteLine($"Факториал числа 8 = {factorial8}");
*/


//Задание 2
//Напиши рекурсивный метод PrintNumbers(int n), который выводит числа от n до 1.
/*
Console.Write("Number n: ");
int n = Convert.ToInt32(Console.ReadLine());

PrintNumbers(n);
static void PrintNumbers(int n)
{
    if (n == 1)
    {
        Console.WriteLine(1);
        return;
    }
   
    Console.WriteLine(n);
    PrintNumbers(n - 1);
}
*/


//Задание 3
//Напиши рекурсивный метод SumToN(int n), который возвращает сумму чисел от 1 до n.
/*
int SumToN(int n)
{
    if (n == 0) return 1;

    return n + SumToN(n - 1); // Рекурсивный случай

}
int sum5 = SumToN(5);
int sum10 = SumToN(10);

Console.WriteLine($"sum of numbers (n = 5) = {sum5}");
Console.WriteLine($"sum of numbers (n = 10) = {sum10}");
*/


// Задание 4
//Создай рекурсивный метод Power(int x, int y), который возвращает x^y.
//Без Math.Pow.
/*
int Power(int x, int y)
{
    if (y == 0)
    {
        return 1;
    }
    if (y == 1)
    {
        return x;
    }
    return x * Power(x, y - 1);
}
Console.WriteLine(Power(0, 5)); 
Console.WriteLine(Power(5, 0));
Console.WriteLine(Power(5, 4));
*/


//Задание 5
//Напиши рекурсивный метод CountDigits(int number), который возвращает количество цифр в числе.
/*
int CountDigits(int number)
{
    if (number < 0)
    {
        number = -number;
    }
    if (number < 10)
    {
        return 1;
    }

    return 1 + CountDigits(number / 10);
}
Console.WriteLine(CountDigits(15204));
Console.WriteLine(CountDigits (-12548));
Console.WriteLine(CountDigits(0));
*/


//Задание 6
//Переделай любой рекурсивный метод из предыдущих заданий в циклический вариант и сравни код (в комментариях).

int Power(int x, int y)
{
    if (y == 0)
    {
        return 1;
    }

    int result = 1;

    for (int i = 1; i <= y; i++)
    {
        result *= x;
    }
    return result;
}

Console.WriteLine(Power(0, 5));
Console.WriteLine(Power(5, 0));
Console.WriteLine(Power(5, 4));