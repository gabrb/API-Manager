using Manager.API.ViewModels;

namespace Manager.API.Utillities{
    public static class Responses{
        
        public static ResultViewModel ApplicationErrorMessage(){
            
            return new ResultViewModel{
                Message = "Ocorreu algum erro interno na aplicação, por favor tente novamente",
                Success = false,
                Data = null
            };
        }

        public static ResultViewModel DomainErrorMessage(string message){
            
            return new ResultViewModel{
                Message = message,
                Success = false,
                Data = null
            };
        }

        public static ResultViewModel DomainErrorMessage(string message, IReadOnlyCollection<string> errors){
            
            return new ResultViewModel{
                Message = message,
                Success = false,
                Data = errors
            };
        }

        public static ResultViewModel UnauthorizedErrorMessage(){
            
            return new ResultViewModel{
                Message = "Senha ou email errados!",
                Success = false,
                Data = null
            };
        }
    }
}