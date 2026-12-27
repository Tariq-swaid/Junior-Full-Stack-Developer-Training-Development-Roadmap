using Clinic.Application.Admin;
using Clinic.Application.Appointments;
using Clinic.Application.Auth;
using Clinic.Application.Availability;
using Clinic.Application.Catalog;
using Clinic.Application.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace Clinic.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRescheduleFlagService, RescheduleFlagService>();
        services.AddScoped<ICatalogAdminService, CatalogAdminService>();
        services.AddScoped<ITimeOffService, TimeOffService>();
        services.AddScoped<IStaffAdminService, StaffAdminService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IStaffAppointmentQueries, StaffAppointmentQueries>();
        services.AddScoped<IAppointmentExpirationService, AppointmentExpirationService>();
        return services;
    }
}