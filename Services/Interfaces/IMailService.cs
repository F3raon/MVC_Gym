using MVC_Gym.MailHelpers;

namespace MVC_Gym.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
