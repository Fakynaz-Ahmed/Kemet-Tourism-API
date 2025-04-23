namespace Kemet_Final_Project.DTOs
{
    public class ProjectReadDTO
    {
        public int Id { get; set; }
        public string? Images { get; set; }
        public string? Description { get; set; }
        public DateTime UploadDate { get; set; }
        public string ProviderName { get; set; }
    }
}
