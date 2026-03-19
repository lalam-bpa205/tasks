using System;
using System.Collections.Generic;
using System.Text;

namespace task_2
{
    internal class Customer : User
    {
        private int _balance;
        public int Balance
        {
            get { return _balance; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Balance can't be negative");
                }
                else
                {
                    _balance = value;
                }
            }
        }
    }
}
