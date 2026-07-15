using Manager.Services.DTO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Manager.Services.Interfaces{
    public interface IUserService{
        Task<UserDTO> Create(UserDTO userDTO);
        Task<UserDTO> Update(UserDTO userDTO);
        Task Remove(long id);
        Task<List<UserDTO>> Get();
        Task<List<UserDTO>> SearchByName(string name);
        Task<List<UserDTO>> SearchByEmail(string email);
        Task<UserDTO> GetByEmail(string email);
        Task RemoveAsync(long id);
        Task <UserDTO>Get(long id);
    }
}