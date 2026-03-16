// 1-dən 100-ə qədər 3 və 5-ə bölünən ədədlərin tapılması

for (int i = 1; i <= 100; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
        Console.WriteLine(i);
    }
}




// Qiymətə görə diplom növünün təyin edilməsi;

Console.Write("Enter your score: ");
int score = Convert.ToInt32(Console.ReadLine());

if (score < 65)
{
    Console.WriteLine("Failed");
}
else if (score < 85)
{
    Console.WriteLine("Ordinary Diploma");
}
else if (score < 95)
{
    Console.WriteLine("Honour Diploma");
}
else
{
    Console.WriteLine("High Honour Diploma");
}
