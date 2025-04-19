
namespace Kemet.BusinessLayer.BusinessServices
{
    public class DataAndTimeService
    {
        public static string GetTimeAgo(DateTime postDate)
        {
            var timeSpan =  DateTime.Now - postDate;
            Console.WriteLine(timeSpan);

            if (timeSpan.TotalDays >= 365)
                return $"from {Math.Floor(timeSpan.TotalDays / 365)} year";

            if (timeSpan.TotalDays >= 30)
                return $"from {Math.Floor(timeSpan.TotalDays / 30)} month";

            if (timeSpan.TotalDays >= 7)
                return $"from {Math.Floor(timeSpan.TotalDays / 7)} week";

            if (timeSpan.TotalHours >= 24)
                return $"from {Math.Floor(timeSpan.TotalDays)} day";

            if (timeSpan.TotalMinutes >= 60)
                return $"from {Math.Floor(timeSpan.TotalHours)} hour";

            if (timeSpan.TotalMinutes >= 1)
                return $"from {Math.Floor(timeSpan.TotalMinutes)} minute";

            return "Now";
        }

    }
}
