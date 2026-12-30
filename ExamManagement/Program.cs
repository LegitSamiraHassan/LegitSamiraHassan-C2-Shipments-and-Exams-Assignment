using System.Globalization;

System.Console.Write("Exam title :");
string examTitle = Console.ReadLine();

System.Console.Write("Exam date in Germany : ");
string germanyDateInput = Console.ReadLine();
bool isDateInput = DateOnly.TryParse(germanyDateInput, out DateOnly germanyDateResult);

System.Console.Write("Exam time in Germany : ");
string germanyTimeInput = Console.ReadLine();
bool isGermanyTimeInput = TimeOnly.TryParse(germanyTimeInput, out TimeOnly germanyTimeResult);

System.Console.Write("Duration in minutes (1-480) : ");
string durationInput = Console.ReadLine();
bool isExamDuration = TimeSpan.TryParse(durationInput, out TimeSpan examDuration);

TimeZoneInfo germanyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

bool germanyDateTime = DateTime.TryParse($"{germanyDateResult} {germanyTimeResult}", out DateTime germanyDateTimeResult);
TimeOnly germanyExamStart = TimeOnly.FromDateTime(germanyDateTimeResult);
TimeOnly germanyExamEnd = germanyExamStart.Add(examDuration);

DateTime germanyTimeToUTC = TimeZoneInfo.ConvertTimeToUtc(germanyDateTimeResult, germanyTimeZone);
TimeOnly examStartUTC = TimeOnly.FromDateTime(germanyTimeToUTC);
TimeOnly examEndUTC = examStartUTC.Add(examDuration);
TimeOnly loginOpen = examStartUTC.AddMinutes(-30);
TimeOnly loginClose = examStartUTC.AddMinutes(15);


if (string.IsNullOrWhiteSpace(examTitle))
{
    System.Console.WriteLine("Title cannot be empty.");
}
if (examDuration < TimeSpan.FromMinutes(1) && examDuration > TimeSpan.FromMinutes(480))
{
    System.Console.WriteLine("Invalid duration");
}

if (germanyTimeZone.IsInvalidTime(germanyDateTimeResult))
{
    System.Console.WriteLine(" This time does not exist. Enter another time.");
}
else if (germanyTimeZone.IsAmbiguousTime(germanyDateTimeResult))
{
    System.Console.WriteLine(" This time happens twice. Enter another time");
}
bool isValidExamDateTime = DateTime.TryParseExact(germanyDateInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTimeParsed);
if (!isValidExamDateTime)
{
    System.Console.WriteLine("Invalid date or time");
}

System.Console.WriteLine($"Exam title : {examTitle}");
System.Console.WriteLine($"Germany : {germanyDateResult} {germanyExamStart} to {germanyDateResult} {germanyExamEnd}");
System.Console.WriteLine($"UTC :  {germanyTimeToUTC} to {germanyTimeToUTC}");
System.Console.WriteLine($"Login opens : {loginOpen}");
System.Console.WriteLine($"Login closes :  {loginClose}");

System.Console.Write("Enter your answers (a,b,c,d) : ");
string answers = Console.ReadLine().Trim().ToUpper();
bool isValidAnswer = default;

foreach (char c in answers)
{
    if (char.IsDigit(c))
    {
        isValidAnswer = false;
    }
}
int questionsLength = 0;
for (int i = 0; i <= answers.Length; i++)
{
    questionsLength++;
}

if (string.IsNullOrWhiteSpace(answers) || !isValidAnswer)
{
    System.Console.WriteLine("Invalid answer key. Use the letters A to D only");
}