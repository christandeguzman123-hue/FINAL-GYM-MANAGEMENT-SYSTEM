using System;
using System.Data;

namespace Gym_Management_System.Database
{
    public class MemberService
    {
        public static int GetMemberStats(string memberName, out int classesThisWeek, out double totalHours, out string currentStreak)
        {
            classesThisWeek = 5;
            totalHours = 4.5;
            currentStreak = "8 days";

            // This would be populated from database in a real scenario
            return 1;
        }

        public static bool RegisterMember(string email, string password, string firstName, string lastName = "")
        {
            try
            {
                // Check if member already exists
                string checkQuery = $"SELECT COUNT(*) FROM Members WHERE Email = '{email}'";
                object result = DatabaseManager.ExecuteScalar(checkQuery);

                if (result != null && (long)result > 0)
                {
                    return false; // Member already exists
                }

                // Add new member
                return DatabaseManager.AddMember(email, password, firstName, lastName);
            }
            catch
            {
                return false;
            }
        }

        public static DataTable GetUpcomingClasses()
        {
            return DatabaseManager.GetUpcomingClasses(3);
        }

        public static DataTable GetMembershipDetails(int memberId)
        {
            return DatabaseManager.GetMembershipInfo(memberId);
        }

        public static int GetClassesAttendedThisWeek(int memberId)
        {
            return DatabaseManager.GetClassesAttendedThisWeek(memberId);
        }

        public static double GetTotalHoursThisMonth(int memberId)
        {
            return DatabaseManager.GetTotalHoursThisMonth(memberId);
        }
    }
}
