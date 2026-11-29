using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demoOlimpAttemt1.userClasses
{
    public class compareTarif
    {
        public int idTarif {  get; set; }
        public string tarigName {  get; set; }
        public int extraMin {  get; set; }
        public int extraSMS { get; set; }
        public int extraGb { get; set; }
        public decimal totalCost { get; set; }
        public int totalMin {  get; set; }
        public int totalSMS { get; set; }
        public int totalGb { get; set; }
    }

    public static class compareStorage
    {
        public static List<compareTarif> Items = new List<compareTarif>();
    }

}
