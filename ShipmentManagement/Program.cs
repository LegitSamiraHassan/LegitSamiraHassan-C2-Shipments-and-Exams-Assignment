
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

string? originForDispatch = null;



while (!isTrue3)
{
    bool isValidOrigin = false;
    bool isValidDestination = false;
    while (!isTrueOrigin)
    {
        System.Console.Write("Origin (Berlin - Cairo - Dubai) : ");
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
    originForDispatch = originInput;
    while (!isTrueDestination)
    {

        System.Console.Write("Destination (Berlin - Cairo - Dubai) : ");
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
    System.Console.Write("Category (Express, Standard, Heavy Cargo) : ");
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
bool finalDateTime;
DayOfWeek regDay = default;
TimeOnly? regTime = default;
DateOnly regDate = default;
TimeZoneInfo? originTimeZone = null;
DateTime? finalRegDateTimeRes = null;
while (!isTrue5)


{
    string? timeZoneOrigin = null;
    if (originInput == "Berlin")
    {
        timeZoneOrigin = "Europe/Berlin";
    }
    else if (originInput == "Dubai")
    {
        timeZoneOrigin = "Asia/Dubai";
    }
    else if (originInput == "Cairo")
    {
        timeZoneOrigin = "Africa/Cairo";
    }

    System.Console.Write("Registration date (YYYY-MM-DD) : ");
    string dateInput = Console.ReadLine();
    System.Console.Write("Registration time (HH:mm) : ");
    string timeInput = Console.ReadLine();

    finalDateTime = DateTime.TryParse($"{dateInput} {timeInput}", out DateTime finalDateTimeResult);
    regDay = finalDateTimeResult.DayOfWeek;
    regTime = TimeOnly.FromDateTime(finalDateTimeResult);
    regDate = DateOnly.FromDateTime(finalDateTimeResult);
    finalRegDateTimeRes = finalDateTimeResult;
    originTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneOrigin!);


    if (!finalDateTime)
    {
        System.Console.WriteLine("Invalid date or time");

    }
    else if (originTimeZone.IsInvalidTime(finalDateTimeResult))
    {
        System.Console.WriteLine("This time does not exist. Enter another time.");

    }
    else if (originTimeZone.IsAmbiguousTime(finalDateTimeResult))
    {
        System.Console.WriteLine("This time happens twice. Enter another time.");

    }
    else
    {
        isTrue5 = true;
    }

}

string? timeZone = null;
if (destinationInput == "Berlin")
{
    timeZone = "Europe/Berlin";
}
else if (destinationInput == "Dubai")
{
    timeZone = "Asia/Dubai";
}
else if (destinationInput == "Cairo")
{
    timeZone = "Africa/Cairo";
}
TimeZoneInfo? destinationTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZone!);


bool isTrue6 = false;

TimeOnly? openingTime = null;
TimeOnly? closingTime = null;
TimeOnly? cutoff = null;

DayOfWeek startDay = default;
DayOfWeek endDay = default;

TimeOnly? dispatchTime = null;
DateOnly? dispatchDate = null;

// DateTime dispatchUTC = TimeZoneInfo.ConvertTimeToUtc(finalRegDateTimeRes.Value, originTimeZone);

if (originForDispatch == "Berlin")
{
    startDay = DayOfWeek.Monday;
    endDay = DayOfWeek.Friday;
    openingTime = new TimeOnly(8, 0);
    closingTime = new TimeOnly(17, 0);

    cutoff = new TimeOnly(15, 0);
}
else if (originForDispatch == "Cairo")
{
    startDay = DayOfWeek.Sunday;
    endDay = DayOfWeek.Thursday;
    openingTime = new TimeOnly(9, 0);
    closingTime = new TimeOnly(16, 0);
    cutoff = new TimeOnly(14, 0);

}
else if (originForDispatch == "Dubai")
{
    startDay = DayOfWeek.Monday;
    endDay = DayOfWeek.Saturday;
    openingTime = new TimeOnly(8, 0);
    closingTime = new TimeOnly(18, 0);
    cutoff = new TimeOnly(16, 0);

}


bool sameDayAtOpening = regDay >= startDay && regDay <= endDay && regTime == openingTime;


bool immediate = regDay >= startDay && regDay <= endDay && regTime >= openingTime && regTime <= cutoff;

bool nextDayAtOpeningTime = regDay >= startDay && regDay <= endDay && regTime > cutoff;

bool notWorkingDay = regDay < startDay || regDay > endDay;

// if (sameDayAtOpening || nextDayAtOpeningTime || notWorkingDay)
// {
//     dispatchTime = openingTime;
// }
// else if (immediate)
// {
//     dispatchTime = regTime;
// }
// ;
DayOfWeek dispatchDay = default;

if (sameDayAtOpening)
{

    dispatchDate = regDate ;
    dispatchTime = regTime;
}
else if (immediate)
{
    dispatchDate = regDate;
    dispatchTime = regTime;
}
else if (nextDayAtOpeningTime)
{
    dispatchDate = regDate.AddDays(1);
    dispatchTime = openingTime;
}
else if (notWorkingDay)
{
    // finding next working day 
    DateOnly nextWorkingDay = FindNextWorkingDay(regDate, startDay, endDay);
//     DayOfWeek findDay = FindNextWorkingDay(dispatchDate.Value, startDay.Value, endDay.Value).DayOfWeek;
//     DateOnly findDate = FindNextWorkingDay(dispatchDate.Value, startDay.Value, endDay.Value);
    dispatchDay = nextWorkingDay.DayOfWeek;
    dispatchDate = nextWorkingDay;
    dispatchTime = openingTime;
}



bool localOriginDateTime = DateTime.TryParse($"{dispatchDate} {dispatchTime}", out DateTime originLocalDateTimeResult);

DateTime fromLocalDateTimeToUTC = TimeZoneInfo.ConvertTimeToUtc(originLocalDateTimeResult, originTimeZone);

DateTime fromUtcToDestLocal = TimeZoneInfo.ConvertTimeFromUtc(fromLocalDateTimeToUTC, destinationTimeZone);




DayOfWeek nextDay = (DayOfWeek)(((int)regDay + 1) % 7);

// dispatchTime = TimeZoneInfo.ConvertTimeToUtc(dispatchTime, originTimeZone);


string? dispatchState = null;

if (sameDayAtOpening)
{
    dispatchState = $"{originForDispatch} {regDay} {dispatchDate} at {dispatchTime} dispatched {regDay} at {dispatchTime}";
    System.Console.WriteLine(dispatchState);
}
else if (immediate)
{
    dispatchState = $"{originForDispatch} {regDay} {dispatchDate} at {dispatchTime} dispatched immediately";
    System.Console.WriteLine(dispatchState);

}
else if (nextDayAtOpeningTime)
{
    dispatchState = $"{originForDispatch} {regDay} {dispatchDate} at {regTime} dispatched  {nextDay} at {dispatchDate}";
    System.Console.WriteLine(dispatchState);

}
else if (notWorkingDay)
{
    dispatchState = $"{originForDispatch} {regDay} {regDate} Dispatched {dispatchDay} {dispatchDate} at {dispatchTime}";
    System.Console.WriteLine(dispatchState);

}

static DateOnly FindNextWorkingDay(DateOnly currentDay, DayOfWeek start, DayOfWeek end)
{
    DateOnly next = currentDay.AddDays(1);

    while (next.DayOfWeek < start || next.DayOfWeek > end)
    {
        next = next.AddDays(1);
    }

    return next;
}