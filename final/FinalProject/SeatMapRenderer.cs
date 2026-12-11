
public class SeatMapRenderer
{
    public void DisplaySeatMap(Flight flight)
    {
        Console.WriteLine("\n===== AIRCRAFT SEAT MAP =====");
        Console.WriteLine("        A    B    C       D    E    F");
        Console.WriteLine("             FRONT");

        for (int row = 1; row <= 10; row++)
        {
            Console.Write($"{row,3}   ");

            for (char column = 'A'; column <= 'F'; column++)
            {
                string seatNumber = $"{row}{column}";
                Seat? seat = flight.GetSeat(seatNumber);

                if (seat != null)
                {
                    
                    if (seat.IsAvailable())
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }

                    Console.Write($"[{seatNumber,3}]");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write("[---]");
                }

                if (column == 'C')
                {
                    Console.Write("   ");
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("GREEN = Available   ");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("RED = Reserved");

        Console.ResetColor();
    }
}