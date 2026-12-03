using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Results;

namespace ConnectApp.Domains.Users.Mapper
{
    public static class AddressResultMapper
    {
        public static AddressResult ToResult(Address address)
        {
            return new AddressResult
            {
                Id = address.Id,
                EnderecoCompleto = address.EnderecoCompleto,
                Type = address.Type,
                Street = address.Street,
                Number = address.Number,
                Complement = address.Complement,
                District = address.District,
                City = address.City,
                State = address.State,
                ZipCode = address.ZipCode,
                Country = address.Country,
                IsPrimary = address.IsPrimary
            };
        }
    }
}

