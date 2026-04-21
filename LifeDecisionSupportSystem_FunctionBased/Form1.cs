using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool IsEmpty(string input) => string.IsNullOrWhiteSpace(input);

        private bool IsNumeric(string input) => double.TryParse(input, out _);

        private string CheckAffordability(double budget, double cost)
        {
            if (cost <= budget) return "Affordable";
            return "Not Affordable";
        }
        private void ClearInputs()
        {
            txtBudget.Clear();
            txtCost.Clear();

            cmbUrgency.SelectedIndex = -1;
            cmbImportance.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;

            lblDisplay.Text = "Results will appear here.";
        }
        private string GenerateExplanation(string decision)
        {
            if (decision == "Proceed Immediately")
                return "This choice is financially sound and highly important.";
            if (decision == "Not Recommended")
                return "The cost exceeds your budget; \n look for cheaper alternatives.";
            if (decision == "Delay Decision")
                return "High risk factors detected. Re-evaluate after mitigating risks.";

            return "Feasible, but proceed with a backup plan.";
        }

        private void DisplayResult(string aff, int score, string risk, string decision, string explanation)
        {
            lblDisplay.Text = $"Financial Status: {aff}\n" +
                             $"Priority Score: {score}\n" +
                             $"Risk Level: {risk}\n" +
                             $"Decision: {decision}\n\n" +
                             $"Note: {explanation}";
        }
        private int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight;

            if (urgency == "High") urgencyWeight = 3;
            else if (urgency == "Medium") urgencyWeight = 2;
            else urgencyWeight = 1;

            return importance * urgencyWeight;
        }
        private string EvaluateRisk(string riskLevel)
        {
            return riskLevel + " Risk Level";
        }

        private string GenerateDecision(string affordability, int priorityScore, string risk)
        {
            if (affordability == "Not Affordable")
            {
                return "Not Recommended";
            }

            if (priorityScore >= 15 && !risk.Contains("High"))
            {
                return "Proceed Immediately";
            }

            if (risk.Contains("High"))
            {
                return "Delay Decision";
            }

            return "Proceed with Caution";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || cmbUrgency.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill out all fields.");
                return;
            }

            double budget = double.Parse(txtBudget.Text);
            double cost = double.Parse(txtCost.Text);
            int importance = int.Parse(cmbImportance.SelectedItem.ToString());
            string urgency = cmbUrgency.SelectedItem.ToString();
            string riskInput = cmbRisk.SelectedItem.ToString();

            string affResult = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string riskResult = EvaluateRisk(riskInput);
            string decision = GenerateDecision(affResult, priorityScore, riskResult);
            string explanation = GenerateExplanation(decision);

            // 4. Final Display (Call the Display function)
            DisplayResult(affResult, priorityScore, riskResult, decision, explanation);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
