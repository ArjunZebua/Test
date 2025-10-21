using System.Collections.Generic;
using System.Linq;

namespace ProjectTes_PT_Bentang_Altur_Teknologia.Models
{
    public class EvenClass : BaseClass
    {
        public override List<int> Find(List<int> numbers)
        {
            return numbers.Where(n => n % 2 == 0).ToList();
        }
    }
}
