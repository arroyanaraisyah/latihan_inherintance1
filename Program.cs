// See https://aka.ms/new-console-template for more information
public class User
{
    public string nama;
    public string email;
    public string password;
    public string role;

    public User(string nama, string email, string password, string role)
    {
        this.nama = nama;
        this.email = email;
        this.password = password;
        this.role = role;
    }

    public void TampilkanInfo()
    {
        System.Console.WriteLine($"Nama: {nama} | Role: {role}");
    }
}