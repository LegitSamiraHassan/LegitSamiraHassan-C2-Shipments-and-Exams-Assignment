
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








