using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketSystem
{
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, is3D ? price + 30m : price)
        {
            Is3D = is3D;
        }

        public override string ToString()
        {
            string is3DStr = Is3D ? "Yes" : "No";
            return $"{base.ToString()} | IMAX 3D: {is3DStr}";
        }
    }
}