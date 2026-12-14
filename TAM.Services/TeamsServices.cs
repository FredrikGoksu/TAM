using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;
using TAM.Core;

namespace TAM.Services
{
    public class TeamsService : ITeamsService
    {
        public IEnumerable<Participant> GetParticipants()
        {
            var participants = new List<Participant>();

            using var automation = new UIA3Automation();

            var teamsProcesses = Process
                .GetProcessesByName("ms-teams");

            if (teamsProcesses.Length == 0)
            {
                throw new InvalidOperationException(
                    "Microsoft Teams is not running.");
            }

            var processIds = teamsProcesses
                .Select(p => p.Id)
                .ToHashSet();

            var windows = automation
                .GetDesktop()
                .FindAllChildren()
                .Where(window =>
                    processIds.Contains(
                        window.Properties.ProcessId.ValueOrDefault))
                .ToList();

            if (windows.Count == 0)
            {
                throw new InvalidOperationException(
                    "No Teams window found.");
            }

            bool participantListFound = false;

            foreach (var window in windows)
            {
                var elements = window.FindAllDescendants();

                var debugLines = new List<string>();

                foreach (var element in elements)
                {
                    try
                    {
                        string name = element.Name ?? "";

                        string automationId =
                            element.Properties.AutomationId.ValueOrDefault ?? "";

                        string controlType = element.ControlType.ToString();

                        debugLines.Add(
                            $"Type: {controlType} | " +
                            $"Name: {name} | " +
                            $"ID: {automationId}");
                    }
                    catch
                    {
                        // Skip unavailable UI elements.
                    }
                }

                File.AppendAllLines(
                    "teams_debug.txt",
                    debugLines);

                var participantLists = elements
                    .Where(IsParticipantList)
                    .ToList();

                foreach (var participantList in participantLists)
                {
                    participantListFound = true;

                    var items = participantList.FindAllDescendants();

                    //var debugLines = new List<string>();//

                    foreach (var item in items)
                    {
                        try
                        {
                            debugLines.Add(
                                $"Name: {item.Name} | " +
                                $"Type: {item.ControlType} | " +
                                $"ID: {item.Properties.AutomationId.ValueOrDefault}");
                        }
                        catch
                        {
                            // testa123.
                        }
                    }

                    File.WriteAllLines(
                        Path.Combine(
                            AppContext.BaseDirectory,
                            "participants_debug.txt"),
                        debugLines);

                    foreach (var item in items)
                    {
                        string name = item.Name?.Trim()
                            ?? string.Empty;

                        if (string.IsNullOrWhiteSpace(name))
                        {
                            continue;
                        }

                        if (participants.Any(p =>
                            p.Name.Equals(
                                name,
                                StringComparison.OrdinalIgnoreCase)))
                        {
                            continue;
                        }

                        participants.Add(new Participant
                        {
                            Name = name,
                            IsConnected = true,
                            LastSeen = DateTime.Now
                        });
                    }
                }
            }

            if (!participantListFound)
            {
                throw new InvalidOperationException(
                    "Participant list not found. " +
                    "Open the participant panel in Teams.");
            }

            return participants;
        }

        private bool IsParticipantList(AutomationElement element)
        {
            string name = element.Name ?? string.Empty;

            string automationId =
                element.Properties.AutomationId.ValueOrDefault
                ?? string.Empty;

            bool isList =
                element.ControlType == ControlType.List;

            bool matchesName =
                name.Contains(
                    "Participants",
                    StringComparison.OrdinalIgnoreCase)
                ||
                name.Contains(
                    "Deltagare",
                    StringComparison.OrdinalIgnoreCase)
                ||
                name.Contains(
                    "In this meeting",
                    StringComparison.OrdinalIgnoreCase)
                ||
                name.Contains(
                    "I det här mötet",
                    StringComparison.OrdinalIgnoreCase);

            bool matchesId =
                automationId.Contains(
                    "participant",
                    StringComparison.OrdinalIgnoreCase)
                ||
                automationId.Contains(
                    "roster",
                    StringComparison.OrdinalIgnoreCase);

            return matchesName || matchesId;
        }
    }
}