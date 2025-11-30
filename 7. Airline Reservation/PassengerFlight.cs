using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace _7.Airline_Reservation
{
    internal class PassengerFlight : Flight
    {
        public int PassengerCount { get; set; }

        public PassengerFlight(string flightNumber, int passengerCount) : base(flightNumber)
        { 
            PassengerCount = passengerCount;
        }

        public override string ShowDetails()
        {
            return base.ShowDetails() + $"Passengers: {PassengerCount}";
        }
    }
}
