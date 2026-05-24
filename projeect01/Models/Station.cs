using System;
using System.Collections.Generic;
using System.Text;

namespace projeect01.Models
{
    public class Station
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }

        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
