using CVision.Data;
using CVision.Data.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<CvDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CvConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CvDbContext>();

    var user = new User
    {
        Name = "Ali",
        Email = "ali@test.com",
        Password = "123456",
        Role = "Candidate",
        CreatedAt = DateTime.Now
    };
    context.Users.Add(user);
    context.SaveChanges();
    Console.WriteLine($" User Created: {user.UserId}");

    var cv = new CV
    {
        UserId = user.UserId,
        FileId = "cv_test.pdf",
        ExtractedSkills = "C#, SQL",
        UploadedAt = DateTime.Now
    };
    context.CVs.Add(cv);
    context.SaveChanges();
    Console.WriteLine($" CV Created: {cv.CVId}");

    var hr = new HR
    {
        UserId = user.UserId, 
        Industry = "Software",
        Location = "Cairo"
    };
    context.HRs.Add(hr);
    context.SaveChanges();

    var job = new Job
    {
        Title = "Junior Developer",
        Description = "ASP.NET Developer role",
        Skills = "C#, SQL",
        HRId = hr.HRId,
        PostedAt = DateTime.Now
    };
    context.Jobs.Add(job);
    context.SaveChanges();
    Console.WriteLine($"✅ Job Created: {job.JobId}");

    var appEntity = new Application
    {
        UserId = user.UserId,
        JobId = job.JobId,
        CVId = cv.CVId,
        Status = "Submitted",
        AppliedAt = DateTime.Now
    };
    context.Applications.Add(appEntity);
    context.SaveChanges();
    Console.WriteLine($" Application Created: {appEntity.ApplicationId}");

    var ats = new ATSResult
    {
        ApplicationId = appEntity.ApplicationId,
        CVId = cv.CVId,
        MatchedSkills = "C#, SQL",
        MatchScore = 92.5M,
        EvaluatedAt = DateTime.Now
    };
    context.ATSResults.Add(ats);
    context.SaveChanges();
    Console.WriteLine($" ATSResult Created: {ats.ATSId}");
}

// HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
