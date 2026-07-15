using System.ComponentModel.DataAnnotations;

namespace Manager.API.ViewModels{
    
    public class UpdateUserViewModel{
        [Required(ErrorMessage = "O id não pode ser vazio")]
        [Range(1, int.MaxValue, ErrorMessage = "o id não pode ser menor que 1")]
        public int Id { get; set;}
        [Required(ErrorMessage = "O nome não poder ser Nulo")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 caracteres")]
        [MaxLength(40, ErrorMessage = "O nome deve ter no máximo 40 caracteres")]
        public string Name { get; set; }

        [Required(ErrorMessage = "O nome não poder ser Nulo")]
        [MinLength(10, ErrorMessage = "O email deve ter no mínimo 10 caracteres")]
        [MaxLength(80, ErrorMessage = "O email deve ter no máximo 80 caracteres")]
        [RegularExpression(@"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$",
                        ErrorMessage = "o email informado não é válido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha não pode ser nula")]
        [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
        [MaxLength(40, ErrorMessage = "A senha deve ter no máximo 40 caracteres")]
        public string Password { get; set; }
    }
}