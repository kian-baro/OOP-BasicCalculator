using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LazaroKA_BasicCalculator {
    public partial class Form1 : Form {

        string operationList = "";
        public Form1() {
            InitializeComponent();
        }

        private void buttonZero_Click(object sender, EventArgs e) {
            operationList += "0";
            displayCurrent();
        }
        private void buttonOne_Click(object sender, EventArgs e) {
            operationList += "1";
            displayCurrent();
        }

        private void buttonTwo_Click(object sender, EventArgs e) {
            operationList += "2";
            displayCurrent();
        }

        private void buttonThree_Click(object sender, EventArgs e) {
            operationList += "3";
            displayCurrent();
        }

        private void buttonFour_Click(object sender, EventArgs e) {
            operationList += "4";
            displayCurrent();
        }

        private void buttonFive_Click(object sender, EventArgs e) {
            operationList += "5";
            displayCurrent();
        }

        private void buttonSix_Click(object sender, EventArgs e) {
            operationList += "6";
            displayCurrent();
        }

        private void buttonSeven_Click(object sender, EventArgs e) {
            operationList += "7";
            displayCurrent();
        }
        private void buttonEight_Click(object sender, EventArgs e) {
            operationList += "8";
            displayCurrent();
        }

        private void buttonNine_Click(object sender, EventArgs e) {
            operationList += "9";
            displayCurrent();
        }

        private void buttonAdd_Click(object sender, EventArgs e) {
            operationList += "+";
            displayCurrent();
        }

        private void buttonSubtract_Click(object sender, EventArgs e) {
            operationList += "-";
            displayCurrent();
        }

        private void buttonMultiply_Click(object sender, EventArgs e) {
            operationList += "*";
            displayCurrent();
        }

        private void buttonDivide_Click(object sender, EventArgs e) {
            operationList += "/";
            displayCurrent();
        }

        private void buttonEquals_Click(object sender, EventArgs e) {
            operationList += "=";
            displayCurrent();
        }

        public void displayCurrent() {
            operationInterface.Text = operationList;
        }

        private void buttonEquals_Click_1(object sender, EventArgs e) {
            var operation = new Operation();
            string result = operation.Compute(operationList);
            listViewHistory.Items.Add(operationList + "=" + result);
            operationList = result;
            displayCurrent();
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            if (operationList.Length > 0) {
                operationList = operationList.Substring(0, operationList.Length - 1);
                displayCurrent();
            }
        }



    }
}
