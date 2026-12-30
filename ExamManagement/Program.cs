using System.Globalization;
using System.Reflection.Metadata;
using System.Text;
string examTitle0 = string.Empty;
DateOnly germanyDateResult0 = default;
TimeOnly germanyTimeResult0 = default;
TimeOnly examStartUTC = default;
TimeOnly examEndUTC = default;
TimeOnly loginOpen = default;
TimeOnly loginClose = default;
DateOnly utcDate = default;
bool examStartDateTimeUTC = default;
bool examEndDateTimeUTC = default;
DateTime examStartDateTimeUTCRes = default;
DateTime examEndDateTimeUTCRes = default;
TimeSpan examDuration0 = default;
DateTime germanyTimeToUTC0 = default;
DateTime germanyDateTimeResult0 = default;
string germanyDateInput0 = string.Empty;

TimeZoneInfo germanyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

bool isTrue1 = false;
while (!isTrue1)
{
    System.Console.Write("Exam title :");
    string examTitle = Console.ReadLine();
    examTitle0 = examTitle;

    if (string.IsNullOrWhiteSpace(examTitle))
    {
        System.Console.WriteLine("Title cannot be empty.");
    }
    else
    {
        isTrue1 = true;
    }
}

bool isTrueDate = false;
while (!isTrueDate)
{
    System.Console.Write("Exam date in Germany : ");
    string germanyDateInput = Console.ReadLine();
    germanyDateInput0 = germanyDateInput;
    bool isDateInput = DateOnly.TryParse(germanyDateInput, out DateOnly germanyDateResult);
    germanyDateResult0 = germanyDateResult;

    if (!isDateInput)
    {
        System.Console.WriteLine("Invalid date or time");
    }
    else
    {
        isTrueDate = true;
    }
}

bool isTrueTime = false;
while (!isTrueTime)
{
    System.Console.Write("Exam time in Germany : ");
    string germanyTimeInput = Console.ReadLine();
    bool isGermanyTimeInput = TimeOnly.TryParse(germanyTimeInput, out TimeOnly germanyTimeResult);
    germanyTimeResult0 = germanyTimeResult;

    bool germanyDateTime = DateTime.TryParse($"{germanyDateResult0} {germanyTimeResult0}", out DateTime germanyDateTimeResult);
    germanyDateTimeResult0 = germanyDateTimeResult;

    bool isValidExamDateTime = DateTime.TryParseExact(germanyDateInput0, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTimeParsed);
    if (!isValidExamDateTime && !isGermanyTimeInput)
    {
        System.Console.WriteLine("Invalid date or time");
    }
    else if (germanyTimeZone.IsInvalidTime(germanyDateTimeResult))
    {
        System.Console.WriteLine(" This time does not exist. Enter another time.");
    }
    else if (germanyTimeZone.IsAmbiguousTime(germanyDateTimeResult))
    {
        System.Console.WriteLine(" This time happens twice. Enter another time");
    }
    else
    {
        isTrueTime = true;
    }
}

bool isTrueDuration = false;
while (!isTrueDuration)
{
    System.Console.Write("Duration in minutes (1-480) : ");
    string durationInput = Console.ReadLine();
    bool isExamDuration = int.TryParse(durationInput, out int examDuration);
    examDuration0 = TimeSpan.FromMinutes(examDuration);

    if (examDuration0 < TimeSpan.FromMinutes(1) && examDuration0 > TimeSpan.FromMinutes(480))
    {
        System.Console.WriteLine("Invalid duration");
    }
    else
    {
        isTrueDuration = true;
    }
}

TimeOnly germanyExamStart = TimeOnly.FromDateTime(germanyDateTimeResult0);
TimeOnly germanyExamEnd = germanyExamStart.Add(examDuration0);
DateTime germanyTimeToUTC = TimeZoneInfo.ConvertTimeToUtc(germanyDateTimeResult0, germanyTimeZone);
germanyTimeToUTC0 = germanyTimeToUTC;
examStartUTC = TimeOnly.FromDateTime(germanyTimeToUTC);
examEndUTC = examStartUTC.Add(examDuration0);
loginOpen = examStartUTC.AddMinutes(-30);
loginClose = examStartUTC.AddMinutes(15);
utcDate = DateOnly.FromDateTime(germanyTimeToUTC);

examStartDateTimeUTC = DateTime.TryParse($"{utcDate} {examStartUTC}", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime examStartDateTimeUTCResult);
examEndDateTimeUTC = DateTime.TryParse($"{utcDate} {examEndUTC}", CultureInfo.InvariantCulture, out DateTime examEndDateTimeUTCResult);
examStartDateTimeUTCRes = examStartDateTimeUTCResult;
examEndDateTimeUTCRes = examEndDateTimeUTCResult;

