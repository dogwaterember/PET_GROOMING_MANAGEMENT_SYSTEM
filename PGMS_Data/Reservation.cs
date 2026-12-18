using System;
using System.Collections.Generic;
using System.Text;

namespace PGMS_Data
{
    public class Reservation
    {
        public int ReservationID { get; set; }
        public string ReserveName { get; set; } = string.Empty;
        public string PetName { get; set; } = string.Empty;
        public int ServiceTypeID { get; set; }
        public string ServiceName { get; set; } = string.Empty; // display only, filled when reading
        public DateTime ReservationDate { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
