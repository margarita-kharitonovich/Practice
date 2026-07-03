using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_7.Employees
{
    [AccessLevel("Medium")]
    public class Manager : Employee
    {
        public Manager(string name) : base(name) { }
    }
}
