using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Services_Domin.DTO;

namespace User_Services_Domin.Validator
{
    public class UserDTOValidator :AbstractValidator<AddUserDTO>
    {
        public UserDTOValidator()
        {
            RuleFor(x => x.name).NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.email).NotEmpty().WithMessage("Email is required").EmailAddress().WithMessage("Invalid email format");
            RuleFor(x => x.phone).NotEmpty().WithMessage("Phone number is required").Matches(@"^\d{10}$").WithMessage("Phone number must be 10 digits");
            RuleFor(x => x.passowrd).NotEmpty().WithMessage("Password is required").MinimumLength(6).WithMessage("Password must be at least 6 characters long");
            RuleFor(x => x.roleId).NotEmpty().WithMessage("Role ID is required");
        }
    }
}
