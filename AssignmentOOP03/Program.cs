using AssignmentOOP03.Question03;
using System.Numerics;

namespace AssignmentOOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Question01
            //What is the primary purpose of an interface in C#?
            ////////B) To Define a Blueprint for a Class
            #endregion
            #region Question02
            //Which of the following is NOT a valid access modifier for interface members in C#?
            //A)Private
            #endregion
            #region Question03
            //Can an interface contain fields in C#?
            //B)No
            #endregion
            #region Question04
            //In C#, can an interface inherit from another interface?
            //B) Yes, interfaces can inherit from multiple interfaces
            #endregion
            #region Question05
            //Which keyword is used to implement an interface in a class in C#?
            //C) Extend
            #endregion
            #region Question06
            //Can an interface contain static methods in C#?
            //A)Yes
            #endregion
            #region Question07
            //In C#, can an interface have explicit access modifiers for its members?
            //B) No, all members are implicitly public

            #endregion
            #region Question08
            //What is the purpose of an explicit interface implementation in C#?
            //A) To hide the interface members from outside access
            #endregion
            #region Question09
            //In C#, can an interface have a constructor?
            //B) No, interfaces cannot have constructors
            #endregion
            #region Question10
            //How can a C# class implement multiple interfaces?
            //C) By separating interface names with commas
            #endregion
            #endregion
            #region Part02
            #region Question01
            //Circle c = new Circle(10);
            //c.DisplayShapeInfo();
            //Console.WriteLine("------------------+");
            //Rectangle r = new Rectangle(10, 20);
            //r.DisplayShapeInfo(); 
            #endregion
            #region Question02
            //IAuthenticationService User01 = new BasicAuthenticationService();
            //Console.WriteLine(User01.AuthenticateUser("admin", "1234"));
            //Console.WriteLine(User01.AuthorizeUser("admin", "Admin"));
            //Console.WriteLine("______________________");
            //Console.WriteLine(User01.AuthenticateUser("adminn", "1234"));
            //Console.WriteLine(User01.AuthorizeUser("adminn", "Admin"));
            #endregion
            #region Question03
            //INotificationService emailService = new EmailNotificationService();
            //INotificationService smsService = new SmsNotificationService();
            //INotificationService pushService = new PushNotificationService();
            //emailService.SendNotification("karasmilad111@gmail.com", "Welcome to Email");
            //smsService.SendNotification("12345678", "Welcome to SMS");
            //pushService.SendNotification("User123", "You Have a Message");
            #endregion
            #endregion
        }
    }
}
