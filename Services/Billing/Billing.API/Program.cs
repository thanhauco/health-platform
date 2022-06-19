builder.Services.AddHangfire(x => x.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

var app = builder.Build();
app.UseHangfireDashboard();
RecurringJob.AddOrUpdate<RecurringBillingJob>("billing-job", x => x.Execute(), Cron.Monthly);