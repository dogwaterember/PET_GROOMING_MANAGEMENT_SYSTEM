using PGMS_Data;

namespace PGMS_Logic
{
    public class ReservationLogic
    {
        private readonly ReservationDataService _dataService = new ReservationDataService();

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

        // Admin: status workflow

        public const string StatusPending = "Pending";
        public const string StatusConfirmed = "Confirmed";
        public const string StatusCompleted = "Completed";
        public const string StatusCancelled = "Cancelled";

        // The whole workflow in one place. Edit here to change the rules.
        private static readonly Dictionary<string, string[]> _allowedTransitions = new()
        {
            { StatusPending,   new[] { StatusConfirmed, StatusCancelled } },
            { StatusConfirmed, new[] { StatusCompleted, StatusCancelled } },
            { StatusCompleted, Array.Empty<string>() },
            { StatusCancelled, Array.Empty<string>() }
        };

        // Feeds the admin grid. Same (Success, Message) style as LoadServiceTypes.
        public (bool Success, string Message, List<Reservation> Reservations) GetAllReservations()
        {
            try
            {
                var list = _dataService.RetrieveAllReservations();
                return (true, string.Empty, list);
            }
            catch (Exception)
            {
                return (false, "Could not load reservations from the database.", new List<Reservation>());
            }
        }

        // The form uses this to enable only the valid buttons.
        public IReadOnlyList<string> GetAllowedNextStatuses(string currentStatus)
        {
            return _allowedTransitions.TryGetValue(currentStatus, out var next)
                ? next
                : Array.Empty<string>();
        }

        // Checks the reservation exists and the change is allowed, then saves.
        public (bool Success, string Message) ChangeStatus(int reservationId, string newStatus)
        {
            try
            {
                string? current = _dataService.RetrieveStatus(reservationId);

                if (current == null)
                    return (false, "That reservation no longer exists.");

                if (!GetAllowedNextStatuses(current).Contains(newStatus))
                    return (false, $"A {current} reservation cannot be changed to {newStatus}.");

                bool saved = _dataService.UpdateStatus(reservationId, newStatus);

                return saved
                    ? (true, $"Reservation marked as {newStatus}.")
                    : (false, "Something went wrong while updating the reservation.");
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }

        // Filtering

        public const string FilterAll = "All";

        // The filter dropdown's items, so the Form never hardcodes status names.
        public IReadOnlyList<string> GetStatusFilterOptions()
        {
            return new[] { FilterAll, StatusPending, StatusConfirmed, StatusCompleted, StatusCancelled };
        }

        // Returns a new list; the original stays untouched.
        public List<Reservation> FilterByStatus(List<Reservation> reservations, string filter)
        {
            if (filter == FilterAll)
                return reservations.ToList();

            return reservations.Where(r => r.Status == filter).ToList();
        }
    }
}