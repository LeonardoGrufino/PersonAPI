using Microsoft.AspNetCore.Identity;

namespace Person.Models
{
    public class PersonModel
    {
        public PersonModel(string name, string password, string cpf)
        {
            Id = Guid.NewGuid();
            Name = name;
            password = password;
            cpf = cpf;
        }

        public Guid Id { get; init; }

        public string Name { get; private set; }

        public string password { get; private set; }

        public string? cpf { get; private set; }


        public void Changename(string name)
        {
            Name = name;
        }

        public void Changepassword(string password)
        {
            password = password;
        }

        public void ChangeCPF(int cpf)
        {
            cpf = cpf;
        }

        public void SetInactive()
        { 
            Name = "desativado";
            password = "desativado";
            cpf = 0;
        }

    }
}
