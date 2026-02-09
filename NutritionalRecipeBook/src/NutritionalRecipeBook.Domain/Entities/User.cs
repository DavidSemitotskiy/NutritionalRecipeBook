using Microsoft.AspNetCore.Identity;
using NutritionalRecipeBook.Domain.Interfaces;

namespace NutritionalRecipeBook.Domain.Entities
{
    public class User : IdentityUser<int>, IBaseEntity
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime RegistrationDate { get; set; }

        public DateTime LastLogin { get; set; }
    }
}