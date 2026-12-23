Guid Id = Guid.NewGuid();

Console.WriteLine(Id);

Guid empty = Guid.Empty;

Console.WriteLine(empty);

string idText = Id.ToString();

bool isValid = Guid.TryParse(
    idText, out Guid result);

Console.WriteLine(isValid);

string invalidText = "Hello123";

bool isInvalid = Guid.TryParse(
    invalidText,
    out Guid invalidResult
);

Console.WriteLine(isInvalid);