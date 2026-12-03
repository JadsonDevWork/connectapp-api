namespace ConnectApp.Domains.Users.Results
{
    public class UserResultList
    {

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string AccessKey { get; set; } = string.Empty;
        public string? Note { get; set; }


        public static UserResultList ResultUserSimple(User user)
        {
            return new UserResultList
            {
                Id = user.Id,
                Name = user.Name,
                CPF = user.CPF ?? string.Empty,
                AccessKey = user.AccessKey,
                Note = user.Note
            };
        }

        public static IList<UserResultList> ResultUserListSimple(IList<User>? users)
        {

            if (users == null)
                return [];
            return [.. users.Select(user => ResultUserSimple(user))];

        }
    }
}
