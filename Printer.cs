namespace HomeworkUtilities
{
    internal class Printer
    {
        static void Main()
        {

            const int number = 40;
            string name = "Polina Mihaylova";
            string housingestate = "Banishora";
            string dog = "Duffy";
            string cats = "Mimi and Chocho";
            double cheese = 10.68;
            double milk = 3.69;
            int bread = 3;
            double totalsum = (cheese) + (milk) + (bread);

            Console.WriteLine($"Hello, My name is {name} and I am {number} old. I live in {housingestate} and I have 1 dog {dog} + 2 cats {cats}");
            Console.WriteLine($"Today my basket will cost: {totalsum}");


        }
    }
}
