using System;
using System.Security.Cryptography;

class Program
{
    
    static void Main(string[] args)
    {
        //AIRPORT CREATION
        Airport slc = new Airport(
            "SLC",
            "Salt Lake City International Airport",
            "Salt Lake City"
        );

        Airport den = new Airport(
            "DEN",
            "Denver International Airport",
            "Denver"
        );

        Airport lax = new Airport(
            "LAX",
            "Los Angeles Internation Airport",
            "Los Angeles"
        );

        Airport ida = new Airport(
            "IDA",
            "Idaho Falls Regional Airport",
            "Idaho Falls"
        );

        Airport phx = new Airport(
            "PHX",
            "Phoenix Sky Harbor International Airport",
            "Phoenix"
        );

        //FLIGHT CREATION

        List<Flight> flights = new List<Flight>
        {
            new Flight("SK101", slc, den, new DateTime(2026, 12, 15, 8, 30, 0), 189m),
            new Flight("SK205", den, slc, new DateTime(2027, 1, 5, 10, 15, 0), 119m),
            new Flight("LM206", den, lax, new DateTime(2027, 2, 20, 12, 0, 0), 299m),
            new Flight("EL501", den, ida, new DateTime(2027, 1, 15, 16, 30, 0), 249m),
            new Flight("VK206", lax, phx, new DateTime(2027, 4, 12, 12, 0, 0), 315m)
        };

        //PASSENGER
        List<Passenger> passengers = new List<Passenger>();
        List<Reservation> reservations = new List<Reservation>();

        //CREATE AIRLINE SYS
        AirlineSystem airlineSystem = new AirlineSystem(
            flights,
            passengers,
            reservations
        );

        airlineSystem.run();


        
    }
}