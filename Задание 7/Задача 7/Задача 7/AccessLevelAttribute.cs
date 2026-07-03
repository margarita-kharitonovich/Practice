using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_7
{
    [AttributeUsage(AttributeTargets.Class)]
    public class AccessLevelAttribute : Attribute
    {
        public string Level { get; }

        public AccessLevelAttribute(string level)
        {
            Level = level;
        }
    }
}
