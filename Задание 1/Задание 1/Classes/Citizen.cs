using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1.Classes
{
    public abstract class Citizen
    {
        public string Name { get; set; }
        public string Passport { get; set; }

        protected Citizen(string name, string passport)
        {
            Name = name;
            Passport = passport;
        }

        public override bool Equals(object obj)
        {
            if (obj is Citizen citizen)
                return Passport == citizen.Passport;

            return false;
        }

        public override int GetHashCode()
        {
            return Passport.GetHashCode();
        }

        public override string ToString()
        {
            return GetType().Name + ": " + Name;
        }
    }
}
