
using System.Text;
using System.Globalization;
using System.Runtime.CompilerServices;
StringBuilder report = new StringBuilder();
string answer = default;
int shipmentCounter = 0;
int scheduled = 0;
int inTransit = 0;
int overdue = 0;
int deliveredOnTime = 0;
int deliveredLate = 0;
int deliveredCounter = 0;
double totalMinutes = 0;
int avgDays = 0;
int avgHours = 0;
int avgMins = 0;
string dayFormatForList = default;
string hoursFormatForList = default;
string minutesFormatForList = default;

StringBuilder shipmentsToday = new StringBuilder();

do
{

    bool isTrue1 = false;
    string shipmentReferenceUpdated = "";
    while (!isTrue1)
    {
        try
        {
            System.Console.Write("Enter shipment reference: ");
            string shipmentReferenceInput = Console.ReadLine();

            bool isDigit = int.TryParse(shipmentReferenceInput.Substring(3), out int isIntResult);

            bool isValidReference = shipmentReferenceInput.Substring(0, 2) == "sh" && isDigit && isIntResult != 0000 && isIntResult <= 9999 && isIntResult >= 1000;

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

    string category = default;

    bool isTrue4 = false;
    while (!isTrue4)
    {
        System.Console.Write("Category (Express, Standard, Heavy Cargo) : ");
        category = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());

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

    TimeOnly? originOpeningTime = null;
    TimeOnly? originClosingTime = null;
    TimeOnly? originCutoff = null;

    DayOfWeek originStartDay = default;
    DayOfWeek originEndDay = default;

    TimeOnly? dispatchTime = null;
    DateOnly? dispatchDate = null;


    if (originForDispatch == "Berlin")
    {
        originStartDay = DayOfWeek.Monday;
        originEndDay = DayOfWeek.Friday;
        originOpeningTime = new TimeOnly(8, 0);
        originClosingTime = new TimeOnly(17, 0);
        originCutoff = new TimeOnly(15, 0);
    }
    else if (originForDispatch == "Cairo")
    {
        originStartDay = DayOfWeek.Sunday;
        originEndDay = DayOfWeek.Thursday;
        originOpeningTime = new TimeOnly(9, 0);
        originClosingTime = new TimeOnly(16, 0);
        originCutoff = new TimeOnly(14, 0);

    }
    else if (originForDispatch == "Dubai")
    {
        originStartDay = DayOfWeek.Monday;
        originEndDay = DayOfWeek.Saturday;
        originOpeningTime = new TimeOnly(8, 0);
        originClosingTime = new TimeOnly(18, 0);
        originCutoff = new TimeOnly(16, 0);

    }



    bool sameDayAtOpening = regDay >= originStartDay && regDay <= originEndDay && regTime <= originOpeningTime;


    bool immediate = regDay >= originStartDay && regDay <= originEndDay && regTime >= originOpeningTime && regTime <= originCutoff;

    bool nextDayAtoriginOpeningTime = regDay >= originStartDay && regDay <= originEndDay && regTime > originCutoff;

    bool notWorkingDay = regDay < originStartDay || regDay > originEndDay;

    DayOfWeek dispatchDay = default;


    int workingDayCountDest = default;

    DayOfWeek destStartDay = default;
    DayOfWeek destEndDay = default;


    TimeOnly destOpeningTime = default;
    TimeOnly destClosingTime = default;
    TimeOnly destCutoff = default;



    if (destinationInput == "Berlin")
    {
        destStartDay = DayOfWeek.Monday;
        destEndDay = DayOfWeek.Friday;
        destOpeningTime = new TimeOnly(8, 0);
        destClosingTime = new TimeOnly(17, 0);

    }
    else if (destinationInput == "Dubai")
    {
        destStartDay = DayOfWeek.Monday;
        destEndDay = DayOfWeek.Saturday;
        destOpeningTime = new TimeOnly(8, 0);
        destClosingTime = new TimeOnly(18, 0);
        destCutoff = new TimeOnly(16, 0);


    }
    else if (destinationInput == "Cairo")
    {
        destStartDay = DayOfWeek.Sunday;
        destEndDay = DayOfWeek.Thursday;
        destOpeningTime = new TimeOnly(9, 0);
        destClosingTime = new TimeOnly(16, 0);
        destCutoff = new TimeOnly(14, 0);
    }



    if (category == "Express")
    {
        workingDayCountDest = 1;
    }
    else if (category == "Standard")
    {
        workingDayCountDest = 3;
    }
    else if (category == "Heavy Cargo")
    {
        workingDayCountDest = 5;
    }

    if (sameDayAtOpening)
    {

        dispatchDate = regDate;
        dispatchTime = originOpeningTime;
    }
    else if (immediate)
    {
        dispatchDate = regDate;
        dispatchTime = regTime;
    }
    else if (nextDayAtoriginOpeningTime)
    {
        dispatchDate = regDate.AddDays(1);
        dispatchTime = originOpeningTime;
    }
    else if (notWorkingDay)
    {
        DateOnly nextWorkingDay = FindNextWorkingDay(regDate, originStartDay, originEndDay);

        dispatchDay = nextWorkingDay.DayOfWeek;
        dispatchDate = nextWorkingDay;
        dispatchTime = originOpeningTime;
    }



    bool localOriginDateTime = DateTime.TryParse($"{dispatchDate} {dispatchTime}", out DateTime originLocalDateTimeResult);

    DateTime fromLocalDateTimeToUTC = TimeZoneInfo.ConvertTimeToUtc(originLocalDateTimeResult, originTimeZone);

    DateTime fromUtcToDestLocal = TimeZoneInfo.ConvertTimeFromUtc(fromLocalDateTimeToUTC, destinationTimeZone);



    int counter = default;
    DateOnly currentDestDate = DateOnly.FromDateTime(fromUtcToDestLocal);
    DateOnly currentDate = currentDestDate;
    currentDate = currentDate.AddDays(1);

    while (workingDayCountDest > counter)
    {
        currentDate = currentDate.AddDays(1);

        if (currentDate.DayOfWeek < destEndDay || currentDate.DayOfWeek > destStartDay)
        {
            counter++;

        }
    }



    DayOfWeek nextDay = (DayOfWeek)(((int)regDay + 1) % 7);


    string? dispatchState = null;

    if (sameDayAtOpening)
    {
        dispatchState = @$" {category} {originForDispatch} {regDay} {dispatchDate} at {dispatchTime} dispatched {regDay} at {dispatchTime} :
     the deadline is {currentDate.DayOfWeek} {currentDate} {destClosingTime}";
        System.Console.WriteLine(dispatchState);
    }
    else if (immediate)
    {
        dispatchState = @$"{category} {originForDispatch} {regDay} {dispatchDate} at {dispatchTime} dispatched immediately :
    the deadline is {currentDate.DayOfWeek} {currentDate} {destClosingTime}";
        System.Console.WriteLine(dispatchState);

    }
    else if (nextDayAtoriginOpeningTime)
    {
        dispatchState = @$"{category} {originForDispatch} {regDay} {dispatchDate} at {regTime} dispatched  {nextDay} at {dispatchDate} :
    the deadline is {currentDate.DayOfWeek} {currentDate} {destClosingTime}";
        System.Console.WriteLine(dispatchState);

    }
    else if (notWorkingDay)
    {
        dispatchState = @$"{category} {originForDispatch} {regDay} {regDate} Dispatched {dispatchDay} {dispatchDate} at {dispatchTime} :
    the deadline is {currentDate.DayOfWeek} {currentDate} {destClosingTime}";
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

    TimeSpan tripTime = default;
    bool isTrue8 = false;
    DateTime deadlineDest = default;
    DateTime deliveryDateTime = default;
    bool isDeliveryReal = default;
    string deliveryStatus = default;
    DateTime? dispatchDateTimeRes = null;
    // bool isDelivered = deliveryStatus == "Delivered on time" || deliveryStatus == "Delivered late" ? true : false;
    // string deliveryCheck;



    while (!isTrue8)
    {

        System.Console.Write("Delivered (Y/N):");

        string deliveryStateInput = Console.ReadLine().ToUpper();

        bool isDeliveryStateValid = deliveryStateInput == "Y" || deliveryStateInput == "N";
        string deliveryDateTimeInput;
        bool isDeliveryTime;
        DateTime deliveryTime;
        bool deadline = DateTime.TryParse($"{currentDate} {destClosingTime}", out DateTime deadlineResult);
        deadlineDest = deadlineResult;
        bool dipatchDateTime = DateTime.TryParse($"{dispatchDate} {dispatchTime}", out DateTime dispatchDateTimeResult);
        dispatchDateTimeRes = dispatchDateTimeResult;
        DateTime currentDateTime = new(2026, 12, 25, 15, 0, 0);
        if (isDeliveryStateValid)
        {
            if (deliveryStateInput == "Y")
            {

                System.Console.WriteLine("Delivery date and time : ");
                deliveryDateTimeInput = Console.ReadLine();
                isDeliveryTime = DateTime.TryParse(deliveryDateTimeInput, out DateTime deliveryDateTimeResult);
                deliveryDateTime = deliveryDateTimeResult;
                bool isTrue7 = false;
                while (!isTrue7)
                {
                    if (isDeliveryTime)
                    {

                        deliveryTime = deliveryDateTimeResult;
                        if (deliveryTime <= deadlineResult && deliveryTime > originLocalDateTimeResult && deliveryTime > dispatchDateTimeResult)
                        {
                            tripTime = deliveryDateTimeResult - dispatchDateTimeResult;
                            isTrue7 = true;
                            isTrue8 = true;
                            deliveryStatus = "Delivered on time";
                            isDeliveryReal = true;
                            deliveredCounter++;
                            totalMinutes += tripTime.TotalMinutes;
                        }
                        else if (deliveryTime > deadlineResult)
                        {
                            tripTime = deliveryDateTimeResult - dispatchDateTimeResult;
                            System.Console.WriteLine($"Days : {tripTime.Days}, Hours: {tripTime.Hours}, Minutes: {tripTime.Minutes}");
                            isTrue7 = true;
                            isTrue8 = true;
                            deliveryStatus = "Delivered late";
                            isDeliveryReal = true;
                            deliveredCounter++;
                            totalMinutes += tripTime.TotalMinutes;


                        }

                        if (deliveryDateTimeResult < dispatchDateTimeResult) //|| deliveryDateTimeResult < currentDateTime)
                        {
                            System.Console.WriteLine("Delivery time is not possible");
                            isDeliveryReal = false;
                            break;
                        }

                    }
                    else if (!isDeliveryTime)
                    {
                        System.Console.WriteLine("Invalid date or time");
                        isDeliveryReal = false;
                    }
                }
                ;
            }

            else if (deliveryStateInput == "N")
            {
                if (sameDayAtOpening || nextDayAtoriginOpeningTime || notWorkingDay)
                {
                    deliveryStatus = "Scheduled";
                    isTrue8 = true;
                    isDeliveryReal = false;
                    deliveredCounter++;

                }
                else if (immediate)
                {
                    deliveryStatus = "In Transit";
                    isTrue8 = true;
                    isDeliveryReal = false;
                    deliveredCounter++;


                }
                else
                {
                    deliveryStatus = "Overdue";
                    isTrue8 = true;
                    isDeliveryReal = false;
                    deliveredCounter++;

                }
            }
        }
        else
        {

            System.Console.WriteLine("Enter valid input");
            isDeliveryReal = false;


        }

    }

    string dayFormat = default;
    if (tripTime.Days > 1)
    {
        dayFormat = "days";
    }
    else if (tripTime.Days == 1)
    {
        dayFormat = "day";
    }
    bool isDelivered = deliveryStatus == "Delivered on time" || deliveryStatus == "Delivered late" ? true : false;

    string deliveryCheck = isDelivered ? $"{deliveryDateTime:yyyy-MM-dd HH:mm}({destinationInput})" : "not delivered yet";
    report.AppendLine("========================================");
    report.AppendLine("            SHIPMENT REPORT");
    report.AppendLine("========================================");
    report.AppendLine($"Reference        :        {shipmentReferenceUpdated}");
    report.AppendLine($"Customer         :        {customerNameRefined}");
    report.AppendLine($"Route            :        {originForDispatch} to {destinationInput}");
    report.AppendLine($"Category         :        {category}");
    report.AppendLine($"                                        ");
    report.AppendLine($"                                        ");
    report.AppendLine($"Registered       :        {regDate} {regTime} ({originForDispatch})");
    report.AppendLine($"Dispatch         :        {dispatchDate} {dispatchTime} ({originForDispatch})");
    report.AppendLine($"Dispatch UTC     :        {fromLocalDateTimeToUTC} UTC");
    report.AppendLine($"Destination time :        {fromUtcToDestLocal}");
    report.AppendLine($"Deadline         :        {deadlineDest} ({destinationInput})");
    report.AppendLine($"                                        ");
    report.AppendLine($"                                        ");
    report.AppendLine($"Delivered        :        {deliveryCheck}");
    if (deliveryStatus is "Delivered on time" or "Delivered late")
    {
        report.AppendLine($"Trip time        :        {tripTime.Days} {dayFormat}, {tripTime.Hours} hours, {tripTime.Minutes} minutes");
    }
    report.AppendLine($"Status           :        {deliveryStatus}");

    Console.WriteLine(report.ToString());
    bool isTrueAnswer = false;
    while (!isTrueAnswer)
    {

        System.Console.Write("Enter another shipment ? (Y/N) : ");
        answer = Console.ReadLine().ToUpper();

        if (answer is "Y" or "N")
        {
            isTrueAnswer = true;
        }
        else
        {
            System.Console.WriteLine("Please enter a valid answer");
        }
    }

    if (deliveryStatus == "Scheduled")
    {
        scheduled++;
    }
    else if (deliveryStatus == "In Transit")
    {
        inTransit++;
    }
    else if (deliveryStatus == "Overdue")
    {
        overdue++;
    }
    else if (deliveryStatus == "Delivered on time")
    {
        deliveredOnTime++;
    }
    else if (deliveryStatus == "Delivered late")
    {
        deliveredLate++;
    }
    ;

    // tripTime = deliveryDateTimeResult - dispatchDateTimeResult;
    TimeSpan average = TimeSpan.FromMinutes(totalMinutes / deliveredCounter);
    avgDays = average.Days;
    avgHours = average.Hours;
    avgMins = average.Minutes;

    string timeFormat = default;
    if (deliveredCounter == 0)
    {
        System.Console.WriteLine("Nothing was delivered");
    }
    else
    {
        if (average.Days > 1 && average.Hours > 1 && average.Minutes > 1)
        {
            dayFormatForList = "Days";
            hoursFormatForList = "Hours";
            minutesFormatForList = "Minutes";

        }
        else
        {
            dayFormatForList = "Day";
            hoursFormatForList = "Hour";
            minutesFormatForList = "Minute";
        }
    }
    shipmentCounter++;

    shipmentsToday.AppendLine($"{shipmentCounter}- {shipmentReferenceUpdated} | {customerNameRefined} | {originForDispatch} to {destinationInput} | {deliveryStatus}");
    // shipmentsToday.AppendLine($"                                                               ");
    // shipmentsToday.AppendLine($"Scheduled           :                {scheduled}");
    // shipmentsToday.AppendLine($"In Transit          :                {inTransit}");
    // shipmentsToday.AppendLine($"Overdue             :                {overdue}");
    // shipmentsToday.AppendLine($"Delivered on Time   :                {deliveredOnTime}");
    // shipmentsToday.AppendLine($"Delivered Late      :                {deliveredLate}");
    // shipmentsToday.AppendLine($"Average trip time   :                {avgDays} {dayFormatForList}, {avgHours} {hoursFormatForList}, {avgMins} {minutesFormatForList}");

} while (answer.ToUpper() == "Y");


Console.WriteLine($"SHIPMENTS TODAY     :                {shipmentCounter}");
System.Console.WriteLine(shipmentsToday.ToString());
Console.WriteLine($"                  ");
Console.WriteLine($"Scheduled           :                {scheduled}");
Console.WriteLine($"In Transit          :                {inTransit}");
Console.WriteLine($"Overdue             :                {overdue}");
Console.WriteLine($"Delivered on Time   :                {deliveredOnTime}");
Console.WriteLine($"Delivered Late      :                {deliveredLate}");
Console.WriteLine($"Average trip time   :                {avgDays} {dayFormatForList}, {avgHours} {hoursFormatForList}, {avgMins} {minutesFormatForList}");
