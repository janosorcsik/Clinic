namespace Clinic.DAL.Dtos
{
    public class UserWithRoleDto
    {
        public long UserId { get; set; }
        public string Password { get; set; }
        public RoleDto Role { get; set; }
    }
}
