using System;

class Program
{
    static void Main()
    {
        #region TAPŞIRIQ 1 - WEB SITE CLASS

        Console.WriteLine("=== TAPŞIRIQ 1: WEB SITE ===\n");

        WebSite site = new WebSite();

        site.SetData(
            "CodeHub",
            "/home/codehub",
            "Proqramlaşdırma saytı",
            "192.168.0.1"
        );

        site.ShowData();

        Console.WriteLine("\nTək sahə (Name): " + site.GetName());

        #endregion


        Console.WriteLine("\n-----------------------------\n");


        #region TAPŞIRIQ 2 - MAGAZINE CLASS

        Console.WriteLine("=== TAPŞIRIQ 2: MAGAZINE ===\n");

        Magazine mag = new Magazine();

        mag.SetData(
            "Tech World",
            2025,
            "Texnologiya və innovasiya jurnalı",
            "+994501234567",
            "info@techworld.az"
        );

        mag.ShowData();

        Console.WriteLine("\nTək sahə (Email): " + mag.GetEmail());

        #endregion
    }
}

#region CLASS: WEB SITE

class WebSite
{
    private string? name;
    private string? path;
    private string? description;
    private string? ipAddress;

    public void SetData(string? name, string? path, string? description, string? ipAddress)
    {
        this.name = name;
        this.path = path;
        this.description = description;
        this.ipAddress = ipAddress;
    }

    public void ShowData()
    {
        Console.WriteLine("Sayt adı: " + name);
        Console.WriteLine("Path: " + path);
        Console.WriteLine("Təsvir: " + description);
        Console.WriteLine("IP: " + ipAddress);
    }

    public string? GetName() => name;
    public string? GetPath() => path;
    public string? GetDescription() => description;
    public string? GetIpAddress() => ipAddress;
}

#endregion

#region CLASS: MAGAZINE

class Magazine
{
    private string? name;
    private int year;
    private string? info;
    private string? phone;
    private string? email;

    public void SetData(string name, int year, string info, string phone, string email)
    {
        this.name = name;
        this.year = year;
        this.info = info;
        this.phone = phone;
        this.email = email;
    }

    public void ShowData()
    {
        Console.WriteLine("Jurnal adı: " + name);
        Console.WriteLine("İl: " + year);
        Console.WriteLine("Məlumat: " + info);
        Console.WriteLine("Telefon: " + phone);
        Console.WriteLine("Email: " + email);
    }

    public string? GetName() => name;
    public int GetYear() => year;
    public string? GetInfo() => info;
    public string? GetPhone() => phone;
    public string? GetEmail() => email;
}

#endregion