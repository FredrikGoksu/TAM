using Spectre.Console;
using TAM.Core;

namespace TAM.ConsoleApp
{
    public class UI
    {
        private readonly ITeamsService _teamsService;
        private readonly int _refreshInterval = 5;

        public UI(ITeamsService teamsService)
        {
            _teamsService = teamsService;
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            Console.Title = "Teams Activity Monitor";

            AnsiConsole.Clear();

            await AnsiConsole.Live(CreateLayout(
                new List<Participant>(),
                "Starting monitor..."))
                .AutoClear(false)
                .StartAsync(async context =>
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        try
                        {
                            var participants = _teamsService
                                .GetParticipants()
                                .ToList();

                            context.UpdateTarget(
                                CreateLayout(
                                    participants,
                                    "Scan completed"));
                        }
                        catch (Exception ex)
                        {
                            File.WriteAllText("debug.log", ex.ToString());

                            context.UpdateTarget(
                                CreateLayout(
                                    new List<Participant>(),
                                    $"Error: {ex.Message}"));
                        }

                        context.Refresh();

                        await Task.Delay(
                            TimeSpan.FromSeconds(_refreshInterval),
                            cancellationToken);
                    }
                });
        }

        private Rows CreateLayout(
            List<Participant> participants,
            string status)
        {
            var header = new FigletText("TAM")
                .Centered()
                .Color(Color.Cyan1);

            var rule = new Rule("[cyan]TEAMS ACTIVITY MONITOR[/]")
                .Centered();

            var table = CreateParticipantTable(participants);

            var information = new Panel(
                new Markup(
                    $"[cyan]Participants:[/] {participants.Count}\n" +
                    $"[cyan]Last scan:[/] {DateTime.Now:HH:mm:ss}\n" +
                    $"[cyan]Refresh interval:[/] {_refreshInterval}s\n" +
                    $"[cyan]Status:[/] {Markup.Escape(status)}"))
                .Header("[cyan]Monitor information[/]")
                .Border(BoxBorder.Rounded)
                .Expand();

            var footer = new Markup(
                "[grey]Press CTRL+C to exit[/]");

            return new Rows(
                header,
                rule,
                information,
                table,
                footer);
        }

        private Table CreateParticipantTable(
            List<Participant> participants)
        {
            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Cyan1)
                .Title("[bold cyan]MEETING PARTICIPANTS[/]")
                .Expand();

            table.AddColumn("[grey]#[/]");
            table.AddColumn("[bold]Participant[/]");
            table.AddColumn("[bold]Status[/]");

            if (participants.Count == 0)
            {
                table.AddRow(
                    "-",
                    "[yellow]No participants detected[/]",
                    "[grey]Unknown[/]");
            }
            else
            {
                int index = 1;

                foreach (var participant in participants)
                {
                    table.AddRow(
                        index.ToString(),
                        Markup.Escape(participant.Name),
                        "[green]Connected[/]");

                    index++;
                }
            }

            return table;
        }
    }
}