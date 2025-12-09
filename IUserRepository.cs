using MYSC.Models;

namespace MYSC
{
    public interface IUserRepository
    {
        UserDTO GetUser(UserModel userModel);
    }
}
