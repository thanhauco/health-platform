public static IEnumerable<IdentityRole> Roles =>
    new List<IdentityRole>
    {
        new IdentityRole("Admin"),
        new IdentityRole("Doctor"),
        new IdentityRole("Patient"),
        new IdentityRole("Nurse")
    };