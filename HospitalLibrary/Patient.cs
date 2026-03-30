using System;

namespace HospitalLibrary
{
    public enum ServiceType
    {
        Insurance,
        Paid
    }
    public class Patient
    {
       
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public readonly string PolicyNumber;

        public DateTime AdmissionDate { get; set; }
        public DateTime? DischargeTime { get; set; }
        public ServiceType ServiceType { get; set; }
        public decimal TreatmentCost { get; set; }

        public Patient(
            string firstName, string lastName, string policyNumber, DateTime admissionDate, ServiceType serviceType, decimal treatmentCost = 0m, DateTime? dischargeDate = null
            )
        {
            FirstName = firstName;
            LastName = lastName;
            PolicyNumber = policyNumber;
            AdmissionDate = admissionDate;
            ServiceType = serviceType;
            TreatmentCost = treatmentCost;
            DischargeTime = dischargeDate;

        }


    }
}
