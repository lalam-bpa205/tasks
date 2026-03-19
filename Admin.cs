using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace task_2
{
    internal class Admin : User
    {
        public int Role
        {
            get { return Role; }
            set
            {
                Role = value;
            }
        }
    }
}
