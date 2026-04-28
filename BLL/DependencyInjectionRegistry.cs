using BLL.Implementations;
using BLL.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace BLL
{
    public static class DependencyInjectionRegistry
    {
        public static void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped(typeof(IEntitiesService<,>), typeof(EntitiesService<,>));
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IEventService,EventService>();
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<IParticipantService, ParticipantService>();
        }
    }
}
