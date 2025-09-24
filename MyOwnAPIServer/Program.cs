using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using MyOwnAPIServer.Controllers;
using MyOwnAPIServer.Data;
using MyOwnAPIServer.Models;

var url = "http://localhost:8000/";

var listener = new HttpListener();
listener.Prefixes.Add(url);
listener.Start();

Console.WriteLine("Server started...");

while (true)
{
    var context = await listener.GetContextAsync();
    Task.Run(() => HandleAsync(context));
}

async Task HandleAsync(HttpListenerContext context)
{
    var endpoint = context.Request.Url?.AbsolutePath;
    var response = string.Empty;
    var statusCode = 0;

    if (endpoint.StartsWith("/users"))
    {
        (response, statusCode) = await HandleUsersEndpoint(context.Request);
    }

    var bytes = Encoding.UTF8.GetBytes(response);
    context.Response.ContentLength64 = bytes.Length;
    context.Response.StatusCode = statusCode;
    context.Response.ContentType = "application/json";
    await context.Response.OutputStream.WriteAsync(bytes, 0, bytes.Length);
    context.Response.OutputStream.Close();
}


async Task<(string, int)> HandleUsersEndpoint(HttpListenerRequest request)
{
    var context = new DataContext();
    var usersController = new UsersController(context);
    var url = request.Url?.AbsolutePath;
    var response = string.Empty;
    var statusCode = 0;

    if (request.HttpMethod == "GET")
    {
        var regexMatch = Regex.Match(url, @"^/users/(\d+)$"); // /users/12
        if (regexMatch.Success)
        {
            var id = int.Parse(regexMatch.Groups[1].Value);
            var user = await usersController.GetUserById(id);
            response = JsonSerializer.Serialize(user);
            statusCode = 200;
        }
        else if(url.StartsWith("/users")) // /users
        {
            var users = await usersController.GetUsers();
            response = JsonSerializer.Serialize(users);
            statusCode = 200;
        }
        else // /users/finance
        {
            response = "Not Found";
            statusCode = 404;
        }
    }
    else if (request.HttpMethod == "POST")
    {
        var inputUser = JsonSerializer.Deserialize<User>(request.InputStream); // Body
        
        var user = await usersController.AddUser(inputUser);
        response = JsonSerializer.Serialize(user);
        statusCode = 201;
    }
    else
    {
        response = "Method not allowed";
        statusCode = 405;
    }

    return (response, statusCode);
}