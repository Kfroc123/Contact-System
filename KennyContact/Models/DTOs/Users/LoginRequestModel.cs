namespace KennyContact.Models.DTOs.Users
{
    public class LoginRequestModel
    {

        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class LoginResponseModel : BaseResponse
    {
        public string UserName { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }

    }
}
