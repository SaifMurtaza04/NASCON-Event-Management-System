## NASCON Event Management System

A full-featured desktop application for end-to-end management of large-scale tech festivals and competitions. Built with C# Windows Forms and SQL Server.


📌 Project Overview
Running a national-scale tech event means coordinating hundreds of participants, multiple competitions, judges, sponsors, venues, and accommodations — simultaneously.
The NASCON Event Management System digitalizes and centralizes this entire workflow through a role-based desktop application. From participant registration and payment verification to judge scoring, sponsorship contracts, and accommodation booking — everything is handled through a unified, database-driven interface.

🧑‍💼 User Roles
The system supports five distinct roles, each with a dedicated dashboard and access controls:
RoleCapabilitiesAdminFull system control — manage users, review payments, oversee all events and venuesOrganizerCreate and manage events, assign judges, view registrations and leaderboardsParticipantBrowse and register for events, upload payment receipts, manage accommodationSponsorBrowse sponsorship packages, sign contracts, track payments and brand promotionsJudgeView assigned events, submit scores for registered teams/participants

✨ Features
🔐 Authentication

Secure login system with role-based access
User session managed via a CurrentUser singleton class
Passwords stored with hashing support

📅 Event Management

Create, edit, and delete events with venue assignment
Set registration fees, max participants, categories, and dates
Auto-schedule events using a stored procedure (AutoGenerateEventSchedule) with a cursor-based SQL engine
Browse all available events as a participant

👤 Participant Registration

Individual and team-based event registration
Team member tracking via TeamMembers table
View and manage all personal registrations from a dedicated dashboard

💳 Payment System

Participants upload payment receipts (stored as binary/path in DB)
Admin reviews and approves/rejects payments via AdminPaymentReviewForm
Automatic trigger (trg_UpdatePaymentStatus) updates registration status upon payment approval
Audit trail via PaymentLogs table and trg_PaymentMarkedPaid trigger

🏆 Judging & Leaderboard

Organizers assign judges to events via the JudgesPanel
Judges submit decimal scores per registration
Live leaderboard view sorted by scores (LeaderboardForm)

🏢 Sponsorship Management

Tiered sponsorship packages (e.g., Title, Gold, Silver)
Sponsors browse packages, sign contracts, and track payment status
Brand promotion details linked to specific events
Full contract lifecycle: Pending → Signed
Sponsors track their own contracts via MyContractsUserControl

🏨 Accommodation

Participants book rooms based on budget category (Economy, Standard, Deluxe)
Room capacity and occupancy tracking via Rooms table
Accommodation linked directly to participant accounts

🗺️ Venue Management

Admins/Organizers manage venues with name, location, and capacity
Venues are assigned to events during creation


🗄️ Database Schema
The SQL Server database (nascon) contains the following core tables:
User & Access

Users — all system users with role-based access (Admin, Organizer, Participant, Sponsor, Judge)

Events & Venues

Events — event details, linked to venue and organizer
Venues — venue name, location, capacity
EventRegistrations — participant registrations (individual or team), with payment status
TeamMembers — individual members of team registrations

Judging

EventJudges — maps judges to events
EventScores — judge-submitted scores per registration

Payments

Payments — payment records with receipt path, type, and approval status
PaymentLogs — audit log auto-populated by trigger on payment approval

Sponsorship

Sponsors — sponsor company and contact info
SponsorshipPackages — tiered packages with benefits, pricing, and availability
SponsorshipContracts — contract records linking sponsors to packages
SponsorshipPayments — sponsor payment records with confirmation status
BrandPromotions — event-specific promotional details per sponsor

Accommodation

Accommodations — participant room bookings
Rooms — room inventory with capacity, category, and occupancy flag


⚙️ Database Features
Stored Procedure
sqlEXEC AutoGenerateEventSchedule;
Automatically assigns sequential dates (starting from today) to all events using a SQL cursor. Useful for bulk scheduling at the start of the festival.
Triggers

trg_PaymentMarkedPaid — Fires on Payments UPDATE; logs approved payments into PaymentLogs
trg_UpdatePaymentStatus — Fires on Payments UPDATE; auto-updates the corresponding EventRegistrations.PaymentStatus to 'Paid'


🗂️ Project Structure
nascon/
├── Login.cs                        # Entry point — role-based login
├── CurrentUser.cs                  # Singleton for session management
│
├── admindash.cs                    # Admin dashboard
├── AdminPaymentReviewForm.cs       # Admin: approve/reject payments
│
├── organizerdashboard.cs           # Organizer dashboard
├── CreateEventForm.cs              # Create new events
├── ManageEventsForm.cs             # Edit/delete events
├── ManageVenuesForm.cs             # Venue CRUD
├── EventManage.cs                  # Event overview tools
├── JudgesPanel.cs                  # Assign judges to events
├── LeaderboardForm.cs              # Score leaderboard
│
├── PartcipantDashboard.cs          # Participant dashboard
├── BrowseEventsForm.cs             # Browse available events
├── IndividualRegistrationForm.cs   # Register for an event
├── MyRegistrationsForm.cs          # View personal registrations
├── AccommodationForm.cs            # Book accommodation
├── accomodation.cs                 # Accommodation management
│
├── BrowseSponsorshipForm.cs        # Sponsor: browse packages
├── MyContractsUserControl.cs       # Sponsor: view contracts
│
├── EventSchedulerC.cs              # Calls AutoGenerateEventSchedule SP
│
└── nascon.csproj                   # Project configuration

🛠️ Tech Stack
LayerTechnologyLanguageC# (.NET Framework)UI FrameworkWindows Forms (WinForms)DatabaseMicrosoft SQL ServerDB AccessADO.NET (SqlConnection, SqlCommand)IDEVisual Studio

🚀 Setup & Installation
Prerequisites

Visual Studio 2019 or later
Microsoft SQL Server (2017+) or SQL Server Express
.NET Framework 4.7.2+

Steps

Clone the repository

bash   git clone https://github.com/your-username/nascon-event-management.git
   cd nascon-event-management

Set up the database

Open SQL Server Management Studio (SSMS)
Run the full SQL script (nascon_db.sql) to create the database, all tables, stored procedures, and triggers


Configure the connection string

In the project, locate the database connection string (typically in a DBHelper or config class)
Update the Server and credentials to match your local SQL Server instance:



     Server=YOUR_SERVER_NAME;Database=nascon;Integrated Security=True;

Build and run

Open nascon.csproj in Visual Studio
Build the solution (Ctrl+Shift+B)
Run the project (F5)


Login

Use a seeded admin account or insert a test user directly into the Users table to get started




🗺️ ERD Overview
The database follows a normalized relational schema. Key relationships:

Events → Venues (many-to-one)
Events → Users as Organizer (many-to-one)
EventRegistrations → Events + Users as Participant
TeamMembers → EventRegistrations
EventJudges → Events + Users as Judge
EventScores → EventRegistrations + Users as Judge
SponsorshipContracts → Sponsors + SponsorshipPackages
Accommodations → Users as Participant + Rooms
Payments → Users + Events


An ERD diagram can be generated from SQL Server Management Studio via Database Diagrams.

