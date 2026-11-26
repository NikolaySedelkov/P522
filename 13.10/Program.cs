using System;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace _13._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Connect("smtp.mail.ru", 465);
            smtpClient.Authenticate("kolya007xxx@mail.ru", "COKm0aZ7c3KZTpJptc8E");

            Console.WriteLine("IПочтальон");

            Console.Write("Укажите адрес отправки письма: ");
            string emailTo = Console.ReadLine();

            Console.Write("Введите письмо: ");
            string bodyText = Console.ReadLine();

            MimeMessage message = new MimeMessage();
            message.From.Add(new MailboxAddress("C#", "kolya007xxx@mail.ru"));
            message.To.Add(new MailboxAddress("Получатель", emailTo));
            message.Subject = "Письмо из программы";

            message.Body = new TextPart("plain")
            {
                Text = bodyText
            };

            smtpClient.Send(message);

            Console.WriteLine("Сообщение успешно отправлено!");


        }
    }
}
