using System.Globalization;
using PGMS_Data;

namespace PGMS_Logic
{
    public class ReservationLogic
    {
        private readonly ReservationJsonDataService _dataService = new ReservationJsonDataService();

        private static readonly string[] _serviceTypes =
        {
            "Bath & Blowdry",
            "Full Grooming Package",
            "Basic Hygiene Groom",
            "Haircut / Trim Services",
            "Dematting Service",
            "Additional Services"
        };

        public IReadOnlyList<string> GetServiceTypes()
        {
            return _serviceTypes;
        }

        // The form calls this first before the confirmation prompt.
        public (bool IsValid, string Message) Validate(string petName, string parentName, string? serviceType, DateTime reservationDate)
        {
            if (string.IsNullOrWhiteSpace(petName))
                return (false, "Please enter your pet's name.");

            if (string.IsNullOrWhiteSpace(parentName))
                return (false, "Please enter your name.");

            if (string.IsNullOrWhiteSpace(serviceType) || !_serviceTypes.Contains(serviceType))
                return (false, "Please choose a grooming service.");

            if (reservationDate.Date < DateTime.Today)
                return (false, "The reservation date cannot be in the past.");

            return (true, string.Empty);
        }

        // Validates again, then saves. Returns a message the form can show as-is.
        public (bool Success, string Message) SubmitReservation(string petName, string parentName, string? serviceType, DateTime reservationDate)
        {
            var check = Validate(petName, parentName, serviceType, reservationDate);
            if (!check.IsValid)
                return (false, check.Message);

            var reservation = new Reservation
            {
                PetName = petName.Trim(),
                ReserveName = parentName.Trim(),
                ServiceType = serviceType!,
                ReservationDate = reservationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            };

            bool saved = _dataService.AddReservation(reservation);

            return saved
                ? (true, "Your reservation has been saved.")
                : (false, "Something went wrong while saving your reservation.");
        }
    }
}