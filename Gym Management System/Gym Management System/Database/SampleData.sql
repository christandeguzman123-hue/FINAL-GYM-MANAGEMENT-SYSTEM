-- Sample Data for Gym Management System

-- Insert sample members
INSERT OR IGNORE INTO Members (Email, Password, FirstName, LastName, MembershipPlan, MembershipStatus) 
VALUES 
('john@gym.com', 'password123', 'John', 'Smith', 'Premium', 'Active'),
('jane@gym.com', 'password123', 'Jane', 'Doe', 'Standard', 'Active'),
('mike@gym.com', 'password123', 'Mike', 'Johnson', 'Basic', 'Active');

-- Insert sample classes
INSERT OR IGNORE INTO Classes (ClassName, InstructorName, ScheduleDate, Duration, MaxCapacity, Description) 
VALUES 
('Morning Yoga', 'Jessica Lee', datetime('now', '+1 hour'), 60, 20, 'Relaxing morning yoga session'),
('HIIT Training', 'Mark Johnson', datetime('now', '+1 day', '6 hours'), 45, 15, 'High intensity interval training'),
('Spin Class', 'Sarah Davis', datetime('now', '+3 days', '5.5 hours'), 50, 25, 'Indoor cycling class'),
('Boxing Basics', 'Tom Wilson', datetime('now', '+2 days', '4 hours'), 60, 12, 'Introduction to boxing'),
('Zumba Party', 'Maria Garcia', datetime('now', '+4 days', '7 hours'), 40, 30, 'Fun dance fitness class');

-- Insert sample memberships
INSERT OR IGNORE INTO Memberships (MemberId, PlanName, MonthlyFee, StartDate, Status) 
VALUES 
(1, 'Premium', 79.00, datetime('now', '-30 days'), 'Active'),
(2, 'Standard', 49.00, datetime('now', '-15 days'), 'Active'),
(3, 'Basic', 29.00, datetime('now', '-45 days'), 'Active');

-- Insert sample attendance
INSERT OR IGNORE INTO Attendance (MemberId, ClassId, AttendanceDate) 
VALUES 
(1, 1, datetime('now', '-1 day')),
(1, 2, datetime('now', '-2 days')),
(1, 3, datetime('now', '-3 days')),
(1, 4, datetime('now', '-4 days')),
(1, 5, datetime('now', '-5 days'));
