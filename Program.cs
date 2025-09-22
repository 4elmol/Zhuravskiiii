//void SayHello() => Console.WriteLine("Hello");
//void SayHello(){
//    Console.WriteLine("Hello");
//}

//SayHello();
//Console.Write("Введите ваше имя: ");
//string name = Console.ReadLine();

//Console.Write("Введите ваш язык (русский, немецкий, английский, испанский): ");
//string lang = Console.ReadLine();

//void SayHello() => Console.WriteLine($"Привет {name}!");
//void SayHello() => Console.WriteLine($"Guten Tag {name}!");
//void SayHello() => Console.WriteLine($"Hello {name}!");
//void SayHello() => Console.WriteLine($"Holla {name}!");

//switch (lang) {
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloDe(); break;
//    case "английский": SayHelloEn(); break;
//    case "испанский": SayHelloEsp(); break;
//    default: Console.WriteLine("Ошибка"); break;
//}

//void Sum(int x, int y) {
//    int result = x + y;
//    Console.WriteLine(result);
//}
//Sum(12, 12);
//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());
//Sum(x, y);

//void PrintPerson(string personName, int age, string vuz) {
//    Console.WriteLine($"Имя: {personName}, возраст: {age}, вуз: {vuz}");
//}
//PrintPerson("Тимофей", 20);
//PrintPerson(vuz: "ВФ Волгу", age: 20, personName: "Андрей")

//string GetMessage() {
//    return "Hello";
//}
//int GetNumber() => 4;

//var result = GetMessage();
//Console.WriteLine(result);
//Console.WriteLine(GetMessage());

//int Sum(int a, int b) => a + b;
//var sum = Sum(10, 20);
//Console.WriteLine(sum);
//Console.WriteLine(Sum(34, 45));

//Console.WriteLine("Введите ваш возраст: ");
//int age = Convert.ToInt32(Console.ReadLine());

//void CheckBalue(int number) {
//    if (number < 0) {
//        Console.WriteLine("Число отрицательное");
//        //return;
//    }
//    Console.WriteLine("Число положительное");
//}
//CheckBalue(number);

//Random random = new Random();
//int number = random.Next(1, 100);
//Console.WriteLine(number);

//void ShowWelcomeMessage() => Console.WriteLine("Здравствуйте!");
//void ShowByeMessage() => Console.WriteLine("Хорошего дня!");
//string GetWeather() {
//    string[] weathes = ["Солнечно", "Додливо", "Пасмурно"];
//    Random random = new();
//    int index = random.Next(weathes.Length);
//    return weathes[index];
//}
//ShowWelcomeMessage();
//Console.WriteLine($"Погода на сегодня: {GetWeather()}");
//ShowByeMessage();

int Factorial(int n) {
    if (n == 1) return 1;
    return n * Factorial(n - 1);
}
Console.WriteLine(Factorial(5));