System.Console.WriteLine($"Exam title : {examTitle0}");
System.Console.WriteLine($"Germany : {germanyDateResult0} {germanyExamStart} to {germanyDateResult0} {germanyExamEnd}");
System.Console.WriteLine($"UTC :  {germanyTimeToUTC0} to {examEndUTC}");
System.Console.WriteLine($"Login opens : {loginOpen}  UTC ");
System.Console.WriteLine($"Login closes :  {loginClose}   UTC");


string answers0 = string.Empty;
bool isValidAnswer0 = default;
int questionsLength0 = 0;

bool isTrue2 = false;
while (!isTrue2)
{
    System.Console.Write("Enter your answers (a,b,c,d) : ");
    string answers = Console.ReadLine().Trim().ToUpper().Replace(" ", "");
    bool isValidAnswer = true;

    foreach (char c in answers)
    {
        if (char.IsDigit(c) || c != 'A' || c != 'B' || c != 'C' || c != 'D')
        {
            isValidAnswer = false;
        }
    }
    isValidAnswer0 = isValidAnswer;

    int questionsLength = 0;
    questionsLength0 = questionsLength;
    for (int i = 0; i <= answers.Length; i++)
    {
        questionsLength++;
    }
    questionsLength0 = questionsLength;

    if (string.IsNullOrWhiteSpace(answers) && !isValidAnswer)
    {
        System.Console.WriteLine("Invalid answer key. Use the letters A to D");
    }
    else
    {
        isTrue2 = true;
    }
    answers0 = answers;
}

bool isNewStudent = false;

