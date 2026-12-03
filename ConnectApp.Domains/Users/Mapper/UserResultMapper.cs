using ConnectApp.Domains.Users.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.Mapper
{
    public static class UserResultMapper
    {
        //public static UserResult ToResult(User user)
        //{
        //    return new UserResult
        //    {
        //        Id = user.Id,
        //        Name = user.Name,
        //        CPF = user.CPF,
        //        AccessKey = user.AccessKey,
        //        Phones = user.Phones.Select(p => new PhoneResult
        //        {
        //            Id = p.Id,
        //            DDD = p.DDD,
        //            Number = p.Number,
        //            IsPrimary = (bool)p.IsPrimary,
        //            IsWhatsApp = (bool)p.IsWhatsApp,
        //            Note = p.Note
        //        }).ToList(),
        //        Emails = user.Emails?.Select(e => new EmailResult
        //        {
        //            Id = e.Id,
        //            EmailAddress = e.EmailAddress,
        //            IsPrimary = e.IsPrimary,
        //            Note = e.Note
        //        }).ToList(),
        //        Addresses = user.Addresses?.Select(a => new AddressResult
        //        {
        //            Id = a.Id,
        //            Type = a.Type,
        //            Street = a.Street,
        //            Number = a.Number,
        //            Complement = a.Complement,
        //            District = a.District,
        //            City = a.City,
        //            State = a.State,
        //            ZipCode = a.ZipCode,
        //            Country = a.Country,
        //            IsPrimary = a.IsPrimary
        //        }).ToList(),
        //        Roles = user.Roles,
        //        Avatar = user.Avatar,
        //        Note = user.Note,
        //        //CreatedAt = user.CreatedAt,
        //        //UpdatedAt = user.UpdatedAt
        //    };
        //}
    }
}
