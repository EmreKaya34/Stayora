namespace MYAcademy_AirbnbProject.Dtos.AdminDtos
{
    public class ResultAdminDto
    {
        public string AdminId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}
