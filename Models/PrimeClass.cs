using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectTes_PT_Bentang_Altur_Teknologia.Models
{
    public class PrimeClass : BaseClass
    {
        private bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
                if (number % i == 0)
                    return false;
            return true;
        }

        public override List<int> Find(List<int> numbers)
        {
            return numbers.Where(IsPrime).ToList();
        }
    }
}
