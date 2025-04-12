namespace Kemet_Final_Project.DTOs
{
    public class GeneralResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T ?Data { get; set; }
        public IEnumerable<string>? Errors { get; set; }

    }
}

