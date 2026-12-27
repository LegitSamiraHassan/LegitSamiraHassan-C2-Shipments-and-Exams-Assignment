
using System.Text;
using System.Globalization;
using System.Runtime.CompilerServices;

bool isTrue1 = false;
string shipmentReferenceUpdated = "";
while (!isTrue1)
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
bool isValidDestination;
bool isValidCategory;
while (!isTrue3)
{
    System.Console.Write("Enter origin either (Berlin - Cairo - Dubai) : ");
    string originInput = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());

    while (!isTrue3)
    {
        System.Console.Write("Enter destination (Berlin - Cairo - Dubai) : ");
        string destinationInput = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());

        if (destinationInput == originInput)
        {
            isValidDestination = false;

            System.Console.WriteLine("Destination must be different from origin");

        }
        else
        {
            isTrue3 = true;
        }

    }
}



bool isTrue4 = false;
while (!isTrue4)
{
    System.Console.Write("Enter category (Express, Standard, Heavy Cargo) : ");
    string category = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());

    if (category != "Express" && category != "Standard" && category != "Heavy Cargo")
    {
        isValidCategory = false;
        System.Console.WriteLine("Unknown category");
    }
    else
    {
        isValidCategory = true;
        isTrue4 = true;
    }
}



