using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//0=kx+b
/*
b ≠ 0, k = 0, значит, y = b — четная;
b = 0, k ≠ 0, значит, y = kx — нечетная;
b ≠ 0, k ≠ 0, значит, y = kx + b — функция общего вида;
b = 0, k = 0, значит, y = 0— как четная, так и нечетная функция.
*/
namespace HW11_Structure
{
    struct Linear
    {
        double k, b;

        public Linear(double k, double b)
        {
            this.k = k; this.b = b;
        }

        public string Root()
        {
            if (k == 0) return "решений нет";
            else 
            {
                double x = (-1 * b) / k;
                return $"x = {x:F2}";
            }
        }
    }
}
