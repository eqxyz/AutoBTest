using AutoBattler.Cards;
using AutoBattler.Cards.Selection;
using AutoBattler.Contracts;
using AutoBattler.Game;
using AutoBattler.Game.Rendering;

// Здесь создаются все объекты и передаются друг другу через конструкторы.
// Запуск: AutoBattler.Console [папка_config] [папка_saves]

try
{
    System.Console.OutputEncoding = System.Text.Encoding.UTF8;
    System.Console.InputEncoding = System.Text.Encoding.UTF8;
}
catch (IOException)
{
    // консоли нет, кодировка не нужна
}

string? configDir = args.Length > 0 ? args[0] : FindConfigDirectory();
if (configDir == null)
{
    System.Console.Error.WriteLine("Папка 'config' (с файлами cards.json и levels.json) не найдена.");
    System.Console.Error.WriteLine("Запустите игру из папки репозитория или передайте путь к config первым аргументом.");
    return 1;
}

string savesDir = args.Length > 1
    ? args[1]
    : Path.Combine(
        GetSavesParent(configDir),
        "saves");

CardProvider cardProvider;
LevelProvider levelProvider;
try
{
    cardProvider = CardProvider.LoadFromFile(Path.Combine(configDir, "cards.json"));
    levelProvider = LevelProvider.LoadFromFile(Path.Combine(configDir, "levels.json"), cardProvider);
}
catch (ConfigurationException ex)
{
    System.Console.Error.WriteLine($"Ошибка конфигурации: {ex.Message}");
    return 1;
}

var saveService = new SaveService(Path.Combine(savesDir, "save.json"));

GameManager CreateGame()
{
    return new GameManager(
        cardProvider,
        levelProvider,
        new DeckFactory(cardProvider),
        new ConsoleSquadSelector(System.Console.In, System.Console.Out),
        new BattleService(),
        new BattleConsoleRenderer(System.Console.Out),
        saveService);
}

string Ask(string question, string fallback)
{
    System.Console.Write($"{question} [{fallback}]: ");
    string? answer = System.Console.ReadLine();
    return string.IsNullOrWhiteSpace(answer) ? fallback : answer.Trim();
}

bool AskContinue()
{
    System.Console.Write("Enter: следующий уровень, q: сохранить и выйти: ");
    string? answer = System.Console.ReadLine();
    return answer != null && !answer.Trim().Equals("q", StringComparison.OrdinalIgnoreCase);
}

void PlayGame(GameManager game)
{
    try
    {
        GameOutcome? outcome = game.Run(AskContinue);
        if (outcome == null)
            System.Console.WriteLine("Игра сохранена. В следующий раз выберите «Продолжить».");

        System.Console.Write("Нажмите Enter, чтобы вернуться в меню: ");
        System.Console.ReadLine();
    }
    catch (EndOfStreamException)
    {
        System.Console.WriteLine("Ввод закрыт. Прогресс сохраняется после каждого уровня.");
    }
}

void NewGame()
{
    string first = Ask("Имя игрока 1", "Игрок 1");
    string second = Ask("Имя игрока 2", "Игрок 2");
    GameManager game = CreateGame();
    game.StartNew(first, second);
    PlayGame(game);
}

void ContinueGame()
{
    GameManager game = CreateGame();
    try
    {
        game.Resume();
    }
    catch (SaveDataException ex)
    {
        System.Console.WriteLine($"Не удалось загрузить сохранение: {ex.Message}");
        return;
    }

    PlayGame(game);
}

while (true)
{
    if (!System.Console.IsOutputRedirected) System.Console.Clear();
    System.Console.WriteLine();
    System.Console.WriteLine("=== AUTO BATTLER ===");
    System.Console.WriteLine("1) Новая игра");
    if (saveService.HasSave) System.Console.WriteLine("2) Продолжить сохранённую игру");
    System.Console.WriteLine("3) Выход");
    System.Console.Write("> ");

    string? choice = System.Console.ReadLine();
    if (choice == null) return 0;

    string menuChoice = choice.Trim();

    if (menuChoice == "1")
    {
        NewGame();
    }
    else if (menuChoice == "2" && saveService.HasSave)
    {
        ContinueGame();
    }
    else if (menuChoice == "3")
    {
        return 0;
    }
    else
    {
        System.Console.WriteLine("Неизвестный выбор.");
    }
}

static string GetSavesParent(string configPath)
{
    DirectoryInfo configInfo = new DirectoryInfo(Path.TrimEndingDirectorySeparator(Path.GetFullPath(configPath)));
    if (configInfo.Parent == null) return ".";
    return configInfo.Parent.FullName;
}

static string? FindConfigDirectory()
{
    foreach (string start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
    {
        DirectoryInfo? dir = new DirectoryInfo(start);
        while (dir != null)
        {
            string candidate = Path.Combine(dir.FullName, "config");
            if (File.Exists(Path.Combine(candidate, "cards.json"))) return candidate;
            dir = dir.Parent;
        }
    }

    return null;
}
