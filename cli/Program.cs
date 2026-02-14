using Test;
var httpClient = new HttpClient();
var client = new Client("http://localhost:5166", httpClient);

var readAllBytesAsync = await File.ReadAllBytesAsync("/home/b10/Pictures/Screenshots/Screenshot From 2025-12-30 22-27-55.png");
var result  = await client.PostFileAsync(new CreateFileRequest()
{
    File = readAllBytesAsync
});

Console.WriteLine(result);