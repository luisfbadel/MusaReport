using MusaReport.Domain.Enums;

namespace MusaReport.Presentation.Common;

public static class EnumSpanishExtensions
{
    public static string ToSpanish(this PaymentMethod m) => m switch
    {
        PaymentMethod.Cash => "Efectivo",
        PaymentMethod.Card => "Tarjeta",
        PaymentMethod.NequiTransfer => "Transferencia Nequi",
        PaymentMethod.BancolombiaTransfer => "Transferencia Bancolombia",
        _ => m.ToString()
    };

    public static string ToSpanish(this BookingSource s) => s switch
    {
        BookingSource.NoAppointment => "Sin cita",
        BookingSource.WhatsApp => "WhatsApp",
        BookingSource.Instagram => "Instagram",
        BookingSource.PlaniApp => "PlaniApp",
        _ => s.ToString()
    };
}