using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LazaroKA_BasicCalculator {
    internal class Operation {

        public string Compute(string operationList) {
            string expression = operationList;

            DataTable table = new DataTable();
            var result = table.Compute(expression, "");

            return result.ToString();
        }
    }
}
