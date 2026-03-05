using c__OOP_03;
using CinemaRefactored;

namespace c__O_OOP_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01

            #region Q1
            //static binding is when the method to be called is determined at compile time. it happens when we call a method on an object that is of a specific type.
            //dynamic binding is when the method to be called is determined at runtime. it happens when we call a method on an object that is of a base type but the actual object is of a derived type.
            #endregion

            #region Q2

            //method overloading is when we have multiple methods with the same name but different parameters in the same class. it is a compile time polymorphism.
            //method overriding is when we have a method in a derived class that has the same name and parameters as a method in the base class. it is a runtime polymorphism.

            #endregion

            #region Q3

            //"virtual", "override", and "new".

            //the "virtual" keyword is used in the base class to indicate that a method can be overridden in a derived class.
            //the "override" keyword is used in the derived class to indicate that a method is overriding a virtual method in the base class.
            //the "new" keyword is used in the derived class to indicate that a method is hiding a method in the base class. it is not an override,
            //but it allows us to have a method with the same name in the derived class without causing a compile error.

            //علشانستخدم "virtual" في الكلاس الأساسي عشان نحدد أن الميثود ممكن تتغير في الكلاسات المشتقة.
            //وبعدين نستخدم "override" في الكلاس المشتق عشان نحدد أن الميثود دي بتغير الميثود اللي في الكلاس الأساسي.
            //ولو عايزين نستخدم "new" في الكلاس المشتق عشان نحدد أن الميثود دي بتخفي الميثود اللي في الكلاس الأساسي، يعني مش بتغيرها، بس بتخليها مش مرئية لما نستخدم الكلاس الأساسي.
            #endregion

            #endregion

            #region Part 02

            Cinema myCinema = new Cinema(" nile cinema ");
            myCinema.startcinema();

            Ticket ticket1 = new StandardTicket("The Batman", 100, "A1");
            Ticket ticket2 = new VIPTicket("The avengers", 150, true);
            Ticket ticket3 = new ImaxTicket("The mist", 200, true);

            ticket1.SetPrice(100);
            ticket2.SetPrice(200 , 1.5m);
            ticket3.SetPrice(300);

            myCinema.AddTicket(ticket1);
            myCinema.AddTicket(ticket2);
            myCinema.AddTicket(ticket3);
            myCinema.PrintTickets();

            Cinema.ProcessTicket(ticket2);

            Console.WriteLine("Total Tickets: " + Ticket.GetTotalTickets());
            myCinema.stopcinema();
            #endregion

        }
    }
}
