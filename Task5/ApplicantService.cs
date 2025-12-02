using System;
using System.Collections.Generic;
using System.Linq;

public class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

public class ApplicantService
{
    public bool AnyUnder18(List<Applicant> applicants) => applicants.Any(a => a.Age < 18);

    public bool AllAbove16(List<Applicant> applicants) => applicants.All(a => a.Age > 16);
}
