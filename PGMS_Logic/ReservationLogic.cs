using PGMS_Data;

namespace PGMS_Logic
{
    public class ReservationLogic
    {
        private readonly ReservationSqlDataService _dataService = new ReservationSqlDataService();

        // Loaded from SQL. The form only ever sees the names; the IDs stay in this layer.
        private List<ServiceType> _serviceTypes = new List<ServiceType>();

        // Call once when the form opens. The form shows the message if it fails.
        public (bool Success, string Message) LoadServiceTypes()
        {
            try
            {
                _serviceTypes = _dataService.RetrieveAllServiceTypes();
                return (true, string.Empty);
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }

        public IReadOnlyList<string> GetServiceTypeNames()
        {
            return _serviceTypes.Select(s => s.ServiceName).ToList();
        }

        // The form calls this first before the confirmation prompt.
        public (bool IsValid, string Message) Validate(string petName, string parentName, string? serviceType, DateTime reservationDate)
        {
            if (string.IsNullOrWhiteSpace(petName))
                return (false, "Please enter your pet's name.");

            if (string.IsNullOrWhiteSpace(parentName))
                return (false, "Please enter your name.");

            if (string.IsNullOrWhiteSpace(serviceType) || !_serviceTypes.Any(s => s.ServiceName == serviceType))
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

            // Validate already confirmed this name exists, so First() is safe.
            ServiceType chosen = _serviceTypes.First(s => s.ServiceName == serviceType);

            var reservation = new Reservation
            {
                PetName = petName.Trim(),
                ReserveName = parentName.Trim(),
                ServiceTypeID = chosen.ServiceTypeID,
                ReservationDate = reservationDate.Date
            };

            bool saved = _dataService.AddReservation(reservation);

            return saved
                ? (true, "Your reservation has been saved.")
                : (false, "Something went wrong while saving your reservation.");
        }
    }
}