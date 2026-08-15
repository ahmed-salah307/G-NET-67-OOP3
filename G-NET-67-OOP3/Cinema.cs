using System;
using System.Collections.Generic;
using System.Text;



namespace MovieTicketSystem
{
    public class Cinema
    {
        public string CinemaName { get; set; }
        private Projector projector;
        private Ticket[] tickets = new Ticket[20];
        private int ticketCount = 0;

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
            projector = new Projector(); 
        }

        public void AddTicket(Ticket t)
        {
            if (ticketCount < tickets.Length)
            {
                tickets[ticketCount] = t;
                ticketCount++;
            }
            else
            {
                Console.WriteLine("Cinema is full! Cannot add more tickets.");
            }
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n========== All Tickets ==========");
            for (int i = 0; i < ticketCount; i++)
            {
                Console.WriteLine(tickets[i].ToString());
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine("\n========== Cinema Closed ==========");
            projector.Stop();
        }
    }
}
