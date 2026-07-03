using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_7.Employees
{
    [AccessLevel("Low")]
    public class Programmer : Employee
    {
        public Programmer(string name) : base(name) { }
    }
}
