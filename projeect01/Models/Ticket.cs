using System;
using System.Collections.Generic;
using System.Text;

namespace projeect01.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string PassengerName { get; set; }
        public decimal Price { get; set; }
        public DateTime TravelDate { get; set; }

        public int TrainId { get; set; }
        public Train Train { get; set; }

        public int StationId { get; set; }
        public Station Station { get; set; }
    }
}
