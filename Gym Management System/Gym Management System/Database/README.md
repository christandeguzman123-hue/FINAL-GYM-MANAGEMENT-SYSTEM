# SQLite Database Setup for Gym Management System

## Overview
The Gym Management System now uses SQLite for data persistence. The database is automatically initialized on first application launch.

## Database Location
- **File**: `GymManagement.db` (created in the application directory)
- **Connection**: Embedded in the application using System.Data.SQLite

## Default Admin Credentials
- **Email**: `admin123`
- **Password**: `admin321`

## Database Tables

### Members
- Stores gym member information
- Fields: MemberId, Email, Password, FirstName, LastName, PhoneNumber, JoinDate, MembershipStatus, MembershipPlan

### AdminUsers
- Stores administrator login information
- Fields: AdminId, Email, Password, FullName

### Classes
- Stores available gym classes
- Fields: ClassId, ClassName, InstructorName, ScheduleDate, Duration, MaxCapacity, CurrentEnrollment, Description

### Memberships
- Tracks membership details for each member
- Fields: MembershipId, MemberId, PlanName, MonthlyFee, StartDate, EndDate, Status

### Attendance
- Records class attendance for members
- Fields: AttendanceId, MemberId, ClassId, AttendanceDate

## Adding Sample Data

To populate the database with sample data:

1. Open SQLite Manager or use command line
2. Connect to `GymManagement.db`
3. Run the SQL commands from `SampleData.sql`

Or use the provided SQL INSERT statements in SampleData.sql

## Creating New Members

```csharp
DatabaseManager.AddMember("user@gym.com", "password", "FirstName", "LastName");
```

## Member Login Validation

```csharp
bool isValid = DatabaseManager.ValidateMember(email, password);
```

## Admin Login Validation

```csharp
bool isValid = DatabaseManager.ValidateAdmin(email, password);
```

## Retrieving Member Information

```csharp
DataRow memberInfo = DatabaseManager.GetMemberInfo(email);
int classesThisWeek = DatabaseManager.GetClassesAttendedThisWeek(memberId);
double hoursThisMonth = DatabaseManager.GetTotalHoursThisMonth(memberId);
```

## Important Notes

- The database is created automatically on the first run
- Default admin user (admin123/admin321) is inserted on first initialization
- All queries are executed through the DatabaseManager static class
- Consider implementing password hashing for production use
