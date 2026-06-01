namespace HMS.Domain.Enums;

public enum UserRole
{
    Admin = 1,
    Doctor = 2,
    Nurse = 3,
    Receptionist = 4,
    Patient = 5,
    Pharmacist = 6,
    LabTechnician = 7
}

public enum Gender
{
    Other = 0,
    Male = 1,
    Female = 2
}

public enum AppointmentStatus
{
    Booked = 1,
    Confirmed = 2,
    CheckedIn = 3,
    Completed = 4,
    Cancelled = 5,
    NoShow = 6
}

public enum AdmissionStatus
{
    Admitted = 1,
    Discharged = 2,
    Transferred = 3
}

public enum BillStatus
{
    Draft = 1,
    Issued = 2,
    PartiallyPaid = 3,
    Paid = 4,
    Cancelled = 5
}

public enum PaymentMethod
{
    Cash = 1,
    Card = 2,
    Upi = 3,
    Insurance = 4,
    BankTransfer = 5
}

public enum RoomType
{
    General = 1,
    SemiPrivate = 2,
    Private = 3,
    Icu = 4,
    Emergency = 5
}

public enum BedStatus
{
    Available = 1,
    Occupied = 2,
    Maintenance = 3,
    Reserved = 4
}

public enum LabReportStatus
{
    Ordered = 1,
    SampleCollected = 2,
    Processing = 3,
    Completed = 4,
    Cancelled = 5
}

public enum StaffShift
{
    Morning = 1,
    Evening = 2,
    Night = 3,
    Rotational = 4
}
