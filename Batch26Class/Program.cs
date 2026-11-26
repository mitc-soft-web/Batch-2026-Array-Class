// Console.Write("Enter value for consumption: ");
// double consumption;

// while (!(double.TryParse(Console.ReadLine(), out consumption) && consumption > 0))
// {
//     Console.WriteLine("Enter positive value: ");
// }

// double totalBill;
// if (consumption <= 100)
// {
//     totalBill = consumption * 50;
// }
// else if (consumption <= 200)
// {
//     totalBill = (100 * 50) + ((consumption - 100) * 75);
// }
// else
// {
//     totalBill = consumption * 100;
// }

// Console.WriteLine($"{consumption}kwh costs #{totalBill}");

// Console.Write("Enter number for multiplication: ");
// int number;

// while (!(int.TryParse(Console.ReadLine(), out number) && number > 0))
// {
//     Console.WriteLine("Enter positive value: ");
// }

// int evenCount = 0;
// int oddCount = 0;

// for(int i = 1; i <= 12; i++)
// {
//     Console.WriteLine($"{number} x {i} = {number * i}");
//     if((number * i % 2) == 0) evenCount++;
//     if((number * i % 2) != 0) oddCount++;
// }

// Console.WriteLine($"The counts of even = {evenCount}");
// Console.WriteLine($"The counts of odd = {oddCount}");


double[] scores = new double[8];


double classAverage = 0;
int passedAbove50 = 0;



for (int i = 0; i < scores.Length; i++)
{
    if (scores[i] < 0 && scores[i] > 100)
    {
        Console.WriteLine("Score must be between 0 and 100");
        return;
    }

    Console.Write($"Enter score for student {i + 1}: ");
    scores[i] = double.Parse(Console.ReadLine()!);

}

double highestScore = scores[0];
double lowestScore = scores[0];
double totalScore = 0;

for (int i = 0; i < scores.Length; i++)
{
    totalScore += scores[i];

    if (scores[i] < lowestScore)
    {
        lowestScore = scores[i];
    }
    if (scores[i] > highestScore)
    {
        highestScore = scores[i];
    }

    if (scores[i] >= 50) passedAbove50++;

    classAverage = totalScore / scores.Length;


}

Console.WriteLine($"Highest score: {highestScore}");
Console.WriteLine($"Lowest score: {lowestScore}");
Console.WriteLine($"Class average: {classAverage}");
Console.WriteLine($"Students passed: {passedAbove50}");

for (int i = 0; i < scores.Length; i++)
{
    if (scores[i] > classAverage)
    {
        Console.Write(scores[i] + " ");
    }
}

