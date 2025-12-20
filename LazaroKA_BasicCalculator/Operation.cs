using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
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

        public bool isOperationListValid(string operationList) {
            string expression = operationList;

            if (string.IsNullOrEmpty(expression)) {
                return false;
            }

            if (expression.StartsWith("+") || expression.StartsWith("*") || expression.StartsWith("/")) {
                return false;
            }

            if (expression.EndsWith("+") || expression.EndsWith("*") || expression.EndsWith("/") || expression.EndsWith("-")) {
                return false;
            }

            if (expression.Contains("/0")) {
                return false;
            }



            return true;

        }
    }
}
