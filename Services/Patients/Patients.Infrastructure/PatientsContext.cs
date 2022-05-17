modelBuilder.Entity<Patient>().Property(p => p.SSN).HasConversion(
    v => _encryptor.Encrypt(v),
    v => _encryptor.Decrypt(v));