using System.Text;

StringBuilder report = new StringBuilder();

for (int i = 1; i <= 5; i++)
{
    report.AppendLine($"Order number: {i}");
}

Console.WriteLine(report.ToString());