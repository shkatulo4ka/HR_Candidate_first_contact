class Program {
    WTelegram.Client client = new WTelegram.Client(Config); // this constructor doesn't need a Config method

    static string Config(string what)
    {
        switch (what)
        {
            case "api_id": return "29481686";
            case "api_hash": return "61a6919f0d5aa4665a835db901d3505e";
            case "phone_number": return "+79045095417";
            case "verification_code":
                Console.Write("Введите код из Telegram: ");
                return Console.ReadLine();
            case "password":
                Console.Write("Введите пароль 2FA: ");
                return Console.ReadLine();
            case "session_pathname":
                // Указываем путь в папке пользователя или текущей директории
                return Path.Combine(Directory.GetCurrentDirectory(), "WTelegram.session");
            // Или: return Path.Combine(Directory.GetCurrentDirectory(), "WTelegram.session");
            default: return null;
        }
    }

    async Task Main()
    {
        await DoLogin("+79045095417"); // initial call with user's phone_number
    }
    //client.Dispose(); // the client must be disposed when you're done running your userbot.


    async Task DoLogin(string loginInfo) // (add this method to your code)
    {
        while (client.User == null)
            switch (await client.Login(loginInfo)) // returns which config is needed to continue login
            {
                case "verification_code": Console.Write("Code: "); loginInfo = "1234"; break;
                case "name": loginInfo = "John Doe"; break;    // if sign-up is required (first/last_name)
                case "password": loginInfo = "secret!"; break; // if user has enabled 2FA
                default: loginInfo = "0"; break;
            }
        Console.WriteLine($"We are logged-in as {client.User} (id {client.User.id})");
    }
}