string firstName0 = string.Empty;
string lastName0 = string.Empty;
bool isTrueFirstName = false;
while (!isNewStudent)
{
    while (!isTrueFirstName)
    {
        System.Console.Write("First name : ");
        string firstName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());
        firstName0 = firstName;

        bool isValidName = true;
        foreach (char c in firstName)
        {
            if (char.IsDigit(c))
            {
                isValidName = false;
            }
        }

        if (!isValidName)
        {
            System.Console.WriteLine("Invalid name. Enter first and last name, letters only.");
        }
        else
        {
            isTrueFirstName = true;
        }
    }

    bool isTrueLastName = false;

    while (!isTrueLastName)
    {
        System.Console.Write("Last name : ");
        string lastName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLower());
        lastName0 = lastName;

        bool isValidName = true;
        foreach (char k in lastName)
        {
            if (char.IsDigit(k))
            {
                isValidName = false;
            }
        }

        if (!isValidName)
        {
            System.Console.WriteLine("Invalid name. Enter first and last name, letters only.");
        }
        else
        {
            isTrueLastName = true;
        }
    }

    StringBuilder studentName = new();
    StringBuilder studentNameForamtted = studentName.AppendJoin(" ", firstName0, lastName0);
    string studentLocation = default;


    bool isTrueLocation = false;
    while (!isTrueLocation)
    {
        System.Console.Write("Enter location (1 to 4) : ");
        string locationInput = Console.ReadLine();
        bool locationNum = int.TryParse(locationInput, out int locationNumRes);

        if (locationNumRes is not (1 or 2 or 3 or 4))
        {
            System.Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
        }
        else if (locationInput == "1")
        {
            studentLocation = "Europe/Berlin";
            isTrueLocation = true;
        }
        else if (locationInput == "2")
        {
            studentLocation = "Africa/Cairo";
            isTrueLocation = true;
        }
        else if (locationInput == "3")
        {
            studentLocation = "Asia/Dubai";
            isTrueLocation = true;
        }
        else if (locationInput == "4")
        {
            studentLocation = "America/New_York";
            isTrueLocation = true;
        }
    }

    TimeZoneInfo stuLocationTimeZone = TimeZoneInfo.FindSystemTimeZoneById(studentLocation);

    DateTime UtcToStudentTime = TimeZoneInfo.ConvertTimeFromUtc(germanyTimeToUTC0, stuLocationTimeZone);

    DateTime examStartAtLocation = TimeZoneInfo.ConvertTimeFromUtc(examStartDateTimeUTCRes, stuLocationTimeZone);
    DateTime examEndAtLocation = TimeZoneInfo.ConvertTimeFromUtc(examEndDateTimeUTCRes, stuLocationTimeZone);

    TimeOnly examTimeStartAtLoc = TimeOnly.FromDateTime(examStartAtLocation);
    TimeOnly examTimeEndAtLoc = TimeOnly.FromDateTime(examEndAtLocation);

    System.Console.WriteLine($"Local exam start : {examTimeStartAtLoc}");
    System.Console.WriteLine($"Local exam end   : {examTimeEndAtLoc}");

    bool isTrueStuTime = false;
    string stuTimeInput = string.Empty;
    TimeOnly exactStuTime0 = default;
    bool isValidStuTime = false;
    DateOnly stuDate = default;
    DateTime stuDateTime = default;


    while (!isTrueStuTime)
    {
        System.Console.Write($"Login time (local) : ");
        stuTimeInput = Console.ReadLine();
        isValidStuTime = TimeOnly.TryParseExact(stuTimeInput, "HH:mm", out TimeOnly exactStuTime);
        exactStuTime0 = exactStuTime;
        stuDate = DateOnly.FromDateTime(germanyTimeToUTC);

        stuDateTime = stuDate.ToDateTime(exactStuTime);

        if (stuLocationTimeZone.IsInvalidTime(stuDateTime))
        {
            System.Console.WriteLine("This time does not exist. Enter another time");
        }
        else if (stuLocationTimeZone.IsAmbiguousTime(stuDateTime))
        {
            System.Console.WriteLine(" This time happens twice. Enter another time");
        }
        else if (!isValidStuTime)
        {
            System.Console.WriteLine("Invalid date or time.");
        }
        else
        {
            isTrueStuTime = true;
        }
    }

    TimeOnly loginOpenStudentLocal = examTimeStartAtLoc.AddMinutes(-30);
    TimeOnly loginCloseStudentLocal = examTimeStartAtLoc.AddMinutes(15);
    string decision = default;
    TimeSpan examDurationLeft = default;

    if (exactStuTime0 < loginOpenStudentLocal)
    {
        decision = "Rejected: too early";
    }
    else if (exactStuTime0 < examTimeStartAtLoc)
    {
        decision = "Accepted, wait 20 minutes";
        examDurationLeft = examDuration0;
    }
    else if (exactStuTime0 == examTimeStartAtLoc)
    {
        decision = "Accepted on time";
        examDurationLeft = examDuration0;

    }
    else if (exactStuTime0 > examTimeStartAtLoc && exactStuTime0 < loginCloseStudentLocal)
    {
        decision = "Accepted late by 10 minutes";
        examDurationLeft = examDuration0 - TimeSpan.FromMinutes(10);

    }
    else if (exactStuTime0 > loginCloseStudentLocal || exactStuTime0 > examTimeEndAtLoc)
    {
        decision = "Rejected: too late";
    }

    System.Console.WriteLine(decision);

    string studentAnswers = default;
    if (decision == "Rejected: too late" || decision == "Rejected: too early")
    {
        isNewStudent = true;
    }
    else
    {
        System.Console.WriteLine($"Available exam time : {examDurationLeft} Minutes");



        bool isTrue4 = false;
        bool isValidStudentAnswer = default;
        bool isTrue3 = false;
        while (!isTrue3)
        {
            bool isTrueSubTime = false;
            while (!isTrueSubTime)
            {
                System.Console.Write("Submission time (local) : ");
                string subTimeInput = Console.ReadLine();
                bool subTime = TimeOnly.TryParse(subTimeInput, out TimeOnly subTimeRes);

                if (subTimeRes > exactStuTime0 && subTimeRes > examTimeEndAtLoc)
                {
                    System.Console.WriteLine("Submission rejected: outside the allowed time");
                }
                else if (!subTime)
                {
                    System.Console.WriteLine("Invalid date or time.");
                }
                else
                {
                    isTrueSubTime = true;
                }
            }

            System.Console.Write("Enter your answers, for blank space enter '-' : ");
            studentAnswers = Console.ReadLine().Trim().ToUpper().Replace(" ", "");

            foreach (char c in studentAnswers)
            {
                if (char.IsDigit(c) || c != 'A' || c != 'B' || c != 'C' || c != 'D')
                {
                    isValidStudentAnswer = false;
                }
            }


            int studentAnswersLength = 0;
            for (int i = 0; i <= studentAnswers.Length; i++)
            {
                studentAnswersLength++;
            }

            if (string.IsNullOrWhiteSpace(studentAnswers) && !isValidStudentAnswer)
            {
                System.Console.WriteLine("Invalid answers. Use the letters A to D");
            }
            else if (studentAnswersLength != questionsLength0)
            {
                System.Console.WriteLine("Please answer all questions, for skipped questions use '-'");
            }
            else
            {
                isTrue3 = true;
            }

        }
    }
    isNewStudent = true;
    StringBuilder correctMarkingLine = new();
    StringBuilder wrongMarkingLine = new();
    for (int i = 0; i <= questionsLength0; i++)
    {
        if (studentAnswers[i] == answers0[i])
        {
            correctMarkingLine.Append('+');
        }
        else if (studentAnswers[i] != answers0[i])
        {
            wrongMarkingLine.Append('x');
        }
    }
    decimal score = (correctMarkingLine.Length / questionsLength0) * 100;
    string grade;

    if (score >= 90)
    {
        grade = "Exellent";
    }
    else if (score >= 80 && score < 90)
    {
        grade = "Very Good";
    }
    else if (score >= 70 && score < 80)
    {
        grade = "Good";
    }
    else if (score >= 60 && score < 70)
    {
        grade = "Pass";
    }
    else if (score < 60)
    {
        grade = "Fail";
    }
}