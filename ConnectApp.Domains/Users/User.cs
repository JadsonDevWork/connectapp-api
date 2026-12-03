using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;
using Microsoft.AspNetCore.Http;

namespace ConnectApp.Domains.Users
{
    public partial class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int Code { get; set; }
        public string Name { get; set; } 
        public string? CPF { get; set; }
        public string AccessKey { get; set; }
        public string Password { get; set; } 
        public IList<string> Roles { get; set; } = [];
        public IList<Phone> Phones { get; set; } = [];
        public IList<Address> Addresses { get; set; } = [];
        public IList<Email> Emails { get; set; } = [];
        public int? TypeCode { get; set; }
        public string? TypeName { get; set; }
        public int? ProfileCode { get; set; }
        public string? ProfileName { get; set; }
        public int? StatusCode { get; set; }
        public string? StatusName { get; set; }
        public DateTime? LastAccess { get; set; }
        public int? AccessCount { get; set; }
        public string? Avatar { get; set; }
        public bool RecordStatus { get; set; }
        public string? Note { get; set; }


        //public Guid? BrokerId { get; set; } 

        // Audit
        public Guid AccountId { get; set; }
        public string AccountName { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public Guid CreationUserId { get; set; }
        public string CreationUserName { get; set; }
        public DateTime? ChangeDate { get; set; }
        public Guid? ChangeUserId { get; set; } 
        public string? ChangeUserName { get; set; }
        public DateTime? ExclusionDate { get; set; } 
        public Guid? ExclusionUserId { get; set; } 
        public string? ExclusionUserName { get; set; }
        
    }
    public class UploadAvatarDto
    {
        public int UsuarioId { get; set; }
        public IFormFile Arquivo { get; set; } // Interface oficial da Microsoft para uploads
    }

}
