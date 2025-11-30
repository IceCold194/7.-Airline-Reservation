using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.Airline_Reservation
{
    internal class Flight
    {
        public string FlightNumber { get; set; }

        public Flight(string flightNumber) 
        {
            FlightNumber = flightNumber;
        }

        public virtual string ShowDetails()
        {
            return $"Flight No: {FlightNumber}\n";
        }
    }
}
