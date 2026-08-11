using System;

namespace ExpenseTracking
{
    public partial class ExpenseTracking : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string expenseName = txtName.Text;

                if (string.IsNullOrWhiteSpace(expenseName))
                {
                    throw new Exception("Expense name cannot be empty.");
                }

                decimal amount = Convert.ToDecimal(txtAmount.Text);

                if (amount <= 0)
                {
                    throw new Exception("Expense amount must be greater than zero.");
                }

                lblResult.Text = "Expense Added Successfully!<br/>" +
                                 "Expense: " + expenseName +
                                 "<br/>Amount: ₹" + amount.ToString("0.00");
            }
            catch (FormatException)
            {
                lblResult.Text = "Error: Please enter a valid amount.";
            }
            catch (Exception ex)
            {
                lblResult.Text = "Error: " + ex.Message;
            }
        }
    }
}