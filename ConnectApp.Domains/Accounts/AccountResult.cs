namespace ConnectApp.Domains.Accounts
{
    public class AccountResult
    {
        public AccountResult() { }
        public Guid Id { get; set; }
        public string CNPJ { get; set; }
        public string Name { get; set; } 
        public bool? Ativa { get; set; }
        public string? Type { get; set; } 
        public string? TemaPadrao { get; set; }
        public string? UrlLogo { get; set; }
        public string? UrlIcone { get; set; }
        public string? UrlImagemLogin { get; set; }
        public string? UrlImagemDashboard { get; set; }
        public DateTime? CreationDate { get; set; }
        public Guid? CreationUserId { get; set; }
        public string? CreationUserName { get; set; }
        public DateTime? ChangeDate { get; set; }
        public Guid? ChangeUserId { get; set; }
        public string? ChangeUserName { get; set; }
        public DateTime? ExclusionDate { get; set; }
        public Guid? ExclusionUserId { get; set; }
        public string? ExclusionUserName { get; set; }
        public bool RecordStatus { get; set; }

              
    }
}