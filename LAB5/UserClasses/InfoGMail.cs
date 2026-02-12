using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB5.UserClasses
{
    public class InfoGMail : InfoEmail
    {
        public InfoGMail(StringPair emailAdressTo, string subject, string body) : base(emailAdressTo, subject, body)

        {
            SmtpClientAdress = "smtp.gmail.com";
            EmailAdressFrom = new StringPair("почта@gmail.com", "Орлов Сергей Алексеевич");

            EmailPassword = "пароль";
            Port = 587;
        }
    }
}
