using System;

// Главный класс
class Publication
{
    public string Author;
    public string Text;

    // Метод
    public virtual void Show()
    {
        Console.WriteLine($"Публикация: {Author}, {Text}");
    }
}

// Статья
class Article : Publication
{
    public string Journal;
    public int Year;

    // Свой метод
    public override void Show()
    {
        Console.WriteLine($"Статья: {Author}, {Journal}, {Text}");
    }
}

// Учебник
class Textbook : Publication
{
    public int Class;

    // Свой метод
    public override void Show()
    {
        Console.WriteLine($"Учебник: {Author}, {Class}, {Text}");
    }
}

class Program
{
    static void Main()
    {
        // 1. Делаем объекты
        Publication p1 = new Publication();
        p1.Author = "Иванов";
        p1.Text = "Прога";

        Article a1 = new Article();
        a1.Author = "Петров";
        a1.Text = "Наука";
        a1.Journal = "Журнал";
        a1.Year = 2023;

        Textbook t1 = new Textbook();
        t1.Author = "Сидоров";
        t1.Text = "Математика";
        t1.Class = 5;

        // 2. В массив
        Publication[] mas = new Publication[3];
        mas[0] = p1;
        mas[1] = a1;
        mas[2] = t1;

        // 3. Цикл
        for (int i = 0; i < 3; i++)
        {
            mas[i].Show();
        }
    }
}