
using System.Net.Http.Json;
using System.Text.Json;

// Dia chi Ticket API
// Uu tien tham so dong lenh, sau do bien moi truong
var baseUrl = args.Length > 0 && !string.IsNullOrWhiteSpace(args[0])
    ? args[0]
    : Environment.GetEnvironmentVariable("API_BASE_URL")
      ?? "http://localhost:8085";

using var http = new HttpClient
{
    BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
    Timeout = TimeSpan.FromSeconds(30)
};

var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true
};

Console.WriteLine("======================================");
Console.WriteLine(" HE THONG DAT VE SU KIEN PHAN TAN");
Console.WriteLine("======================================");
Console.WriteLine($"Ticket API: {baseUrl}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== HE THONG DAT VE SU KIEN =====");
    Console.WriteLine("1. Danh sach su kien");
    Console.WriteLine("2. Chi tiet su kien");
    Console.WriteLine("3. Dat ve");
    Console.WriteLine("4. Xem trang thai dat ve");
    Console.WriteLine("5. Ve cua mot nguoi dung");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon: ");

    var choice = Console.ReadLine()?.Trim();

    if (choice == "0" || choice is null)
    {
        Console.WriteLine("Da thoat chuong trinh.");
        break;
    }

    try
    {
        switch (choice)
        {
            case "1":
            {
                Console.Write("Tim theo ten (Enter = tat ca): ");
                var query = Console.ReadLine();

                var url = string.IsNullOrWhiteSpace(query)
                    ? "events"
                    : "events?search=" + Uri.EscapeDataString(query);

                await PrintGetAsync(url);
                break;
            }

            case "2":
            {
                var eventId = ReadId("ID su kien");

                await PrintGetAsync($"events/{eventId}");
                break;
            }

            case "3":
            {
                var userId = ReadId("ID nguoi dung");
                var eventId = ReadId("ID su kien");

                Console.WriteLine("Dang gui yeu cau dat ve...");

                using var response = await http.PostAsJsonAsync(
                    "bookings",
                    new
                    {
                        userId,
                        eventId
                    }
                );

                await PrintResponseAsync(response);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine(
                        "Yeu cau da duoc tiep nhan."
                    );

                    Console.WriteLine(
                        "Neu trang thai Pending, dung muc 4 de kiem tra."
                    );
                }

                break;
            }

            case "4":
            {
                var bookingId = ReadId("ID booking");

                await PrintGetAsync($"bookings/{bookingId}");
                break;
            }

            case "5":
            {
                var userId = ReadId("ID nguoi dung");

                await PrintGetAsync(
                    $"users/{userId}/bookings"
                );

                break;
            }

            default:
            {
                Console.WriteLine("Lua chon khong hop le.");
                Console.WriteLine("Vui long nhap tu 0 den 5.");
                break;
            }
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Loi ket noi API: {ex.Message}");
        Console.WriteLine($"Kiem tra Ticket API tai: {baseUrl}");
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine(
            "Yeu cau qua thoi gian cho. Kiem tra ket noi API."
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Loi: {ex.Message}");
    }
}

// Ham doc ID
int ReadId(string prompt)
{
    while (true)
    {
        Console.Write($"{prompt}: ");

        var input = Console.ReadLine();

        if (input is null)
        {
            throw new OperationCanceledException(
                "Khong nhan duoc du lieu dau vao."
            );
        }

        if (int.TryParse(input, out var number) && number > 0)
        {
            return number;
        }

        Console.WriteLine(
            "ID phai la so nguyen duong. Vui long nhap lai."
        );
    }
}

// Ham gui GET request
async Task PrintGetAsync(string path)
{
    using var response = await http.GetAsync(path);

    await PrintResponseAsync(response);
}

// Ham hien thi ket qua HTTP
async Task PrintResponseAsync(HttpResponseMessage response)
{
    Console.WriteLine();
    Console.WriteLine($"HTTP {(int)response.StatusCode}");

    var body = await response.Content.ReadAsStringAsync();

    if (string.IsNullOrWhiteSpace(body))
    {
        Console.WriteLine("Khong co du lieu tra ve.");
        return;
    }

    try
    {
        using var json = JsonDocument.Parse(body);

        Console.WriteLine(
            JsonSerializer.Serialize(
                json.RootElement,
                jsonOptions
            )
        );
    }
    catch (JsonException)
    {
        Console.WriteLine(body);
    }

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine(
            "Yeu cau khong thanh cong. Kiem tra thong tin da nhap."
        );
    }
}
