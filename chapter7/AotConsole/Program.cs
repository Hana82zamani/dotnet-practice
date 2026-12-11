using System.Globalization;

Console.WriteLine("This is an ahead-of-time (AOT) compiled console app.");

Console.WriteLine("Current culture: {0}", CultureInfo.CurrentCulture.DisplayName);

Console.WriteLine("OS version: {0}", Environment.OSVersion);

Console.Write("Press any key to exit.");

Console.ReadKey(intercept: true);