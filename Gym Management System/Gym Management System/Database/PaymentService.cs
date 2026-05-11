using System;
using System.Data;
using System.Windows.Forms;

namespace Gym_Management_System.Database
{
    public class PaymentService
    {
        public static bool MakeMembershipPayment(int memberId, decimal amount, string paymentMethod)
        {
            try
            {
                // Check if member has an active membership
                DataTable membershipInfo = DatabaseManager.GetMembershipInfo(memberId);

                if (membershipInfo.Rows.Count == 0)
                {
                    MessageBox.Show("No active membership found for this member.", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                int membershipId = Convert.ToInt32(membershipInfo.Rows[0]["MembershipId"]);

                // Process the payment
                bool result = DatabaseManager.ProcessPayment(
                    memberId,
                    membershipId,
                    amount,
                    paymentMethod,
                    $"Membership payment for {membershipInfo.Rows[0]["PlanName"]}"
                );

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing membership payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool MakeClassPayment(int memberId, decimal amount, string paymentMethod, string className)
        {
            try
            {
                bool result = DatabaseManager.ProcessPayment(
                    memberId,
                    null,
                    amount,
                    paymentMethod,
                    $"Class payment for {className}"
                );

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing class payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool MakeGeneralPayment(int memberId, decimal amount, string paymentMethod, string description)
        {
            try
            {
                bool result = DatabaseManager.ProcessPayment(
                    memberId,
                    null,
                    amount,
                    paymentMethod,
                    description
                );

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable GetMemberPaymentHistory(int memberId)
        {
            return DatabaseManager.GetPaymentHistory(memberId);
        }

        public static DataTable GetAllPaymentHistory()
        {
            return DatabaseManager.GetAllPayments();
        }

        public static bool SavePaymentMethod(int memberId, string cardholderName, string cardNumber, string cardType, string expiryDate, string cvv)
        {
            try
            {
                return DatabaseManager.AddPaymentMethod(memberId, cardholderName, cardNumber, cardType, expiryDate, cvv);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving payment method: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable GetMemberPaymentMethods(int memberId)
        {
            return DatabaseManager.GetPaymentMethods(memberId);
        }

        public static decimal GetMemberTotalPaid(int memberId)
        {
            return DatabaseManager.GetTotalPaid(memberId);
        }

        public static string GetPaymentMethodDescription(string paymentMethod)
        {
            return paymentMethod switch
            {
                "Visa" => "Paid with Visa Card",
                "Mastercard" => "Paid with Mastercard",
                "American Express" => "Paid with American Express",
                "Discover" => "Paid with Discover Card",
                "GCash" => "Paid via GCash",
                "Credit Card" => "Paid with Credit Card",
                "Debit Card" => "Paid with Debit Card",
                "Bank Transfer" => "Paid via Bank Transfer",
                "Cash" => "Paid in Cash",
                "PayPal" => "Paid via PayPal",
                "Digital Wallet" => "Paid via Digital Wallet",
                _ => "Payment received"
            };
        }

        public static decimal CalculateMonthlyFee(string membershipPlan)
        {
            return membershipPlan switch
            {
                "Basic" => 29.99m,
                "Premium" => 49.99m,
                "Elite" => 79.99m,
                "Day Pass" => 10.00m,
                _ => 0m
            };
        }
    }
}
