using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_7.Employees
{
    [AccessLevel("High")]
    public class Director : Employee
    {
        public Director(string name) : base(name) { }
    }
}
