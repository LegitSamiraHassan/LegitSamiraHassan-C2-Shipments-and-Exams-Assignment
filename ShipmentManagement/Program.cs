
using System.Text;
using System.Globalization;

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





