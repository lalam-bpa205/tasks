using System;
using System.Collections.Generic;
using System.Text;

namespace task_2
{
    internal class User
    {
        public string Name
        {
            get { return Name; }
            set { Name = value; ; }
        }
        public string Email
        {
            get { return Email; }
            set
            {
                if (value != null && value != "")
                {
                    Email = value;
                }
                else
                {
                    Console.WriteLine("Email can't be empty");
                }
            }
        }
    }
}
