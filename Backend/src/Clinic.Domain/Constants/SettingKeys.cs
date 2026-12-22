using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Domain.Constants
{
    public class SettingKeys
    {
        public const string ConfirmationTimeoutMinutes = "ConfirmationTimeoutMinutes";
        public const string SlotStepMinutes = "SlotStepMinutes";
        public const string CancellationCutoffHours = "CancellationCutoffHours";
        public const string MinBookingLeadMinutes = "MinBookingLeadMinutes";
        public const string MaxActiveAppointmentsPerPhone = "MaxActiveAppointmentsPerPhone";
        public const string BookingHorizonDays = "BookingHorizonDays";
        public const string ClinicWhatsappNumber = "ClinicWhatsappNumber";
        public const string Currency = "Currency";
    }
}
