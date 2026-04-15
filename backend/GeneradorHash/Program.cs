using BCrypt.Net;

string clave = "Admin123*";
string hash = BCrypt.Net.BCrypt.HashPassword(clave);

Console.WriteLine("Hash generado:");
Console.WriteLine(hash);
