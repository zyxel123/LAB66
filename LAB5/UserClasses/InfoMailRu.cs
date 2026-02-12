using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB5.UserClasses
{
    internal class InfoMailRu : InfoEmail
    {
        public InfoMailRu(StringPair emailAdressTo, string subject, string body) : base(emailAdressTo, subject, body)
        {
            SmtpClientAdress = "smtp.mail.ru";
            EmailAdressFrom = new StringPair("fortnite198555@mail.ru", "Орлов Сергей Алексеевич");

            EmailPassword = "XcKX8DYRjOlkgSBnDQhQ";
            Port = -1;
        }
    }
}
