builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});