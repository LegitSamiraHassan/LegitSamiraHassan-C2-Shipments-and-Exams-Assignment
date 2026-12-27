
using System.Text;
using System.Globalization;
using System.Runtime.CompilerServices;

bool isTrue1 = false;
string shipmentReferenceUpdated = "";
while (!isTrue1)
{
    try
    {
        System.Console.Write("Enter shipment reference: ");
        string shipmentReferenceInput = Console.ReadLine();

        bool isDigit = int.TryParse(shipmentReferenceInput.Substring(3), out int isIntResult);

        bool isValidReference = shipmentReferenceInput.Substring(0, 2) == "sh" && isDigit && isIntResult != 0000;

        string capitalLetters = shipmentReferenceInput.Substring(0, 2).ToUpper();

        string shipmentReference = shipmentReferenceInput.Substring(0, 2) + "-" + Convert.ToString(isIntResult);
        shipmentReferenceUpdated = shipmentReference;

        if (isValidReference)
        {
            isTrue1 = true;

        }
        else
        {
            System.Console.WriteLine("Invalid input, the format must be 'SH-1234' ");

        }
    }
    catch (ArgumentOutOfRangeException)
    {
        System.Console.WriteLine("Enter a valid reference");
    }

}


bool isTrue2 = false;
StringBuilder customerNameRefined = new();

while (!isTrue2)
{
    System.Console.Write("First name : ");
    string firstName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());
    System.Console.Write("Last name : ");
    string lastName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());
    bool isFirstNameInt = int.TryParse(firstName, out int isNotFirstName);
    bool isLastNameInt = int.TryParse(firstName, out int isNotLastName);
    bool isValidName = true;
    foreach (char c in firstName)
    {


        if (char.IsDigit(c))
        {
            isValidName = false;
        }


    }
    foreach (char k in lastName)
    {
        if (char.IsDigit(k))
        {
            isValidName = false;
        }
    }

    StringBuilder customerName = new();
    customerNameRefined = customerName.AppendJoin(" ", firstName, lastName);

    if (isValidName)
    {
        isTrue2 = true;
    }
    else if (!isValidName)
    {
        System.Console.WriteLine("Invalid name. Use letters and spaces only.");

    }

}

bool isTrue3 = false;
bool isTrueOrigin = false;
bool isTrueDestination = false;
string? originInput = null;
string? destinationInput = null;

while (!isTrue3)
{
    bool isValidOrigin = false;
    bool isValidDestination = false;
    while (!isTrueOrigin)
    {
        System.Console.Write("Enter origin either (Berlin - Cairo - Dubai) : ");
        originInput = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());
        isValidOrigin = originInput is "Cairo" or "Berlin" or "Dubai";

        if (!isValidOrigin)
        {
            System.Console.WriteLine("Unknown origin");
        }
        else
        {
            isTrueOrigin = true;
        }
    }

    while (!isTrueDestination)
    {

        System.Console.Write("Enter destination (Berlin - Cairo - Dubai) : ");
        destinationInput = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());
        isValidDestination = destinationInput is "Cairo" or "Berlin" or "Dubai";
        if (!isValidDestination)
        {
            System.Console.WriteLine("Unknown destination");
        }
        else if (destinationInput == originInput)
        {
            System.Console.WriteLine("Destination must be different from origin.");

        }
        else
        {
            isTrueDestination = true;
        }
    }

    bool isDifferentCities = originInput != destinationInput;

    if (isDifferentCities && isValidDestination && isValidOrigin)
    {
        isTrue3 = true;
    }

}


bool isTrue4 = false;
while (!isTrue4)
{
    System.Console.Write("Enter category (Express, Standard, Heavy Cargo) : ");
    string category = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());

    if (category != "Express" && category != "Standard" && category != "Heavy Cargo")
    {
        System.Console.WriteLine("Unknown category");
    }
    else
    {
        isTrue4 = true;
    }
}


bool isTrue5 = false;

while (!isTrue5)
{
    string? timeZone = null;
    if (originInput == "Berlin")
    {
        timeZone = "Europe/Berlin";
    }
    else if (originInput == "Dubai")
    {
        timeZone = "Asia/Dubai";
    }
    else if (originInput == "Cairo")
    {
        timeZone = "Africa/Cairo";
    }

    System.Console.Write("Enter date (YYYY-MM-DD) : ");
    string dateInput = Console.ReadLine();
    System.Console.Write("Enter time (HH:mm) : ");
    string timeInput = Console.ReadLine();

    bool finalDateTime = DateTime.TryParse($"{dateInput} {timeInput}", out DateTime finalDateTimeResult);
    TimeZoneInfo originTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZone!);

    if (!finalDateTime)
    {
        System.Console.WriteLine("Invalid date or time");
        
    } else if (originTimeZone.IsInvalidTime(finalDateTimeResult))
    {
        System.Console.WriteLine("This time does not exist. Enter another time.");

    }
    else if (originTimeZone.IsAmbiguousTime(finalDateTimeResult))
    {
        System.Console.WriteLine("This time happens twice. Enter another time.");

    } else
    {
        isTrue5 = true;
    }

}