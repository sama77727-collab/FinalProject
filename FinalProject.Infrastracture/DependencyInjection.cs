using FinalProject.Application.MessageServices.Commands;
using FinalProject.Application.MessageServices.Queries;
using FinalProject.Application.UserServices.Commands;
using FinalProject.Application.UserServices.Queries;
using FinalProject.Domain;
using FinalProject.Infrastracture.Messages;
using FinalProject.Infrastracture.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddMyItemServices(this IServiceCollection services)
        {
            services.AddTransient<IReceivedMessages, ReceivedMessages>();
            services.AddTransient<IRemovedMessages, RemovedMessages>();
            services.AddTransient<IRemoveMessage, RemoveMessage>();
            services.AddTransient<IRestoreMessage, RestoreMessage>();
            services.AddTransient<ISendMessage, SendMessage>();
            services.AddTransient<ISentMessages, SentMessages>();
            services.AddTransient<IGetMessage, GetMessage>();

            services.AddTransient<IEditUser, EditUser>();
            services.AddTransient<IGetUser, GetUser>();
            services.AddTransient<IlogInUser, logInUser>();
            services.AddTransient<IlogoutUser, logoutUser>();
            services.AddTransient<IRegisterUser, RegisterUser>();


            services.AddDbContext<Context>();

            services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<Context>()
                .AddDefaultTokenProviders();


            return services;
        }

        
    }
    
}