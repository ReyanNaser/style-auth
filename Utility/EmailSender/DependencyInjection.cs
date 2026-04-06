using Helpers.EmailSender;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailSenders
{
    public static class DependencyInjection
    {
        
        public static IServiceCollection AddEmailSender(this IServiceCollection services, IConfiguration configuration)
        {
           
            string senderEmail = Environment.GetEnvironmentVariable("EMAIL_USERNAME") ??"NA@NA.com";
            
            string senderPassword = Environment.GetEnvironmentVariable("EMAIL_PASSWORD") ?? "NA";
            
            string EmailHost = Environment.GetEnvironmentVariable("EMAIL_IMAP_HOST") ?? "NA";
            
            string EmailPort = Environment.GetEnvironmentVariable("EMAIL_IMAP_PORT") ?? "587";
            

            services.TryAddSingleton<IEmailService>(x => new EmailService(senderEmail, senderPassword, EmailHost, int.Parse(EmailPort)));
            Console.WriteLine($"[Info]----->{nameof(AddEmailSender)} service added");

            return services;
        }

        
    }
}
