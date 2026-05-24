using System;
using System.Collections.Generic;
using System.Text;

namespace projeect01.Models
{
    public class Train
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int Capacity { get; set; }

        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
